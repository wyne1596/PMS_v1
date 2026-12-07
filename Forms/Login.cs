// Login window: checks the username and password against the database and signs in Active accounts.

using Krypton.Toolkit;
using MySql.Data.MySqlClient;
using PMS_v1.Database;
using PMS_v1.ExceptionHandler;
using PMS_v1.Helper;

namespace PMS_v1.Forms
{

    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            PasswordToggle.Attach(txtPassword, btnShowHidePass);

            btnLogin.StateNormal.Content.ShortText.Color1 = Color.White;
            btnLogin.StateTracking.Content.ShortText.Color1 = Color.FromArgb(116, 219, 219);   // hover color
            btnLogin.StatePressed.Content.ShortText.Color1 = Color.White;     // clicked color

            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            const string sql = @"SELECT u.USER_ID, u.PERSONNEL_ID, u.PASSWORD, u.ROLE, u.ACCOUNT_STATUS,
                                 p.FIRST_NAME, p.LAST_NAME, p.POSITION, p.EMPLOYEE_NO, p.EMPLOYMENT_STATUS
                                 FROM `SYSTEM_USER` u
                                 JOIN PERSONNEL p ON p.PERSONNEL_ID = u.PERSONNEL_ID
                                 WHERE u.USERNAME = @user";

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read() || !BCrypt.Net.BCrypt.Verify(password, reader.GetString("PASSWORD")))
                        {
                            MessageBox.Show("INVALID USERNAME OR PASSWORD.");
                            return;
                        }

                        // Only Active accounts may sign in (Settings can mark an account Inactive, Suspended or Locked)
                        string accountStatus = reader.GetString("ACCOUNT_STATUS");
                        if (accountStatus != "Active")
                        {
                            MessageBox.Show($"This account is {accountStatus.ToLower()}.\nContact your administrator.");
                            return;
                        }

                        // An employee on leave, resigned or terminated may not sign in, even with an Active account
                        string employmentStatus = reader.GetString("EMPLOYMENT_STATUS");
                        if (employmentStatus != "Active")
                        {
                            MessageBox.Show($"This employee record is {employmentStatus.ToLower()}.\nContact your administrator.");
                            return;
                        }

                        Helper.Session.Role = reader.GetString("ROLE");
                        Helper.Session.UserId = reader.GetInt32("USER_ID");
                        Helper.Session.PersonnelId = reader.GetInt32("PERSONNEL_ID");

                        string fullName = reader.GetString("FIRST_NAME") + " " + reader.GetString("LAST_NAME");
                        string position = reader.IsDBNull(reader.GetOrdinal("POSITION"))
                                                   ? "" : reader.GetString("POSITION");
                        string employeeNo = reader.GetString("EMPLOYEE_NO");

                        using (var c2 = Db.GetConnection())
                        using (var up = new MySqlCommand("UPDATE `SYSTEM_USER` SET LAST_LOGIN = NOW() WHERE USER_ID = @id", c2))
                        {
                            up.Parameters.AddWithValue("@id", Helper.Session.UserId);
                            c2.Open();
                            up.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Welcome, {fullName}.\nPosition: {position}.\nNo. : {employeeNo}", "Login Successful");

                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(this, ex);
            }
        }

        private void lnklblSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            using (var signUp = new SignUp())
            {
                signUp.ShowDialog();

            }
            this.Show();
            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}