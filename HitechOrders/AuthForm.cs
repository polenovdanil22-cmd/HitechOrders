using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HitechOrders
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();

            if (string.IsNullOrEmpty(login))
            {
                lblError.Text = "Введите логин!";
                return;
            }

            //ищем пользователя в базе данныз по его логину
            string query = @"SELECT u.UserID, u.Login, r.RoleName, u.LastName, u.FirstName, u.MiddleName 
                             FROM Users u 
                             JOIN Roles r ON u.RoleID = r.RoleID 
                             WHERE u.Login = @login";

            System.Data.SqlClient.SqlParameter[] parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@login", login)
            };

            System.Data.DataTable dt = DataAccess.GetData(query, parameters);

            if (dt.Rows.Count > 0)
            {
                //когда программа запомнила данные, то открываем каталог - 2 форму MainForm 
                CurrentUser.Login = login;
                CurrentUser.Role = dt.Rows[0]["RoleName"].ToString();
                CurrentUser.FIO = $"{dt.Rows[0]["LastName"]} {dt.Rows[0]["FirstName"]} {dt.Rows[0]["MiddleName"]}".Trim();

                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Пользователь с таким логином не найден!";
            }
        }
    }
}
