using InventorySystem.Classes;
using System.Data;
using System.Security.Cryptography;
using System.Text;

public class TokenValidationService
{
    private readonly SqlDatabaseHandler _dbHandler;

    // Constructor: Initializes the TokenValidationService with a database handler.
    public TokenValidationService(SqlDatabaseHandler dbHandler)
    {
        _dbHandler = dbHandler;
    }

    // Method to validate the access token
    public bool ValidateAccessToken(string token, out int userId)
    {
        userId = -1;
        // Query the database to get the user associated with the provided token
        DataTable userTable = _dbHandler.SelectFromTableByToken("Users", token);

        // If no user is found or token is invalid, return false
        if (userTable == null || userTable.Rows.Count == 0)
            return false;

        var row = userTable.Rows[0];
        DateTime expiry = row.Field<DateTime>("Access_Expiry");

        // If the access token has expired, return false
        if (expiry < DateTime.Now)
            return false;

        // Update the token's expiry time by extending it by 5 minutes
        var parameters2 = new Dictionary<string, object>
        {
            { "Access_Expiry", DateTime.Now.AddMinutes(5) }
        };
        _dbHandler.UpdateTable("Users", row.Field<int>("Id"), parameters2);

        // Return the user ID if token is valid
        userId = row.Field<int>("Id");
        return true;
    }

    // Method to hash the password with a salt using SHA-256 algorithm
    public static string HashPassword(string password, string salt)
    {
        // Concatenate password with salt
        string passwordWithSalt = password + salt;

        // Convert the password with salt to bytes
        byte[] passwordBytes = Encoding.UTF8.GetBytes(passwordWithSalt);

        // Compute the hash using SHA-256
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(passwordBytes);

            // Convert the hash to a hexadecimal string and return it
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }

    // Method to generate a random salt for password hashing
    public static string GenerateSalt()
    {
        // Generate a random 16-byte salt
        byte[] saltBytes = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(saltBytes); // Fill the byte array with random bytes
        }
        // Convert the byte array to a Base64 string and return it
        return Convert.ToBase64String(saltBytes);
    }

    // Method to verify the entered password by comparing the hash with the stored hash
    public static bool VerifyPassword(string enteredPassword, string storedHash, string storedSalt)
    {
        // Hash the entered password using the stored salt
        string hashOfEnteredPassword = HashPassword(enteredPassword, storedSalt);

        // Return true if the entered password's hash matches the stored hash
        return hashOfEnteredPassword == storedHash;
    }
}
