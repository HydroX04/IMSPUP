
const txtUsername = document.querySelector('#txtUsername');
const txtPassword = document.querySelector('#txtPassword');
const btnSubmit = document.querySelector('#btnSubmit');

document.addEventListener("DOMContentLoaded", async function () {

    // Initialize users on page load

    console.log("Login Page");  

    //Once user trying to go to login page again even its already logged it will force to redirect to dashboard
    //redirectToDashboardIfLoggedIn();

});

btnSubmit.addEventListener('click', function (event) {
    event.preventDefault();  // Prevent the default form submission

    if (txtUsername.value.length < 1) {

        swal("Username", "Please input username");
        return;
    }

    if (txtPassword.value.length < 1 ) {

        swal("Password", "Please input password");
        return;
    }



    // Create an object with form data
    const formData = {
        Email: txtUsername.value,
        password: txtPassword.value
    };

    // Make an API request to validate the login
    fetch('/login/ValidateCredentials', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(formData)  // Send the form data in JSON format
    })
        .then(response => response.json())  // Parse JSON response
        .then(data => {

            if (data.statusCode === 200) {

                // Handle successful login (e.g., redirect to dashboard)
                sessionStorage.setItem('Access_Token', data.accessToken);
                sessionStorage.setItem('UserLoggedIn', JSON.stringify(data.data)); // Store the full data object

                swal("Logged in!", "User successfully logged in.", "success")
                    .then(() => {
                        // Redirect to the dashboard after the SweetAlert closes
                        window.location.href = '/Dashboard/Index';  // Example redirect
                    });

            } else {

                swal("Login failed!", data.message, "warning");

            }

        })
        .catch(error => {

            // Handle network errors or other issues
            console.error('Error:', error);

            swal("Error Occured", 'An error occurred. Please try again.', "warning");

        });
});