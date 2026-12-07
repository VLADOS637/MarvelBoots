using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MarvelBoots.AppForms;
using MarvelBoots.Models;
using WindowsFormsApp;

namespace MarvelBoots.MyUC
{
    public partial class OrderControl : UserControl
    {
        private OrderItems _orderItem;
        private Users _user;

        public OrderControl(OrderItems orderItem, Users user)
        {
            InitializeComponent();
            _orderItem = orderItem;
            _user = user;
        }

        private void OrderControl_Load_1(object sender, EventArgs e)
        {
            buttonCancelOrder.Text = "Отменить заказ";

            List<ProductNames> productsName = Program.context.ProductNames.Where(p => p.IdProductName == _orderItem.NameProductId).ToList();
            foreach (ProductNames productName in productsName)
            {
                labelNameProductOrder.Text = $"Название: {productName.ProductName}";
            }

            // Картинка товара (находим товар по NameProductId, CategoryId и ProductionId)
            List<Products> products = Program.context.Products.Where(p =>
                p.ProductNameId == _orderItem.NameProductId &&
                p.CategoryId == _orderItem.CategoryId &&
                p.ProductionId == _orderItem.ProductionId).ToList();

            foreach (Products product in products)
            {
                string imagePath = Path.Combine(Application.StartupPath, "images", product.Image);
                if (!string.IsNullOrWhiteSpace(product.Image) && File.Exists(imagePath))
                {
                    pictureBoxProductOrder.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pictureBoxProductOrder.Image = Properties.Resources.picture;
                }
            }

            // Размер, количество и общая сумма
            labelSize.Text = "Размер: " + _orderItem.Size.ToString();
            labelQuantity.Text = "Количество: " + _orderItem.Quantity.ToString() + " шт.";
            int sum = _orderItem.UnitPrice * _orderItem.Quantity;
            labelSum.Text = "Сумма: " + sum.ToString() + " руб.";

            // Дата заказа и ФИО клиента
            List<Orders> orders = Program.context.Orders.Where(o => o.IdOrder == _orderItem.OrderId).ToList();
            foreach (Orders order in orders)
            {
                labelDate.Text = "Дата: " + order.OrderDate.ToShortDateString();

                List<Users> users = Program.context.Users.Where(u => u.IdUser == order.UserId).ToList();
                foreach (Users user in users)
                {
                    labelFIO.Text = $"Покупатель: {user.LastName} {user.FirstName} {user.PatronymicName}";
                }
            }
        }

        // Удаление/отмена позиции заказа (доступно клиенту, менеджеру и админу)
        private void buttonCancelOrder_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить эту позицию из заказа?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Возвращаем товар обратно на склад
                List<Products> products = Program.context.Products.Where(p =>
                    p.ProductNameId == _orderItem.NameProductId &&
                    p.CategoryId == _orderItem.CategoryId &&
                    p.ProductionId == _orderItem.ProductionId).ToList();

                foreach (Products product in products)
                {
                    List<ProductSizes> sizes = Program.context.ProductSizes.Where(s =>
                        s.ProductId == product.IdProduct &&
                        s.ProductSize == _orderItem.Size).ToList();

                    foreach (ProductSizes size in sizes)
                    {
                        size.StockCurrent += _orderItem.Quantity;
                    }
                }

                int orderId = _orderItem.OrderId;
                Program.context.OrderItems.Remove(_orderItem);
                Program.context.SaveChanges();

                // Если в заказе больше не осталось позиций — удаляем и сам заказ
                List<OrderItems> remainingItems = Program.context.OrderItems.Where(i => i.OrderId == orderId).ToList();
                if (remainingItems.Count == 0)
                {
                    List<Orders> orders = Program.context.Orders.Where(o => o.IdOrder == orderId).ToList();
                    foreach (Orders order in orders)
                    {
                        Program.context.Orders.Remove(order);
                    }
                    Program.context.SaveChanges();
                }

                OrderListForm listForm = (OrderListForm)this.ParentForm;
                listForm.RefreshOrders();
            }
        }

        // Клик по карточке: редактирование заказа ТОЛЬКО для Администратора (RoleId == 2)
        private void OrderControl_Click_1(object sender, EventArgs e)
        {
            if (_user != null && _user.RoleId == 2)
            {
                OrderForm orderForm = new OrderForm(_orderItem, _user);
                DialogResult result = orderForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    OrderListForm listForm = (OrderListForm)this.ParentForm;
                    listForm.RefreshOrders();
                }
            }
        }
    }
}
