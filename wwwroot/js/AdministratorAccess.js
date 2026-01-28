//this is for Manage User Panel it will show once the user role is adminsitrator, else stays hidden

const liManageUserModule = document.querySelector('#liManageUserModule');
const UserLoggedIn = sessionStorage.getItem('UserLoggedIn');

document.addEventListener("DOMContentLoaded", async function () {

    if (UserLoggedIn) {
        const user = JSON.parse(UserLoggedIn);

        if (user.userType === 1) {
            liManageUserModule.removeAttribute('hidden');
        }
    }
});