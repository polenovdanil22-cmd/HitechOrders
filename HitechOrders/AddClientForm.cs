using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HitechOrders
{
    public partial class AddClientForm : Form
    {
        public AddClientForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите хотя бы фамилию и имя!");
                return;
            }

            string query = "INSERT INTO Clients (LastName, FirstName, MiddleName) VALUES (@last, @first, @middle)";
            SqlParameter[] p = {
                new SqlParameter("@last", txtLastName.Text.Trim()),
                new SqlParameter("@first", txtFirstName.Text.Trim()),
                new SqlParameter("@middle", txtMiddleName.Text.Trim())
            };

            DataAccess.ExecuteQuery(query, p);
            MessageBox.Show("Клиент успешно добавлен!");
            this.Close(); // Закрываем окно после сохранения
        }


        private void txtLastName_TextChanged(object sender, EventArgs e) { }
        private void txtFirstName_TextChanged(object sender, EventArgs e) { }
        private void txtMiddleName_TextChanged(object sender, EventArgs e) { }


    }
}