using MarvelBoots.AppForms;
using MarvelBoots.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp;

namespace MarvelBoots.MyUC
{
    public partial class ProductControl : UserControl
    {

        private Products _product;
        private Users _user;

        public ProductControl(Products product, Users user)
        {
            InitializeComponent();
            _product = product;
            _user = user;
        }

        private void ProductControl_Load(object sender, EventArgs e)
        {
            List<ProductNames> productsName = Program.context.ProductNames.Where(p => p.IdProductName == _product.ProductNameId).ToList();
            foreach (ProductNames productName in productsName) 
            {
                labelName.Text = $"Название: {productName.ProductName}";
            }
            List<Productions> productions = Program.context.Productions.Where(p => p.IdProduction == _product.ProductionId).ToList();
            foreach(Productions production in productions)
            {
                labelProduction.Text = $"Производитель: {production.ProductionName}";
            }
            string imagePath = Path.Combine(Application.StartupPath, "Images", _product.Image);
            if (!string.IsNullOrWhiteSpace(_product.Image) && File.Exists(imagePath))
            {
                pictureBoxProduct.Image = Image.FromFile(imagePath);
            }
            else
            {
                pictureBoxProduct.Image = Properties.Resources.picture;
            }
            List<Categories> categories = Program.context.Categories.Where(c => c.IdCategory == _product.CategoryId).ToList();
            foreach (Categories categorie in categories)
            {
                labelCategory.Text = $"Категория: {categorie.CategoryName}";
            }
            List<ProductSizes> productSizes = Program.context.ProductSizes.Where(p => p.ProductId == _product.IdProduct).ToList();
            int totalQuantity = 0;

            foreach (ProductSizes productSize in productSizes)
            {
                totalQuantity += productSize.StockCurrent;
            }

            labelQuantity.Text = "В наличии: " + totalQuantity.ToString();
            if (totalQuantity <= 3)
            {
                this.BackColor = Color.LightCoral;
            }
            else
            {
                this.BackColor = Color.FromArgb(210, 246, 231);
            }
            labelQuantity.Text = "В наличии: " + totalQuantity.ToString();
            labelComposition.Text = $"Состав: {_product.Compositon}";
            // Проверяем, были ли заказы на этот товар в апреле текущего года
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

            // Считаем цену с учетом скидки 25%
            int finalPrice = _product.Price;
            if (!hasAprilOrders)
            {
                finalPrice = (int)(_product.Price * 0.75);
                labelPrice.Text = $"Цена {finalPrice.ToString()} руб (скидка 25%).";
                labelPrice.ForeColor = Color.Green;
            }
            else
            {
                labelPrice.Text = $"Цена {finalPrice.ToString()} руб.";
            }

        }

        private void ProductControl_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm(_product, _user);
            DialogResult result = orderForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                MainForm mainForm = (MainForm)this.ParentForm;
                mainForm.RefreshProducts();
            }
        }
    }
}
