<?php
declare(strict_types=1);
require dirname(__DIR__) . '/app.php';
header('Content-Type: application/json; charset=utf-8');

try {
    if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
        header('Allow: POST');
        throw new ApiFailure('Используйте POST.', 405);
    }
    if (!hash_equals($_SESSION['csrf'], $_SERVER['HTTP_X_CSRF_TOKEN'] ?? '')) {
        throw new ApiFailure('Страница устарела. Обновите её и попробуйте снова.', 403);
    }
    $input = json_decode(file_get_contents('php://input'), true);
    if (!is_array($input)) {
        throw new ApiFailure('Проверьте данные формы.', 400);
    }
    $action = $input['action'] ?? '';
    $result = [];
    if ($action === 'login' || $action === 'register') {
        $username = trim((string)($input['username'] ?? ''));
        $remember = ($input['rememberMe'] ?? false) === true;
        $session = api('POST', 'auth/' . $action, [
            'username' => $username, 'password' => (string)($input['password'] ?? ''),
            'rememberMe' => $remember,
        ]);
        if ($action === 'login') {
            $expires = strtotime($session['expiresAtUtc'] ?? '');
            if (empty($session['token']) || !$expires) {
                throw new ApiFailure('Сервер не вернул данные сессии.', 502);
            }
            resetLogin();
            $_SESSION['token'] = $session['token'];
            $_SESSION['username'] = $username;
            $_SESSION['expires'] = $expires;
            setcookie(session_name(), session_id(), [
                'expires' => $remember ? $expires : 0, 'path' => '/',
                'httponly' => true, 'samesite' => 'Strict',
            ]);
        }
    } elseif ($action === 'logout') {
        if (isset($_SESSION['token'])) {
            try {
                api('POST', 'auth/logout');
            } catch (ApiFailure $e) {
                $result['notice'] = 'Вы вышли на этом компьютере. Сервер не подтвердил завершение сессии.';
            }
        }
        resetLogin();
    } else {
        if (!isset($_SESSION['token'])) {
            throw new ApiFailure('Сессия истекла. Войдите снова.', 401);
        }
        if ($action === 'list') {
            $result['tasks'] = api('GET', 'tasks');
        } elseif (in_array($action, ['create', 'update', 'delete'], true)) {
            $path = 'tasks';
            if ($action !== 'create') {
                $id = filter_var($input['id'] ?? null, FILTER_VALIDATE_INT);
                if (!$id || $id < 1) {
                    throw new ApiFailure('Выберите задачу.', 400);
                }
                $path .= '/' . $id;
            }
            if ($action === 'delete') {
                api('DELETE', $path);
            } else {
                $result['task'] = api($action === 'create' ? 'POST' : 'PUT', $path, [
                    'title' => (string)($input['title'] ?? ''),
                    'description' => (string)($input['description'] ?? ''),
                    'isCompleted' => ($input['isCompleted'] ?? false) === true,
                ]);
            }
        } else {
            throw new ApiFailure('Неизвестное действие.', 400);
        }
    }
    echo json_encode((object)$result, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR);
} catch (ApiFailure $e) {
    $status = $e->getCode();
    if ($status === 401 && isset($_SESSION['token'])) {
        resetLogin();
    }
    http_response_code($status);
    echo json_encode(['error' => $e->getMessage()], JSON_UNESCAPED_UNICODE);
}
