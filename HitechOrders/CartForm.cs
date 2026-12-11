using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HitechOrders
{
    public partial class CartForm : Form
    {
        // Список, где хранится корзина
        public static List<CartItem> Cart = new List<CartItem>();

        public CartForm()
        {
            InitializeComponent();
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            LoadClients();
            UpdateCartDisplay();
        }

        private void LoadClients()
        {
            string query = "SELECT ClientID, LastName + ' ' + FirstName + ' ' + MiddleName AS FIO FROM Clients";
            DataTable dt = DataAccess.GetData(query);
            cmbClient.DataSource = dt;
            cmbClient.DisplayMember = "FIO";
            cmbClient.ValueMember = "ClientID";
        }

        public void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = Cart;
            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"].Visible = false;

            decimal total = 0;
            foreach (var item in Cart)
            {
                total += item.Price * item.Quantity;
            }

            // Скидка 5% от 50000 (по ТЗ)
            if (total > 50000)
            {
                total = total * 0.95m;
                lblTotal.Text = $"Итого со скидкой 5%: {total:N2} руб.";
            }
            else
            {
                lblTotal.Text = $"Итого: {total:N2} руб.";
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null)
            {
                Cart.RemoveAt(dgvCart.CurrentRow.Index);
                UpdateCartDisplay();
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (Cart.Count == 0) { MessageBox.Show("Корзина пуста!"); return; }
            if (cmbClient.SelectedValue == null) { MessageBox.Show("Выберите клиента!"); return; }

            int clientId = (int)cmbClient.SelectedValue;

            // 1. Создаем сам заказ
            string queryOrder = "INSERT INTO Orders (OrderDate, ClientID) OUTPUT INSERTED.OrderID VALUES (GETDATE(), @clientId)";
            SqlParameter[] p1 = { new SqlParameter("@clientId", clientId) };

            DataTable dtOrder = DataAccess.GetData(queryOrder, p1);
            int orderId = (int)dtOrder.Rows[0][0];

            // 2. Сохраняем товары и вычитаем со склада
            foreach (var item in Cart)
            {
                string getItemId = "SELECT TOP 1 ItemID FROM ProductItems WHERE ProductID = @prodId AND Quantity >= @qty";
                SqlParameter[] pFind = {
                    new SqlParameter("@prodId", item.ProductId),
                    new SqlParameter("@qty", item.Quantity)
                };
                DataTable dtItem = DataAccess.GetData(getItemId, pFind);

                if (dtItem.Rows.Count > 0)
                {
                    int itemId = (int)dtItem.Rows[0][0];
                    string queryItem = "INSERT INTO OrderItems (OrderID, ItemID, Quantity, UnitPrice) VALUES (@orderId, @itemId, @qty, @price)";
                    SqlParameter[] p2 = {
                        new SqlParameter("@orderId", orderId),
                        new SqlParameter("@itemId", itemId),
                        new SqlParameter("@qty", item.Quantity),
                        new SqlParameter("@price", item.Price)
                    };
                    DataAccess.ExecuteQuery(queryItem, p2);

                    // Вычитаем остаток
                    string queryUpdateStock = "UPDATE ProductItems SET Quantity = Quantity - @qty WHERE ItemID = @itemId";
                    SqlParameter[] p3 = {
                        new SqlParameter("@qty", item.Quantity),
                        new SqlParameter("@itemId", itemId)
                    };
                    DataAccess.ExecuteQuery(queryUpdateStock, p3);
                }
            }

            MessageBox.Show("Заказ успешно оформлен!");
            Cart.Clear();
            UpdateCartDisplay();
        }

        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null)
            {
                CartForm.Cart.RemoveAt(dgvCart.CurrentRow.Index);
                UpdateCartDisplay();
            }
        }

        private void btnCheckout_Click_1(object sender, EventArgs e)
        {
            if (Cart.Count == 0) { MessageBox.Show("Корзина пуста!"); return; }
            if (cmbClient.SelectedValue == null) { MessageBox.Show("Выберите клиента!"); return; }

            int clientId = (int)cmbClient.SelectedValue;

            // 1. Создаем заказ
            string queryOrder = "INSERT INTO Orders (OrderDate, ClientID) OUTPUT INSERTED.OrderID VALUES (GETDATE(), @clientId)";
            System.Data.SqlClient.SqlParameter[] p1 = { new System.Data.SqlClient.SqlParameter("@clientId", clientId) };

            System.Data.DataTable dtOrder = DataAccess.GetData(queryOrder, p1);
            int orderId = (int)dtOrder.Rows[0][0];

            // 2. Сохраняем товары и вычитаем со склада
            foreach (var item in Cart)
            {
                string getItemId = "SELECT TOP 1 ItemID FROM ProductItems WHERE ProductID = @prodId AND Quantity >= @qty";
                System.Data.SqlClient.SqlParameter[] pFind = {
            new System.Data.SqlClient.SqlParameter("@prodId", item.ProductId),
            new System.Data.SqlClient.SqlParameter("@qty", item.Quantity)
        };
                System.Data.DataTable dtItem = DataAccess.GetData(getItemId, pFind);

                if (dtItem.Rows.Count > 0)
                {
                    int itemId = (int)dtItem.Rows[0][0];
                    string queryItem = "INSERT INTO OrderItems (OrderID, ItemID, Quantity, UnitPrice) VALUES (@orderId, @itemId, @qty, @price)";
                    System.Data.SqlClient.SqlParameter[] p2 = {
                new System.Data.SqlClient.SqlParameter("@orderId", orderId),
                new System.Data.SqlClient.SqlParameter("@itemId", itemId),
                new System.Data.SqlClient.SqlParameter("@qty", item.Quantity),
                new System.Data.SqlClient.SqlParameter("@price", item.Price)
            };
                    DataAccess.ExecuteQuery(queryItem, p2);

                    // Вычитаем остаток
                    string queryUpdateStock = "UPDATE ProductItems SET Quantity = Quantity - @qty WHERE ItemID = @itemId";
                    System.Data.SqlClient.SqlParameter[] p3 = {
                new System.Data.SqlClient.SqlParameter("@qty", item.Quantity),
                new System.Data.SqlClient.SqlParameter("@itemId", itemId)
            };
                    DataAccess.ExecuteQuery(queryUpdateStock, p3);
                }
            }

            MessageBox.Show("Заказ успешно оформлен!");
            Cart.Clear();
            UpdateCartDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddClientForm form = new AddClientForm();
            form.ShowDialog();
            LoadClients(); 
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}