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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //показываем ФИО и роль того, кто вошел в профиль
            lblUserInfo.Text = $"{CurrentUser.FIO} ({CurrentUser.Role})";

            //настраивание таблицы
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.AllowUserToAddRows = false;

            LoadCategories();
            LoadProducts();

            //скрываем кнопку заказов для обычных пользователей тк она для админа или менеджера
            if (CurrentUser.Role == "User" || CurrentUser.Role == "Пользователь")
            {
                btnOrders.Visible = false;
            }

        }

        private void LoadCategories()
        {
            string query = "SELECT CategoryID, CategoryName FROM Categories";
            System.Data.DataTable dt = DataAccess.GetData(query);

            cmbCategory.DataSource = dt;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.SelectedIndex = -1; //чтобы по умолчанию ничего не было выбрано
        }

        private void LoadProducts()
        {
            //создаем запрос - мы берем товары и считаем их общий остаток на складе
            string query = @"SELECT p.ProductID, p.ProductName, p.Manufacturer, p.Price, 
                             ISNULL(SUM(pi.Quantity), 0) AS TotalQuantity
                             FROM Products p
                             LEFT JOIN ProductItems pi ON p.ProductID = pi.ProductID
                             GROUP BY p.ProductID, p.ProductName, p.Manufacturer, p.Price";

            System.Data.DataTable dt = DataAccess.GetData(query);
            dgvProducts.DataSource = dt;

            //прячем колонку с id
            if (dgvProducts.Columns["ProductID"] != null)
                dgvProducts.Columns["ProductID"].Visible = false;

            //даем русские названия заголовкам
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"].HeaderText = "Название";
            if (dgvProducts.Columns["Manufacturer"] != null) dgvProducts.Columns["Manufacturer"].HeaderText = "Производитель";
            if (dgvProducts.Columns["Price"] != null) dgvProducts.Columns["Price"].HeaderText = "Цена (руб.)";
            if (dgvProducts.Columns["TotalQuantity"] != null) dgvProducts.Columns["TotalQuantity"].HeaderText = "Остаток (шт.)";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            int categoryId = cmbCategory.SelectedValue != null ? (int)cmbCategory.SelectedValue : 0;

            //строим запрос в зависимости от того, что ввели
            string query = @"SELECT p.ProductID, p.ProductName, p.Manufacturer, p.Price, 
                             ISNULL(SUM(pi.Quantity), 0) AS TotalQuantity
                             FROM Products p
                             LEFT JOIN ProductItems pi ON p.ProductID = pi.ProductID
                             WHERE 1=1"; //нужно, чтобы удобно добавлять условия через AND

            if (!string.IsNullOrEmpty(searchText))
            {
                query += " AND p.ProductName LIKE @search";
            }
            if (categoryId > 0)
            {
                query += " AND p.CategoryID = @categoryId";
            }

            query += " GROUP BY p.ProductID, p.ProductName, p.Manufacturer, p.Price";

            //формируем параметры
            System.Collections.Generic.List<System.Data.SqlClient.SqlParameter> parameters = new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>();

            if (!string.IsNullOrEmpty(searchText))
                parameters.Add(new System.Data.SqlClient.SqlParameter("@search", "%" + searchText + "%"));

            if (categoryId > 0)
                parameters.Add(new System.Data.SqlClient.SqlParameter("@categoryId", categoryId));

            System.Data.DataTable dt = DataAccess.GetData(query, parameters.ToArray());
            dgvProducts.DataSource = dt;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            CartForm cart = new CartForm();
            cart.Show();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            int productId = (int)dgvProducts.CurrentRow.Cells["ProductID"].Value;
            string name = dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();
            decimal price = (decimal)dgvProducts.CurrentRow.Cells["Price"].Value;

            var existingItem = CartForm.Cart.Find(x => x.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                CartForm.Cart.Add(new CartItem { ProductId = productId, ProductName = name, Price = price, Quantity = 1 });
            }
            MessageBox.Show("Товар добавлен в корзину!");
        }
    }
}
