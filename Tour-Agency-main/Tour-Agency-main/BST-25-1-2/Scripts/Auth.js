document.addEventListener("DOMContentLoaded", function () {
    const registerForm = document.getElementById("register-form");
    const loginForm = document.getElementById("login-form");

    if (registerForm) {
        registerForm.addEventListener("submit", registerUser);
    }

    if (loginForm) {
        loginForm.addEventListener("submit", loginUser);
    }

    updateAuthView();
});

function openLoginModal() {
    clearMessages();

    const modal = document.getElementById("login-modal");

    if (modal) {
        modal.style.display = "block";
    }
}

function closeLoginModal() {
    const modal = document.getElementById("login-modal");

    if (modal) {
        modal.style.display = "none";
    }
}

function openRegisterModal() {
    clearMessages();

    const modal = document.getElementById("register-modal");

    if (modal) {
        modal.style.display = "block";
    }
}

function closeRegisterModal() {
    const modal = document.getElementById("register-modal");

    if (modal) {
        modal.style.display = "none";
    }
}

function switchToRegister() {
    closeLoginModal();
    openRegisterModal();
}

function switchToLogin() {
    closeRegisterModal();
    openLoginModal();
}

function registerUser(event) {
    event.preventDefault();

    const fullName = document.getElementById("register-full-name").value.trim();
    const email = document.getElementById("register-email").value.trim();
    const password = document.getElementById("register-password").value;

    const message = document.getElementById("register-message");

    fetch("/api/users/register", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            fullName: fullName,
            email: email,
            password: password
        })
    })
        .then(function (response) {
            if (!response.ok) {
                return response.text().then(function (text) {
                    throw new Error(text);
                });
            }

            return response.json();
        })
        .then(function (user) {
            localStorage.setItem("currentUser", JSON.stringify(user));

            message.innerHTML = `
                <div class="alert alert-success">
                    Реєстрація успішна.
                </div>
            `;

            document.getElementById("register-form").reset();

            updateAuthView();

            setTimeout(function () {
                closeRegisterModal();
            }, 800);
        })
        .catch(function (error) {
            message.innerHTML = `
                <div class="alert alert-danger">
                    Помилка реєстрації: ${cleanError(error.message)}
                </div>
            `;
        });
}

function loginUser(event) {
    event.preventDefault();

    const email = document.getElementById("login-email").value.trim();
    const password = document.getElementById("login-password").value;

    const message = document.getElementById("login-message");

    fetch("/api/users/login", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            email: email,
            password: password
        })
    })
        .then(function (response) {
            if (!response.ok) {
                return response.text().then(function (text) {
                    throw new Error(text);
                });
            }

            return response.json();
        })
        .then(function (user) {
            localStorage.setItem("currentUser", JSON.stringify(user));

            message.innerHTML = `
                <div class="alert alert-success">
                    Вхід виконано.
                </div>
            `;

            document.getElementById("login-form").reset();

            updateAuthView();

            setTimeout(function () {
                closeLoginModal();
            }, 800);
        })
        .catch(function (error) {
            message.innerHTML = `
                <div class="alert alert-danger">
                    Помилка входу: ${cleanError(error.message)}
                </div>
            `;
        });
}

function getCurrentUser() {
    const userJson = localStorage.getItem("currentUser");

    if (!userJson) {
        return null;
    }

    try {
        return JSON.parse(userJson);
    } catch {
        localStorage.removeItem("currentUser");
        return null;
    }
}

function logoutUser() {
    localStorage.removeItem("currentUser");
    updateAuthView();
    alert("Ви вийшли з акаунта.");
}

function updateAuthView() {
    const user = getCurrentUser();

    const guestElements = document.querySelectorAll(".auth-guest");
    const userElements = document.querySelectorAll(".auth-user");
    const currentUserName = document.getElementById("current-user-name");

    if (user) {
        guestElements.forEach(function (element) {
            element.style.display = "none";
        });

        userElements.forEach(function (element) {
            element.style.display = "";
        });

        const name = user.FullName || user.fullName || user.Email || user.email;

        if (currentUserName) {
            currentUserName.textContent = name;
        }
    } else {
        guestElements.forEach(function (element) {
            element.style.display = "";
        });

        userElements.forEach(function (element) {
            element.style.display = "none";
        });

        if (currentUserName) {
            currentUserName.textContent = "";
        }
    }
}

function clearMessages() {
    const loginMessage = document.getElementById("login-message");
    const registerMessage = document.getElementById("register-message");

    if (loginMessage) {
        loginMessage.innerHTML = "";
    }

    if (registerMessage) {
        registerMessage.innerHTML = "";
    }
}

function cleanError(error) {
    if (!error) {
        return "невідома помилка";
    }

    return error.replaceAll("\"", "");
}

window.onclick = function (event) {
    const loginModal = document.getElementById("login-modal");
    const registerModal = document.getElementById("register-modal");

    if (event.target === loginModal) {
        closeLoginModal();
    }

    if (event.target === registerModal) {
        closeRegisterModal();
    }
};