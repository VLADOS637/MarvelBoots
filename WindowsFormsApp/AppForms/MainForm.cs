using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MarvelBoots.Models;
using WindowsFormsApp;
using MarvelBoots.MyUC;


namespace MarvelBoots.AppForms
{
    public partial class MainForm : Form
    {

        private Users _user;
        int roleRemember;

        public MainForm(Users user)
        {
            InitializeComponent();
            _user = user;
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            comboBoxFiltr.SelectedIndex = 0;
            comboBoxSort.SelectedIndex = 0;
            ShowProducts();
            if (_user != null)
            {
                labelUser.Text = $"{_user.FirstName} {_user.LastName}";
                List<Roles> roles = Program.context.Roles.Where(r => r.IdRole == _user.RoleId).ToList();
                foreach (Roles role in roles)
                {
                    toolStripRoleLabel.Text = role.RoleName.ToString();
                    roleRemember = _user.RoleId;
                }
            }
            else
            {
                labelUser.Text = "Гость";
                toolStripRoleLabel.Text = "Неавторизованный пользователь";
                comboBoxFiltr.Visible = false;
                comboBoxSort.Visible = false;
                textBoxSearch.Visible = false;
                pictureBoxOrders.Visible = false;
            }
        }

        private void ShowProducts()
        {
            int filtr;
            int sort;
            filtr = comboBoxFiltr.SelectedIndex;
            sort = comboBoxSort.SelectedIndex;
            List<Products> products = Program.context.Products.OrderBy(o => o.IdProduct).ToList();
            if (comboBoxFiltr.SelectedIndex > 0)
            {
                products = products.Where(p => p.CategoryId == comboBoxFiltr.SelectedIndex).ToList();
            }
            if (sort == 1) products = products.OrderBy(p => p.Price).ToList();
            if (sort == 2) products = products.OrderByDescending(p => p.Price).ToList();
            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                string search = textBoxSearch.Text.ToLower();
                List<ProductNames> productsNames = Program.context.ProductNames.Where(n => n.ProductName.ToLower().Contains(search)).ToList();
                List<Products> searchProducts = new List<Products>();
                foreach (ProductNames productName in productsNames)
                {
                    foreach (Products product in products)
                    {
                        if (product.ProductNameId == productName.IdProductName)
                        {
                            searchProducts.Add(product);
                        }
                    }
                }
                products = searchProducts;
            }
            foreach (Products product in products)
            {
                flowLayoutPanel.Controls.Add(new ProductControl(product, _user));
            }
        }

        private void ClearProducts()
        {
            splitContainer.Panel2.Controls[0].Controls.Clear();
        }

        public void RefreshProducts()
        {
            ClearProducts();
            ShowProducts();
        }

        private void comboBoxFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProducts();
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProducts();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshProducts();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OrderListForm orderListForm = new OrderListForm(_user);
            orderListForm.ShowDialog();
            RefreshProducts();
        }
    }
}
