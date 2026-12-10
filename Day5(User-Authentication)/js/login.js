
const loginForm = document.getElementById("loginForm");

const existingSession = localStorage.getItem("loggedInUser");

if (existingSession) {
    window.location.replace("home.html");
}

loginForm.addEventListener("submit", function(event) {

    event.preventDefault();

    const email = document.getElementById("email").value.trim().toLowerCase();
    const password = document.getElementById("password").value;

    const message = document.getElementById("message");

    message.textContent = "";
    message.style.color = "red";

    let users = [];

    try {
        users = JSON.parse(localStorage.getItem("registeredUsers")) || [];
    } catch (error) {
        message.textContent = "Invalid stored account data.";
        return;
    }

    if (!Array.isArray(users) || users.length === 0) {
        message.textContent = "No account found. Please register first.";
        console.log("Login failed: No registered accounts");
        return;
    }

    const user = users.find(function(user) {
        return user.email === email && user.password === password;
    });

    if (!user) {
        message.textContent = "Invalid email or password!";
        console.log("Login failed: Invalid credentials");
        return;
    }

    const session = {
        name: user.name,
        email: user.email
    };

    try {
        localStorage.setItem("loggedInUser", JSON.stringify(session));
    } catch (error) {
        message.textContent = "Unable to create login session.";
        return;
    }

    message.style.color = "green";
    message.textContent = "Login successful! Redirecting...";

    console.log("Login successful!");
    console.log("Logged-in User:", user.name);
    console.log("Email:", user.email);

    setTimeout(function() {
        window.location.href = "home.html";
    }, 1000);

});
