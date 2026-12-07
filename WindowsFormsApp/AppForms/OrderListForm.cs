using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MarvelBoots.Models;
using MarvelBoots.MyUC;
using WindowsFormsApp;

namespace MarvelBoots.AppForms
{
    public partial class OrderListForm : Form
    {
        private Users _user;

        public OrderListForm(Users user)
        {
            InitializeComponent();
            _user = user;
        }

        private void OrderListForm_Load(object sender, EventArgs e)
        {
            comboBoxFiltr.SelectedIndex = 0;
            comboBoxSort.SelectedIndex = 0;

            if (_user.RoleId == 1)
            {
                comboBoxUser.Visible = false;
            }
            else
            {
                comboBoxUser.Items.Add("Все пользователи");
                List<Users> users = Program.context.Users.ToList();
                foreach (Users u in users)
                {
                    comboBoxUser.Items.Add($"{u.LastName} {u.FirstName}");
                }
                comboBoxUser.SelectedIndex = 0;
            }

            ShowOrders();
        }

        private void ShowOrders()
        {
            List<OrderItems> orderItems = Program.context.OrderItems.OrderByDescending(o => o.IdOrderItem).ToList();

            if (_user.RoleId == 1)
            {
                List<Orders> userOrders = Program.context.Orders.Where(o => o.UserId == _user.IdUser).ToList();
                List<OrderItems> clientItems = new List<OrderItems>();

                foreach (Orders order in userOrders)
                {
                    foreach (OrderItems item in orderItems)
                    {
                        if (item.OrderId == order.IdOrder)
                        {
                            clientItems.Add(item);
                        }
                    }
                }
                orderItems = clientItems;
            }

            if (comboBoxFiltr.SelectedIndex > 0)
            {
                orderItems = orderItems.Where(i => i.CategoryId == comboBoxFiltr.SelectedIndex).ToList();
            }

            if (comboBoxUser.Visible && comboBoxUser.SelectedIndex > 0)
            {
                string selectedUserFio = comboBoxUser.SelectedItem.ToString();
                List<Users> users = Program.context.Users.ToList();
                int selectedUserId = 0;

                foreach (Users u in users)
                {
                    if ($"{u.LastName} {u.FirstName}" == selectedUserFio)
                    {
                        selectedUserId = u.IdUser;
                        break;
                    }
                }

                List<Orders> userOrders = Program.context.Orders.Where(o => o.UserId == selectedUserId).ToList();
                List<OrderItems> userFilteredItems = new List<OrderItems>();

                foreach (Orders order in userOrders)
                {
                    foreach (OrderItems item in orderItems)
                    {
                        if (item.OrderId == order.IdOrder)
                        {
                            userFilteredItems.Add(item);
                        }
                    }
                }

                orderItems = userFilteredItems;
            }

            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                string search = textBoxSearch.Text.ToLower();
                List<ProductNames> productsNames = Program.context.ProductNames.Where(n => n.ProductName.ToLower().Contains(search)).ToList();
                List<OrderItems> searchItems = new List<OrderItems>();

                foreach (ProductNames productName in productsNames)
                {
                    foreach (OrderItems item in orderItems)
                    {
                        if (item.NameProductId == productName.IdProductName)
                        {
                            searchItems.Add(item);
                        }
                    }
                }

                orderItems = searchItems;
            }

            int sort = comboBoxSort.SelectedIndex;
            if (sort == 1)
            {
                orderItems = orderItems.OrderBy(i => i.UnitPrice * i.Quantity).ToList();
            }
            else if (sort == 2)
            {
                orderItems = orderItems.OrderByDescending(i => i.UnitPrice * i.Quantity).ToList();
            }

            if (orderItems.Count == 0)
            {
                labelEmpty.Visible = true;
            }
            else
            {
                labelEmpty.Visible = false;
                foreach (OrderItems item in orderItems)
                {
                    flowLayoutPanelOrder.Controls.Add(new OrderControl(item, _user));
                }
            }
        }

        private void ClearOrders()
        {
            flowLayoutPanelOrder.Controls.Clear();
            flowLayoutPanelOrder.Controls.Add(labelEmpty);
        }

        public void RefreshOrders()
        {
            ClearOrders();
            ShowOrders();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void comboBoxFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void comboBoxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshOrders();
        }
    }
}
