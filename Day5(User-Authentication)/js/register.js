
const registerForm = document.getElementById("registerForm");

registerForm.addEventListener("submit", function(event) {

    event.preventDefault();

    const name = document.getElementById("name").value.trim();
    const email = document.getElementById("email").value.trim().toLowerCase();
    const password = document.getElementById("password").value;
    const confirmPassword = document.getElementById("confirmPassword").value;

    const message = document.getElementById("message");

    message.textContent = "";
    message.style.color = "red";

    if (name === "") {
        message.textContent = "Please enter your name!";
        return;
    }

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailPattern.test(email)) {
        message.textContent = "Please enter a valid email!";
        return;
    }

    if (password.length < 8) {
        message.textContent = "Password must contain at least 8 characters!";
        return;
    }

    if (password !== confirmPassword) {
        message.textContent = "Passwords do not match!";
        return;
    }

    let users = [];

    try {
        users = JSON.parse(localStorage.getItem("registeredUsers")) || [];
    } catch (error) {
        message.textContent = "Unable to read registered users. Please clear old data and try again.";
        return;
    }

    const existingUser = users.find(function(user) {
        return user.email === email;
    });

    if (existingUser) {
        message.textContent = "This email is already registered. Please login.";
        return;
    }

    const user = {
        name: name,
        email: email,
        password: password
    };

    users.push(user);

    try {
        localStorage.setItem("registeredUsers", JSON.stringify(users));
    } catch (error) {
        message.textContent = "Unable to save account. Please try again.";
        return;
    }

    console.log("Registration successful!");

    console.log("Registered User:", {
        name: user.name,
        email: user.email,
        password: "********"
    });

    message.style.color = "green";
    message.textContent = "Registration successful! Redirecting to login...";

    registerForm.reset();

    setTimeout(function() {
        window.location.href = "login.html";
    }, 1000);

});
