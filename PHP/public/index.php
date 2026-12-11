<?php
declare(strict_types=1);
require dirname(__DIR__) . '/app.php';
$signedIn = isset($_SESSION['token']);
$title = $signedIn ? 'Главная' : 'To-Doshka';
?>
<!doctype html>
<html lang="ru">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="csrf-token" content="<?= escape($_SESSION['csrf']) ?>">
  <title><?= $title ?></title>
  <link rel="stylesheet" href="style.css?v=2">
  <script src="main.js?v=2" defer></script>
</head>
<body>
<?php if (!$signedIn): ?>
<main class="auth">
  <form id="auth-form">
    <label class="entry">Логин<input name="username" maxlength="100" autocomplete="username" required autofocus></label>
    <label class="entry">Пароль<input name="password" type="password" maxlength="1024" autocomplete="current-password" required></label>
    <label><input id="show-password" type="checkbox"> Показать пароль</label>
    <label><input name="remember" type="checkbox"> Запомнить меня</label>
    <p id="notice" role="status" hidden></p>
    <button type="submit" value="login">Войти</button>
    <button type="submit" value="register">Зарегистрироваться</button>
  </form>
</main>
<?php else: ?>
<main>
  <div class="bar">
    <button id="create" disabled>Создать</button>
    <button id="edit" disabled>Изменить</button>
    <button id="delete" disabled>Удалить</button>
    <div class="counts" aria-label="Статистика всех задач"><span>Всего: <span id="total">—</span></span><span>Активных: <span id="active">—</span></span><span>Выполнено: <span id="done">—</span></span></div>
    <button id="logout">Выйти</button>
  </div>
  <p id="notice" role="status" hidden></p>
  <div class="panes">
    <section class="sidebar" aria-label="Список задач">
      <div class="filters">
        <label>Поиск<input id="search" type="search" disabled></label>
        <label>Фильтры<select id="filter" disabled><option value="all">Все</option><option value="active">Активные</option><option value="done">Выполненные</option></select></label>
      </div>
      <select id="task-list" size="8" aria-label="Задачи" disabled></select>
      <p class="list-note" id="list-note" role="status">Загрузка задач…</p>
    </section>
    <form id="task-form" aria-label="Выбранная задача">
      <label>Название задачи<input name="title" maxlength="200" required readonly></label>
      <div class="details"><label class="date">Дата создания: <input name="created" readonly></label>
        <label><input name="completed" type="checkbox" disabled> Выполнено</label></div>
      <label>Описание<textarea name="description" rows="10" readonly></textarea></label>
      <p id="editor-error" role="alert" hidden></p>
      <div id="actions" hidden><button type="submit">Сохранить</button><button type="button" id="cancel">Отменить</button></div>
    </form>
  </div>
</main>
<?php endif ?>
</body>
</html>
