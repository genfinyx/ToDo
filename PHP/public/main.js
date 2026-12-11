"use strict";

const byId = id => document.getElementById(id);
const csrf = document.querySelector('meta[name="csrf-token"]').content;
const authForm = byId("auth-form");
const taskForm = byId("task-form");
const notice = byId("notice");
let saving = false;
let draftChanged = () => false;

function message(element, value) {
    element.textContent = value;
    element.hidden = !value;
}

function returnToLogin(text) {
    if (text) sessionStorage.setItem("todo.notice", text);
    draftChanged = () => false;
    location.reload();
}

async function request(action, fields = {}) {
    let response;
    try {
        response = await fetch("action.php", {
            method: "POST",
            headers: {"Content-Type": "application/json", "X-CSRF-Token": csrf},
            body: JSON.stringify({action, ...fields}),
        });
    } catch {
        throw new Error("Сайт недоступен. Проверьте, запущен ли PHP.");
    }
    let result;
    try {
        result = await response.json();
    } catch {
        throw new Error("Не удалось прочитать ответ PHP. Проверьте консоль сайта.");
    }
    if (!response.ok) {
        if (taskForm && (response.status === 401 || response.status === 403)) {
            returnToLogin(result.error);
        }
        throw new Error(result.error || "Запрос не выполнен.");
    }
    return result;
}

if (authForm) {
    const fields = authForm.elements;
    byId("show-password").onchange = e => {
        fields.password.type = e.target.checked ? "text" : "password";
    };
    message(notice, sessionStorage.getItem("todo.notice") || "");
    sessionStorage.removeItem("todo.notice");
    authForm.onsubmit = async e => {
        e.preventDefault();
        if (saving) return;
        const registering = e.submitter?.value === "register";
        saving = true;
        for (const button of authForm.querySelectorAll("button")) button.disabled = true;
        message(notice, "");
        try {
            await request(registering ? "register" : "login", {
                username: fields.username.value.trim(), password: fields.password.value,
                rememberMe: fields.remember.checked,
            });
            if (registering) {
                fields.password.value = "";
                fields.password.type = "password";
                byId("show-password").checked = false;
                message(notice, "Аккаунт создан. Введите пароль для входа.");
                fields.password.focus();
            } else {
                location.reload();
            }
        } catch (error) {
            message(notice, error.message);
        } finally {
            saving = false;
            for (const button of authForm.querySelectorAll("button")) button.disabled = false;
        }
    };
}

if (taskForm) {
    let tasks = [];
    let selected = null;
    let mode = "view";
    let loaded = false;
    const fields = taskForm.elements;
    const list = byId("task-list");
    const search = byId("search");
    const filter = byId("filter");
    const editorError = byId("editor-error");
    const dateFormat = new Intl.DateTimeFormat("ru-RU", {dateStyle: "short", timeStyle: "short"});

    function controls() {
        const viewing = mode === "view";
        const browsing = loaded && viewing && !saving;
        list.disabled = search.disabled = filter.disabled = !browsing;
        byId("create").disabled = !browsing;
        byId("edit").disabled = byId("delete").disabled = !browsing || !selected;
        byId("logout").disabled = saving;
        fields.title.readOnly = fields.description.readOnly = viewing || saving;
        fields.completed.disabled = viewing || saving;
        byId("actions").hidden = viewing;
        for (const button of byId("actions").querySelectorAll("button")) button.disabled = saving;
    }
    function show(task) {
        fields.title.value = task?.title || "";
        fields.description.value = task?.description || "";
        fields.completed.checked = task?.isCompleted || false;
        const date = task?.createdAtUtc && new Date(task.createdAtUtc);
        fields.created.value = date && !Number.isNaN(date.getTime()) ? dateFormat.format(date) : "";
        message(editorError, "");
        controls();
    }
    function render() {
        const completed = tasks.filter(task => task.isCompleted).length;
        byId("total").textContent = tasks.length;
        byId("active").textContent = tasks.length - completed;
        byId("done").textContent = completed;
        const query = search.value.trim().toLocaleLowerCase("ru");
        const visible = tasks.filter(task => {
            if (filter.value === "active" && task.isCompleted) return false;
            if (filter.value === "done" && !task.isCompleted) return false;
            return [task.title, task.description].some(value =>
                (value || "").toLocaleLowerCase("ru").includes(query));
        });
        list.replaceChildren();
        for (const task of visible) {
            const status = task.isCompleted ? "Выполнено" : "Ожидает";
            list.add(new Option(status + " — " + task.title, String(task.id)));
        }
        selected = visible.find(task => task.id === selected?.id) || null;
        list.value = selected ? String(selected.id) : "";
        message(byId("list-note"), visible.length ? "" : (tasks.length ? "Задачи не найдены." : "Пока нет задач."));
        show(selected);
    }
    list.onchange = () => {
        selected = tasks.find(task => String(task.id) === list.value) || null;
        show(selected);
    };
    search.oninput = filter.onchange = render;
    draftChanged = () => {
        if (mode === "view") return false;
        const original = mode === "edit" ? selected : null;
        return fields.title.value !== (original?.title || "") ||
            fields.description.value !== (original?.description || "") ||
            fields.completed.checked !== (original?.isCompleted || false);
    };
    const mayDiscard = () => !draftChanged() || confirm("Отбросить несохранённые изменения?");
    window.addEventListener("beforeunload", e => {
        if (draftChanged()) { e.preventDefault(); e.returnValue = ""; }
    });
    byId("create").onclick = () => {
        mode = "create";
        list.selectedIndex = -1;
        show(null);
        fields.title.focus();
    };
    byId("edit").onclick = () => {
        mode = "edit";
        show(selected);
        fields.title.focus();
    };
    byId("cancel").onclick = () => {
        if (mayDiscard()) { mode = "view"; render(); }
    };
    async function changeTask(action) {
        if (saving) return;
        saving = true;
        controls();
        message(editorError, "");
        try {
            const result = await request(action, {
                id: action === "create" ? null : selected.id, title: fields.title.value.trim(),
                description: fields.description.value, isCompleted: fields.completed.checked,
            });
            if (action === "delete") {
                tasks = tasks.filter(task => task.id !== selected.id);
                selected = null;
            } else {
                if (action === "create") tasks.unshift(result.task);
                else tasks = tasks.map(task => task.id === selected.id ? result.task : task);
                selected = result.task;
            }
            mode = "view";
            render();
        } catch (error) {
            message(editorError, error.message);
        } finally {
            saving = false;
            controls();
        }
    }
    taskForm.onsubmit = e => {
        e.preventDefault();
        if (mode === "view") return;
        if (!fields.title.value.trim()) {
            message(editorError, "Введите название задачи.");
            fields.title.focus();
            return;
        }
        changeTask(mode === "create" ? "create" : "update");
    };
    byId("delete").onclick = () => {
        if (selected && confirm("Удалить задачу «" + selected.title + "»?")) changeTask("delete");
    };
    byId("logout").onclick = async () => {
        if (saving || !mayDiscard()) return;
        saving = true;
        controls();
        try {
            const result = await request("logout");
            returnToLogin(result.notice);
        } catch (error) {
            message(notice, error.message);
            saving = false;
            controls();
        }
    };
    request("list").then(result => {
        tasks = result.tasks;
        loaded = true;
        render();
    }).catch(error => {
        message(byId("list-note"), "");
        message(notice, error.message + " После восстановления связи обновите страницу.");
    });
}
