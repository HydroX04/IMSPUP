// Ensure the check runs on page load

//window.addEventListener('load', function () {
//    checkAccessToken();  // Check for the access token and force logout if not found
//    redirectToDashboardIfLoggedIn();  // Redirect to dashboard if already logged in
//});


function forceLogout() {
    // Clear the access token from sessionStorage
    sessionStorage.removeItem('Access_Token');
    sessionStorage.removeItem('UserLoggedIn');

    window.location.href = '/Home/Index'; // Adjust to your dashboard route
}

function checkAccessToken() {
    const accessToken = sessionStorage.getItem('Access_Token');

    if (!accessToken) {
        forceLogout();
    }
}

// Function to redirect to the dashboard if the user is logged in and on the login page
//function /*redirectToDashboardIfLoggedIn*/() {
//    console.log('Check if user has session logged in');

//    const accessToken = sessionStorage.getItem('Access_Token');

//    // Check if the user is logged in and currently on the login page
//    if (accessToken != null) {
//                window.location.href = '/Home/dashboard'; // Adjust to your dashboard route

//    }


//}
