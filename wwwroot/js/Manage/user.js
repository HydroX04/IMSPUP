// Declare the UserService instance globally
const userService = new UserService();

// Select form elements
const userEmail = document.querySelector('#userEmail');
const userPassword = document.querySelector('#password');
const userRePassword = document.querySelector('#rePasword');
const userStatus = document.querySelector('#userStatus');
const userType = document.querySelector('#userType');
const userID = document.querySelector('#userId');

const btnNewUser = document.querySelector('#btnNewUser');
const btnSubmit = document.querySelector('#btnSubmit');
const modalTitle = document.querySelector('#ModalTitle');
const userTableTbody = document.querySelector('#usersTable tbody');
const userTable = document.querySelector('#usersTable')
let dataTable;

const modal = document.querySelector('#basicModal');


const overallUsers = document.querySelector('#overallUsers');
const totalUsers = document.querySelector('#totalUsers');
const totalAdministrators = document.querySelector('#totalAdministrators');
const totalActiveUsers = document.querySelector('#totalActiveUsers');
const totalInactiveUsers = document.querySelector('#totalInactiveUsers');

// Wait for the DOM content to be fully loaded before executing any code
document.addEventListener("DOMContentLoaded", async function () {

    // Initialize users on page load

    //checkAccessToken();

    await LoadUsers();


});

// Save/Update User logic when the form is submitted
btnSubmit.addEventListener('click', function (event) {
    event.preventDefault();


    const userID = document.querySelector('#userId').value;

    if (userID == 0) {
        SaveUser();
    } else {
        UpdateUser(userID);
    }

});

btnNewUser.addEventListener('click', function (event) {
    event.preventDefault();

    clearDataFromModal();

});

// Function to load all users and display them in the table

async function loadUsersSummary(userData){
    
    overallUsers.textContent = userData.length;
    totalUsers.textContent = userData.filter(u => u.userType === 2).length;
    totalAdministrators.textContent = userData.filter(u => u.userType === 1).length;
    totalActiveUsers.textContent = userData.filter(u => u.isActive === true).length;
    totalInactiveUsers.textContent = userData.filter(u => u.isActive === false).length;

}
async function LoadUsers() {

    var response = await userService.getAllUsersDetails();

    if (response.statusCode === 401) {

        swal("Unauthorized User!", response.message, "warning")
            .then(() => {
                forceLogout();
            });

    }

    const userData = userService.users; // Ensure the data is fetched correctly

    await loadUsersSummary(userData);

    let rows = '';
    userData.forEach(user => {
        rows += `
            <tr class="${user.isActive ? '' : 'table-active'}">
                <td>${user.id}</td>
                <td>${user.userType === 1 ? 'Administrator' : 'User'}</td>
                <td>${user.email}</td>
                <td>${new Date(user.createdDate).toLocaleDateString()}</td>
                <td>${user.isActive ? 'Active' : 'Inactive'}</td>
                <td>
                    <button type="button" class="btn btn-success btn-sm" data-bs-toggle="modal" data-bs-target="#basicModal" onclick="openModalUpdateUser(${user.id})">
                        <i class="bi bi-pencil-square">
                            &nbsp;Edit
                        </i>
                    </button>
                </td>
            </tr>
        `;
    });

    // Insert rows into the table body
    userTableTbody.innerHTML = rows;

    dataTable = new simpleDatatables.DataTable(userTable);

}
async function UpdateUser(userID) {
    try {


        console.log(`UpdateUserID ${userID}`);

        var userData = getDataFromModal();

        var result = userData.isValid("update", userRePassword.value);

        if (!result.valid) {
            swal("Incomplete", result.message, "warning");

            return;
        }

        var isConfirm = await confirmAction("update")

        if (isConfirm) {

            var result = await userService.updateUser(userID, userData);

            if (result.isSuccess) {

                LoadUsers();

                closeModal();

                console.log('User updated successfully:');

                swal("Success", result.message, "success").then(() => {
                    location.reload();
                });

            } else {

                swal("Failed", result.message, "warning");
            }
        }

    } catch (e) {
        console.log(e);
    }
}
async function SaveUser() {

    try {

        var userData = getDataFromModal();

        var result = userData.isValid("create", userRePassword.value);

        if (!result.valid) {
            swal("Failed", result.message, "warning");
            return;
        }

        var isConfirm = await confirmAction("create")

        if (isConfirm) {

            var result = await userService.createUser(userData);

            if (result.isSuccess) {

                LoadUsers();

                closeModal();

                console.log(result.message);

                await swal("Success", result.message, "success").then(() => {
                    location.reload();
                });

            } else {

               await swal("Failed", result.message, "warning");
            }
        }

    } catch (e) {
        console.log(e);
    }
}

//COMMON/FORMATTER
async function openModalUpdateUser(UserID) {

    modalTitle.textContent = "Update User";
    btnSubmit.innerHTML = '<i class="bi bi-pencil-square">&nbsp;Update</i>';

    const user = await userService.users.find(user => user.id == UserID); // Await here to get the user

    if (user) {

        userID.value = UserID;
        userEmail.value = user.email;
        userType.value = user.userType;
        userStatus.value = user.isActive; // Ensuring correct value is passed to the dropdown
        userPassword.value = user.password;
        userRePassword.value = user.password;
        createdDate.value = user.createdDate;
    }
     

}
function clearDataFromModal() {


    modalTitle.textContent = "New User";
    btnSubmit.innerHTML = '<i class="bi bi-pencil-square">&nbsp;Save</i>';

    userID.value = '0';
    userEmail.value = '';
    userType.value = 1;
    userStatus.value = true;
    userPassword.value = '';
    userRePassword.value = '';

}
function getDataFromModal() {

    var id = userID.value === undefined ? -1 : userID.value;   
    var email = userEmail.value;
    var type = parseInt(userType.value);
    var password = userPassword.value;
    var repassword = userRePassword.value;
    var status = userStatus.value === 'true' ? true : false;
    var createdDate = new Date();

    return new User(id, email, type, password,status, createdDate,""); // Pass status as boolean

}
function closeModal() {

    const bootstrapModal = bootstrap.Modal.getInstance(modal);
    bootstrapModal.hide();

    clearDataFromModal();

}
function formatDateWithT(date) {

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0'); // Months are 0-based
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');
    const milliseconds = String(date.getMilliseconds()).padStart(3, '0');

    return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}.${milliseconds}`;
}
async function confirmAction(actionType) {
    const response = await swal({
        title: `Are you sure you want to ${actionType} this user?`,
        text: actionType === "delete"
            ? "Once deleted, you will not be able to recover this user's data!"
            : `This will ${actionType} the user's information.`,
        icon: actionType === "delete" ? "warning" : "info",
        buttons: true,
        dangerMode: actionType === "delete",
    });

    // Return the result of the confirmation
    return response; // true if confirmed, false if canceled
}

