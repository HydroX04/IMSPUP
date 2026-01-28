class User {
    constructor(id, email, userType, password, isActive, createdDate,Access_Token) {
        this.id = id;
        this.email = email;
        this.userType = userType; // '1' for Administrator, '2' for User
        this.password = password;
        this.isActive = isActive; // true or false
        this.createdDate = createdDate;
        this.Access_Token = Access_Token;
    }

    // Method to get user details
    getUserDetails() {
        return {
            id: this.id,
            email: this.email,
            userType: this.userType,
            password: this.password,
            isActive: this.isActive,
            createdDate: this.createdDate,
            Access_Token : this.Access_Token
        };
    }

    isUserRoleValid() {
        // Check if password and repassword match
        return this.userType !== 2 || this.userType !== 1;

    }

    isPasswordValid(repassword) {
        // Check if password and repassword match

        const minLength = 8;

        // Check if the password matches and has the correct length
        return this.password === repassword && this.password.length >= minLength;
    }

    // Validate user details
    isValid(action, repassword) {
        // For create, ID is optional and password should match repassword

        if (action === 'create') {

            if (!this.isValidEmail(this.email)) {
                return { valid: false, message: "Invalid email format." };
            }

            if (!this.isUserRoleValid()) {
                return { valid: false, message: "Invalid selected role." };
            }

            if (!this.isPasswordValid(repassword)) {
                return { valid: false, message: "Password and RePassword do not match." };
            }

            return { valid: true, message: "User details are valid." };
        }

        // For update, ID is required and userRole should be either 1 or 2
        if (action === 'update') {

            if (!this.isValidEmail(this.email)) {
                return { valid: false, message: "Invalid email format." };
            }

            if (!this.isUserRoleValid()) {
                return { valid: false, message: "Invalid selected role." };
            }

            if (!this.isPasswordValid(repassword)) {
                return { valid: false, message: "Password and RePassword do not match." };
            }

            return { valid: true, message: "User details are valid." };
        }

        return { valid: false, message: "Unknown action." };

    }

    // Helper method to check valid email format
    isValidEmail(email) {
        const emailPattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/;
        return emailPattern.test(email);
    }

}

// User Service
class UserService {
    users = [];
    constructor() {
        this.users = []; // In-memory storage for users
    }

    // Create a new user
    async createUser(newUser) {

        const accessToken = sessionStorage.getItem('Access_Token');

        try {

            const response = await fetch('/Manage/AddUser', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json', // Indicating that the body is JSON
                    'Access_Token': accessToken
                },
                body: JSON.stringify(newUser), // Pass the updated data
            });

            const result = await response.json();

            if (result.statusCode === 200) {

                this.users.push(newUser);

                return { isSuccess: true, message: result.message };

            } else if (result.statusCode === 401) {

                swal("Unauthorized User!", result.message, "warnuing")
                    .then(() => {
                        forceLogout();
                    });


            }
            else {

                return { isSuccess: false, message: result.message };
            }


        } catch (e) {

            return { isSuccess: false, message: result.message };
        }


    }

    // Update an existing user
    async updateUser(id, updatedData) {
        try {

            const accessToken = sessionStorage.getItem('Access_Token');

            const user = this.users.find(user => user.id == id);

            if (!user) {

                return { isSuccess: false, message: 'No users found' };
            }


            // Make the update request to the server
            const response = await fetch('/Manage/UpdateUser', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json', // Indicating that the body is JSON
                    'Access_Token': accessToken
                },
                body: JSON.stringify(updatedData), // Pass the updated data
            });

            const result = await response.json();

            if (result.statusCode === 200) {

                const index = this.users.findIndex(user => user.id == id);

                this.users.splice(index, 1, updatedData);


                console.log(`Update User: ${user.id} : ${result.message}`);

                return { isSuccess: true, message: result.message };

            } else if (result.statusCode === 401) {

                swal("Unauthorized User!", result.message, "warnuing")
                    .then(() => {
                        forceLogout();
                    });


            } else {

                console.log(`Update User: ${user.id} : ${result.message}`);

                return { isSuccess: false, message: result.message };

            }


        } catch (error) {

            console.log(`Update User: Error fetching user data for ${updatedData.email}:`, error);

            return { isSuccess: false, message: error };
        }

    }

    // Delete a user
    async deleteUser(id) {

        const accessToken = sessionStorage.getItem('Access_Token');

        const userIndex = this.users.findIndex(user => user.id === id);

        if (index === -1) {
            return { isSuccess: false, message: "User not found" };
        }
        try {

            const response = await fetch('/Manage/DeleteUser', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json', // Indicating that the body is JSON
                    'Access_Token': accessToken
                },
                body: JSON.stringify(users[userIndex].getAllUsersDetails()), // Pass the updated data
            });

            const result = await response.json();

            if (result.statusCode === 200) {

                this.users.splice(index, 1); // Remove the user from the array

                return { isSuccess: true, message: result.message };

            } else {

                return { isSuccess: false, message: result.message };
            }


        } catch (e) {

            return { isSuccess: false, message: result.message };
        }

    }

  
    // Get all user details
    async getAllUsersDetails() {
        try {

            const accessToken = sessionStorage.getItem('Access_Token');

            const response = await fetch('/Manage/GetAllUsers', {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json', // Indicating that the body is JSON
                    'Access_Token': accessToken
                }
            }); // Adjust URL if necessary

            const data = await response.json();

            if (data.statusCode === 200) {
                // Populate users from the response data

                this.users = data.data.map(user => new User(
                    user.id,
                    user.email,
                    user.userType,
                    user.password,
                    user.isActive,
                    user.createdDate
                ).getUserDetails());


            } else if (data.statusCode === 401) {

                swal("Unauthorized User!", data.message, "warnuing")
                    .then(() => {
                        forceLogout();
                    });


                return;
            } else {
                console.error('Error fetching users:', data.message);
            }
        } catch (error) {
            console.error('Error fetching users:', error);
        }

        return this.users;

    }

    // Get user by ID
    async getUserById(id) {
        return this.users.find(user => user.id === id);
    }
}
