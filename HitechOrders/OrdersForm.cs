using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HitechOrders
{
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadOrders();

            // По ТЗ удалять может только администратор
            if (CurrentUser.Role != "Admin" && CurrentUser.Role != "Администратор")
            {
                btnDeleteOrder.Visible = false;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;

            int orderId = (int)dgvOrders.CurrentRow.Cells["OrderID"].Value;

            if (MessageBox.Show("Удалить этот заказ?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Возвращаем остатки на склад
                string queryGetItems = "SELECT ItemID, Quantity FROM OrderItems WHERE OrderID = @id";
                SqlParameter[] p1 = { new SqlParameter("@id", orderId) };
                DataTable dtItems = DataAccess.GetData(queryGetItems, p1);

                foreach (DataRow row in dtItems.Rows)
                {
                    int itemId = (int)row["ItemID"];
                    int qty = (int)row["Quantity"];

                    string queryUpdateStock = "UPDATE ProductItems SET Quantity = Quantity + @qty WHERE ItemID = @itemId";
                    SqlParameter[] p2 = { new SqlParameter("@qty", qty), new SqlParameter("@itemId", itemId) };
                    DataAccess.ExecuteQuery(queryUpdateStock, p2);
                }

                // Удаляем заказ (позиции удалятся каскадно)
                string queryDelete = "DELETE FROM Orders WHERE OrderID = @id";
                SqlParameter[] p3 = { new SqlParameter("@id", orderId) };
                DataAccess.ExecuteQuery(queryDelete, p3);

                MessageBox.Show("Заказ удален, остатки возвращены.");
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            string query = @"SELECT o.OrderID, o.OrderDate, c.LastName + ' ' + c.FirstName AS ClientFIO, 
                             ISNULL(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalSum
                             FROM Orders o
                             JOIN Clients c ON o.ClientID = c.ClientID
                             LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID
                             GROUP BY o.OrderID, o.OrderDate, c.LastName, c.FirstName
                             ORDER BY o.OrderDate DESC";

            DataTable dt = DataAccess.GetData(query);
            dgvOrders.DataSource = dt;

            if (dgvOrders.Columns["OrderID"] != null) dgvOrders.Columns["OrderID"].HeaderText = "Номер заказа";
            if (dgvOrders.Columns["OrderDate"] != null) dgvOrders.Columns["OrderDate"].HeaderText = "Дата";
            if (dgvOrders.Columns["ClientFIO"] != null) dgvOrders.Columns["ClientFIO"].HeaderText = "Клиент";
            if (dgvOrders.Columns["TotalSum"] != null) dgvOrders.Columns["TotalSum"].HeaderText = "Сумма (руб.)";
        }


    }
}
