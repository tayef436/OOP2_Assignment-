using System;
using System.Data;
using System.Data.SqlClient;

namespace ShopEase
{
    /// <summary>
    /// All SQL about users lives here. Every statement uses @parameters -
    /// user input is NEVER glued into the SQL text (no SQL injection).
    /// </summary>
    public class UserRepository
    {
        // Returns the logged-in user, or null if the username/password is wrong.
        // 'error' explains why the login was refused.
        public User Login(string username, string password, out string error)
        {
            error = "";
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Role, u.Status,
                                  s.ShopId, s.ShopName
                           FROM Users u
                           LEFT JOIN Shops s ON s.OwnerId = u.UserId
                           WHERE u.Username = @username AND u.PasswordHash = @hash";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();
                    if (status == "Pending")
                    {
                        error = "Your account is waiting for Super Admin approval.";
                        return null;
                    }
                    if (status == "Suspended")
                    {
                        error = "Your account has been suspended. Contact the Super Admin.";
                        return null;
                    }

                    int id = (int)reader["UserId"];
                    string name = reader["FullName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    // Create the right kind of object for the role (inheritance!)
                    if (role == "SuperAdmin")
                        return new SuperAdmin(id, name, username, email);
                    if (role == "ShopOwner")
                        return new ShopOwner(id, name, username, email,
                                             reader["ShopId"] == DBNull.Value ? 0 : (int)reader["ShopId"],
                                             reader["ShopName"].ToString());

                    return new Customer(id, name, username, email);
                }
            }
        }

        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new SqlParameter("@username", username));
            return (int)count > 0;
        }

        public bool EmailExists(string email)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new SqlParameter("@email", email));
            return (int)count > 0;
        }

        // Customers become Active immediately. Shop owners wait (Pending) for the Super Admin.
        public int Register(string fullName, string username, string password, string email,
                            string phone, string role, string shopName, string location)
        {
            string sql = @"INSERT INTO Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
                           VALUES (@name, @username, @hash, @email, @phone, @role, @status);

                           DECLARE @newId INT = SCOPE_IDENTITY();

                           IF @role = 'ShopOwner'
                               INSERT INTO Shops (OwnerId, ShopName, Location)
                               VALUES (@newId, @shop, @location);

                           SELECT @newId;";

            object newId = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@name", fullName),
                new SqlParameter("@username", username),
                new SqlParameter("@hash", PasswordHasher.Hash(password)),
                new SqlParameter("@email", email),
                new SqlParameter("@phone", phone),
                new SqlParameter("@role", role),
                new SqlParameter("@status", role == "ShopOwner" ? "Pending" : "Active"),
                new SqlParameter("@shop", (object)shopName ?? DBNull.Value),
                new SqlParameter("@location", (object)location ?? DBNull.Value));
            return Convert.ToInt32(newId);
        }

        // ---------- used by the Super Admin screen (9.7) ----------

        // All users, filtered by a search text (name / username / email), a role and a status.
        // 'All' means "do not filter by this column".
        public DataTable GetUsers(string search, string role, string status)
        {
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone, u.Role, u.Status,
                                  ISNULL(s.ShopName, '') AS Shop, u.CreatedAt AS Joined
                           FROM Users u
                           LEFT JOIN Shops s ON s.OwnerId = u.UserId
                           WHERE (u.FullName LIKE @search OR u.Username LIKE @search OR u.Email LIKE @search)
                             AND (@role = 'All'   OR u.Role = @role)
                             AND (@status = 'All' OR u.Status = @status)
                           ORDER BY u.UserId";

            return DbHelper.GetDataTable(sql,
                new SqlParameter("@search", "%" + search + "%"),
                new SqlParameter("@role", role),
                new SqlParameter("@status", status));
        }

        // Approve (Active) or suspend (Suspended). The Super Admin account can never be changed.
        public bool ChangeStatus(int userId, string newStatus)
        {
            int rows = DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Status = @status WHERE UserId = @id AND Role <> 'SuperAdmin'",
                new SqlParameter("@status", newStatus),
                new SqlParameter("@id", userId));
            return rows > 0;
        }

        public int CountUsers()
        {
            return (int)DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users");
        }

        public int CountByStatus(string status)
        {
            return (int)DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Status = @status",
                new SqlParameter("@status", status));
        }

        public decimal PlatformSales()
        {
            return Convert.ToDecimal(DbHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders"));
        }
    }
}
