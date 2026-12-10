
let users = [];
let session = null;

try {

    users = JSON.parse(localStorage.getItem("registeredUsers")) || [];

    session = JSON.parse(localStorage.getItem("loggedInUser"));

} catch (error) {

    console.log("Error reading stored data.");

}

if (!Array.isArray(users) || !session || !session.email) {

    alert("Please login first!");

    localStorage.removeItem("loggedInUser");

    window.location.replace("login.html");

} else {

    const user = users.find(function(user) {

        return user.email === session.email &&
               user.name === session.name;

    });

    if (!user) {

        localStorage.removeItem("loggedInUser");

        alert("Unauthorized access! Please login again.");

        window.location.replace("login.html");

    } else {

        document.getElementById("welcomeMessage").textContent =
            "Welcome, " + user.name + "!";

        console.log("Home page accessed successfully.");
        console.log("Welcome:", user.name);

    }

}

document.getElementById("logoutBtn").addEventListener("click", function() {

    localStorage.removeItem("loggedInUser");

    console.log("User logged out successfully.");

    window.location.replace("login.html");

});
