<?php
declare(strict_types=1);

// PHP keeps the API token on the server. The browser only gets a session ID.
ini_set('display_errors', '0');
ini_set('session.use_strict_mode', '1');
ini_set('session.gc_maxlifetime', '86400');
$sessionDir = sys_get_temp_dir() . DIRECTORY_SEPARATOR . 'kmrk-todo-web-sessions';
if (!is_dir($sessionDir) && !mkdir($sessionDir, 0700) && !is_dir($sessionDir)) {
    throw new RuntimeException('Не удалось создать каталог сессий PHP.');
}
session_save_path($sessionDir);
session_name('KMRK_TODO_WEB');
session_set_cookie_params(['path' => '/', 'httponly' => true, 'samesite' => 'Strict']);
session_start();
header('Cache-Control: no-store');
header('X-Content-Type-Options: nosniff');
header("Content-Security-Policy: default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'");
$_SESSION['csrf'] ??= bin2hex(random_bytes(24));

function resetLogin(): void
{
    $_SESSION = ['csrf' => bin2hex(random_bytes(24))];
    session_regenerate_id(true);
}

if (isset($_SESSION['expires']) && $_SESSION['expires'] <= time()) {
    resetLogin();
}

final class ApiFailure extends RuntimeException {}

function api(string $method, string $path, ?array $payload = null): ?array
{
    $headers = ['Accept: application/json', 'Connection: close'];
    if (isset($_SESSION['token'])) {
        $headers[] = 'Authorization: Bearer ' . $_SESSION['token'];
    }
    $options = [
        'method' => $method, 'timeout' => 15, 'ignore_errors' => true,
        'follow_location' => 0, 'max_redirects' => 0,
    ];
    if ($payload !== null) {
        $headers[] = 'Content-Type: application/json; charset=utf-8';
        $options['content'] = json_encode($payload, JSON_THROW_ON_ERROR);
    } elseif ($method === 'POST') {
        $headers[] = 'Content-Length: 0';
    }
    $options['header'] = implode("\r\n", $headers);
    $context = stream_context_create(['http' => $options]);
    $body = @file_get_contents('http://127.0.0.1:8080/api/' . $path, false, $context);
    $statusLine = http_get_last_response_headers()[0] ?? '';
    if ($body === false || !preg_match('~^HTTP/\S+ (\d{3})~', $statusLine, $match)) {
        throw new ApiFailure('Нет связи с TodoServer. Проверьте, запущен ли сервер.', 503);
    }
    $status = (int)$match[1];
    $data = $body === '' ? null : json_decode($body, true);
    if ($status < 200 || $status >= 300) {
        throw new ApiFailure($data['error'] ?? 'Сервер не смог выполнить запрос.', $status);
    }
    if ($body !== '' && !is_array($data)) {
        throw new ApiFailure('Сервер вернул неожиданный ответ.', 502);
    }
    return $data;
}

function escape(string $text): string
{
    return htmlspecialchars($text, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}
