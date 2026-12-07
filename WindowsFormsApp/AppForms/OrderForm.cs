using MarvelBoots.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp;

namespace MarvelBoots.AppForms
{
    public partial class OrderForm : Form
    {
        private Products _product;
        private Users _user;
        private Orders _order;
        private OrderItems _orderItem;
        private int _actualUnitPrice;

        public OrderForm(Products product, Users user)
        {
            InitializeComponent();
            _product = product;
            _user = user;
            _orderItem = new OrderItems();
        }

        public OrderForm(OrderItems orderItem, Users user)
        {
            InitializeComponent();
            _orderItem = orderItem;
            _user = user;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            if (!_orderItem.isNew)
            {
                labelOrder.Text = "Редактирование заказа";

                List<Products> products = Program.context.Products.Where(p =>
                    p.ProductNameId == _orderItem.NameProductId &&
                    p.CategoryId == _orderItem.CategoryId &&
                    p.ProductionId == _orderItem.ProductionId).ToList();

                foreach (Products product in products)
                {
                    _product = product;
                }
            }
            else
            {
                labelOrder.Text = "Оформление заказа";
            }

            if (_product == null) return;

            _actualUnitPrice = _product.Price;

            if (_orderItem.isNew)
            {
                int currentYear = DateTime.Now.Year;
                bool hasAprilOrders = false;

                List<Orders> aprilOrders = Program.context.Orders
                    .Where(o => o.OrderDate.Month == 4 && o.OrderDate.Year == currentYear)
                    .ToList();

                List<OrderItems> productOrderItems = Program.context.OrderItems
                    .Where(i => i.NameProductId == _product.ProductNameId &&
                                i.CategoryId == _product.CategoryId &&
                                i.ProductionId == _product.ProductionId)
                    .ToList();

                foreach (Orders order in aprilOrders)
                {
                    foreach (OrderItems item in productOrderItems)
                    {
                        if (item.OrderId == order.IdOrder)
                        {
                            hasAprilOrders = true;
                            break;
                        }
                    }
                    if (hasAprilOrders) break;
                }

                if (!hasAprilOrders)
                {
                    _actualUnitPrice = (int)(_product.Price * 0.75);
                }
            }
            else
            {
                _actualUnitPrice = _orderItem.UnitPrice;
            }

            List<ProductNames> productsName = Program.context.ProductNames.Where(p => p.IdProductName == _product.ProductNameId).ToList();
            foreach (ProductNames productName in productsName)
            {
                labelName.Text = $"Название: {productName.ProductName}";
            }

            List<Productions> productions = Program.context.Productions.Where(p => p.IdProduction == _product.ProductionId).ToList();
            foreach (Productions production in productions)
            {
                labelProduction.Text = $"Производитель: {production.ProductionName}";
            }

            List<Categories> categories = Program.context.Categories.Where(c => c.IdCategory == _product.CategoryId).ToList();
            foreach (Categories categorie in categories)
            {
                labelCategory.Text = $"Категория: {categorie.CategoryName}"; ;
            }

            string imagePath = Path.Combine(Application.StartupPath, "images", _product.Image);
            if (!string.IsNullOrWhiteSpace(_product.Image) && File.Exists(imagePath))
            {
                pictureBoxProduct.Image = Image.FromFile(imagePath);
            }
            else
            {
                pictureBoxProduct.Image = Properties.Resources.picture;
            }

            labelDescription.Text = $"Описание: {_product.Description}";
            labelComposition.Text = labelComposition.Text = $"Состав: {_product.Compositon}"; ;

            List<ProductSizes> productSizes = Program.context.ProductSizes.Where(p => p.ProductId == _product.IdProduct).ToList();

            productSizeComboBox.DataSource = productSizes;
            productSizeComboBox.DisplayMember = "ProductSize";
            productSizeComboBox.ValueMember = "IdProductSize";

            stockCurrentComboBox.DataSource = productSizes;
            stockCurrentComboBox.DisplayMember = "StockCurrent";
            stockCurrentComboBox.ValueMember = "IdProductSize";

            if (!_orderItem.isNew)
            {
                foreach (ProductSizes size in productSizes)
                {
                    if (size.ProductSize == _orderItem.Size)
                    {
                        productSizeComboBox.SelectedItem = size;
                        break;
                    }
                }
            }

            UpdateNumericLimits();

            if (!_orderItem.isNew && numericUpDownQuantity.Maximum >= _orderItem.Quantity)
            {
                numericUpDownQuantity.Value = _orderItem.Quantity;
            }

            UpdateTotalPrice();
        }

