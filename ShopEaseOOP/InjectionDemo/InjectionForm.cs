using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace InjectionDemo
{
    /// <summary>
    /// Lab 9.8 - runs the SAME login query two ways:
    ///   UNSAFE: the text of the username box is glued into the SQL command  -> can be attacked
    ///   SAFE:   the text is sent as an @parameter                           -> attack fails
    /// Try the username:  admin' --   (with any password)
    /// </summary>
    public class InjectionForm : Form
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ShopEaseDB"].ConnectionString;

        private TextBox txtUsername, txtPassword, txtSql;
        private Button btnUnsafe, btnSafe;
        private Label lblResult;

        public InjectionForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "InjectionDemo - SQL injection (Lab 09)";
            ClientSize = new Size(620, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9F);

            Label lblHelp = new Label();
            lblHelp.Text = "Type the username   admin' --   and any password, then press both buttons.";
            lblHelp.AutoSize = true;
            lblHelp.Location = new Point(16, 14);

            Label lblU = new Label();
            lblU.Text = "Username";
            lblU.AutoSize = true;
            lblU.Location = new Point(16, 52);
            txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.SetBounds(100, 48, 300, 25);

            Label lblP = new Label();
            lblP.Text = "Password";
            lblP.AutoSize = true;
            lblP.Location = new Point(16, 86);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.SetBounds(100, 82, 300, 25);

            btnUnsafe = new Button();
            btnUnsafe.Name = "btnUnsafe";
            btnUnsafe.Text = "UNSAFE login (concatenation)";
            btnUnsafe.BackColor = Color.MistyRose;
            btnUnsafe.SetBounds(100, 120, 200, 34);
            btnUnsafe.Click += btnUnsafe_Click;

            btnSafe = new Button();
            btnSafe.Name = "btnSafe";
            btnSafe.Text = "SAFE login (parameters)";
            btnSafe.BackColor = Color.Honeydew;
            btnSafe.SetBounds(310, 120, 200, 34);
            btnSafe.Click += btnSafe_Click;

            Label lblS = new Label();
            lblS.Text = "SQL sent to the server";
            lblS.AutoSize = true;
            lblS.Location = new Point(16, 172);
            txtSql = new TextBox();
            txtSql.Name = "txtSql";
            txtSql.Multiline = true;
            txtSql.ReadOnly = true;
            txtSql.ScrollBars = ScrollBars.Vertical;
            txtSql.Font = new Font("Consolas", 9F);
            txtSql.SetBounds(16, 194, 588, 110);

            lblResult = new Label();
            lblResult.Name = "lblResult";
            lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResult.SetBounds(16, 316, 588, 70);

            Controls.Add(lblHelp);
            Controls.Add(lblU);
            Controls.Add(txtUsername);
            Controls.Add(lblP);
            Controls.Add(txtPassword);
            Controls.Add(btnUnsafe);
            Controls.Add(btnSafe);
            Controls.Add(lblS);
            Controls.Add(txtSql);
            Controls.Add(lblResult);
        }

        // Same SHA-256 helper as ShopEase.Utils.PasswordHasher
        private static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // WRONG: the user's text is glued INTO the SQL command
        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users WHERE Username = '" + txtUsername.Text +
                         "' AND PasswordHash = '" + Hash(txtPassword.Text) + "'";
            txtSql.Text = sql;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                ShowResult(con, cmd, "UNSAFE");
            }
        }

        // RIGHT: the SQL text never changes; the user's text travels as a parameter
        private void btnSafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users WHERE Username = @username AND PasswordHash = @hash";
            txtSql.Text = sql + Environment.NewLine + Environment.NewLine +
                          "@username = '" + txtUsername.Text + "'" + Environment.NewLine +
                          "@hash     = '" + Hash(txtPassword.Text) + "'";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@hash", Hash(txtPassword.Text));
                ShowResult(con, cmd, "SAFE");
            }
        }

        private void ShowResult(SqlConnection con, SqlCommand cmd, string mode)
        {
            try
            {
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblResult.ForeColor = mode == "UNSAFE" ? Color.Firebrick : Color.DarkGreen;
                        lblResult.Text = mode + ": LOGIN SUCCESS as " + reader["FullName"] +
                                         " (" + reader["Role"] + ")" +
                                         (mode == "UNSAFE" ? "\nThe password check was bypassed!" : "");
                    }
                    else
                    {
                        lblResult.ForeColor = Color.DarkGreen;
                        lblResult.Text = mode + ": login refused (no such user / wrong password).";
                    }
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Color.DarkOrange;
                lblResult.Text = mode + ": SQL error - " + ex.Message;
            }
        }
    }
}