        private void UpdateNumericLimits()
        {
            if (productSizeComboBox.SelectedItem is ProductSizes selectedSize)
            {
                int maxAvailable = selectedSize.StockCurrent;

                if (!_orderItem.isNew && selectedSize.ProductSize == _orderItem.Size)
                {
                    maxAvailable += _orderItem.Quantity;
                }

                if (maxAvailable > 0)
                {
                    numericUpDownQuantity.Enabled = true;
                    numericUpDownQuantity.Minimum = 1;
                    numericUpDownQuantity.Maximum = maxAvailable;
                    if (numericUpDownQuantity.Value > maxAvailable)
                    {
                        numericUpDownQuantity.Value = maxAvailable;
                    }
                    pictureBoxConfirm.Visible = (_user != null);
                }
                else
                {
                    numericUpDownQuantity.Minimum = 0;
                    numericUpDownQuantity.Maximum = 0;
                    numericUpDownQuantity.Value = 0;
                    numericUpDownQuantity.Enabled = false;
                    pictureBoxConfirm.Visible = false;
                }
            }
        }

        private void UpdateTotalPrice()
        {
            if (_product == null) return;
            int quantity = (int)numericUpDownQuantity.Value;
            int totalPrice = _actualUnitPrice * quantity;
            labelPrice.Text = $"Цена {totalPrice.ToString()} руб.";
        }

        private void productSizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateNumericLimits();
            UpdateTotalPrice();
        }

        private void numericUpDownQuantity_ValueChanged_1(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void GeneralValidate()
        {
            if (_user == null)
            {
                throw new Exception("Оформлять и изменять заказы могут только авторизованные пользователи!");
            }
            if (productSizeComboBox.SelectedItem == null)
            {
                throw new Exception("Выберите размер!");
            }
            if (numericUpDownQuantity.Value <= 0)
            {
                throw new Exception("Количество должно быть больше 0!");
            }
        }

        private void FillModelFields()
        {
            ProductSizes selectedSize = (ProductSizes)productSizeComboBox.SelectedItem;
            int quantity = (int)numericUpDownQuantity.Value;

            if (_orderItem.isNew)
            {
                _order = new Orders();
                _order.OrderDate = DateTime.Today;
                _order.UserId = _user.IdUser;

                _orderItem.CategoryId = _product.CategoryId;
                _orderItem.NameProductId = _product.ProductNameId;
                _orderItem.ProductionId = _product.ProductionId;
                _orderItem.Size = (int)selectedSize.ProductSize;
                _orderItem.Quantity = quantity;
                _orderItem.UnitPrice = _actualUnitPrice;

                selectedSize.StockCurrent -= quantity;
            }
            else
            {
                List<ProductSizes> oldSizes = Program.context.ProductSizes.Where(s =>
                    s.ProductId == _product.IdProduct &&
                    s.ProductSize == _orderItem.Size).ToList();

                foreach (ProductSizes oldSize in oldSizes)
                {
                    oldSize.StockCurrent += _orderItem.Quantity;
                }

                selectedSize.StockCurrent -= quantity;

                _orderItem.Size = (int)selectedSize.ProductSize;
                _orderItem.Quantity = quantity;
            }
        }

        private void pictureBoxConfirm_Click_1(object sender, EventArgs e)
        {
            try
            {
                GeneralValidate();
                string question = _orderItem.isNew ? "Подтвердить оформление заказа?" : "Сохранить изменения в заказе?";
                DialogResult result = MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    FillModelFields();

                    if (_orderItem.isNew)
                    {
                        Program.context.Orders.Add(_order);
                        Program.context.SaveChanges();

                        _orderItem.OrderId = _order.IdOrder;
                        Program.context.OrderItems.Add(_orderItem);
                    }

                    Program.context.SaveChanges();

                    string successMsg = _orderItem.isNew ? "Заказ успешно оформлен!" : "Заказ успешно обновлён!";
                    MessageBox.Show(successMsg, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
