namespace MarvelBoots.AppForms
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label productSizeLabel;
            System.Windows.Forms.Label stockCurrentLabel;
            System.Windows.Forms.Label labelQuantity;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.labelOrder = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.numericUpDownQuantity = new System.Windows.Forms.NumericUpDown();
            this.pictureBoxCancel = new System.Windows.Forms.PictureBox();
            this.pictureBoxConfirm = new System.Windows.Forms.PictureBox();
            this.productSizeComboBox = new System.Windows.Forms.ComboBox();
            this.productSizesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pogorelov_marvelbootsDataSet = new MarvelBoots.pogorelov_marvelbootsDataSet();
            this.stockCurrentComboBox = new System.Windows.Forms.ComboBox();
            this.pictureBoxProduct = new System.Windows.Forms.PictureBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelComposition = new System.Windows.Forms.Label();
            this.labelCategory = new System.Windows.Forms.Label();
            this.labelProduction = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.productSizesTableAdapter = new MarvelBoots.pogorelov_marvelbootsDataSetTableAdapters.ProductSizesTableAdapter();
            this.tableAdapterManager = new MarvelBoots.pogorelov_marvelbootsDataSetTableAdapters.TableAdapterManager();
            productSizeLabel = new System.Windows.Forms.Label();
            stockCurrentLabel = new System.Windows.Forms.Label();
            labelQuantity = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxConfirm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productSizesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pogorelov_marvelbootsDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // productSizeLabel
            // 
            productSizeLabel.AutoSize = true;
            productSizeLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            productSizeLabel.Location = new System.Drawing.Point(403, 70);
            productSizeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            productSizeLabel.Name = "productSizeLabel";
            productSizeLabel.Size = new System.Drawing.Size(158, 19);
            productSizeLabel.TabIndex = 13;
            productSizeLabel.Text = "Доступные размеры:";
            // 
            // stockCurrentLabel
            // 
            stockCurrentLabel.AutoSize = true;
            stockCurrentLabel.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            stockCurrentLabel.Location = new System.Drawing.Point(403, 39);
            stockCurrentLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            stockCurrentLabel.Name = "stockCurrentLabel";
            stockCurrentLabel.Size = new System.Drawing.Size(150, 19);
            stockCurrentLabel.TabIndex = 15;
            stockCurrentLabel.Text = "Осталось на складе:";
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.splitContainer.Panel1.Controls.Add(this.labelOrder);
            this.splitContainer.Panel1.Controls.Add(this.pictureBoxLogo);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel2.Controls.Add(labelQuantity);
            this.splitContainer.Panel2.Controls.Add(this.numericUpDownQuantity);
            this.splitContainer.Panel2.Controls.Add(this.pictureBoxCancel);
            this.splitContainer.Panel2.Controls.Add(this.pictureBoxConfirm);
            this.splitContainer.Panel2.Controls.Add(productSizeLabel);
            this.splitContainer.Panel2.Controls.Add(this.productSizeComboBox);
            this.splitContainer.Panel2.Controls.Add(stockCurrentLabel);
            this.splitContainer.Panel2.Controls.Add(this.stockCurrentComboBox);
            this.splitContainer.Panel2.Controls.Add(this.pictureBoxProduct);
            this.splitContainer.Panel2.Controls.Add(this.labelDescription);
            this.splitContainer.Panel2.Controls.Add(this.labelPrice);
            this.splitContainer.Panel2.Controls.Add(this.labelComposition);
            this.splitContainer.Panel2.Controls.Add(this.labelCategory);
            this.splitContainer.Panel2.Controls.Add(this.labelProduction);
            this.splitContainer.Panel2.Controls.Add(this.labelName);
            this.splitContainer.Size = new System.Drawing.Size(895, 369);
            this.splitContainer.SplitterDistance = 116;
            this.splitContainer.SplitterWidth = 3;
            this.splitContainer.TabIndex = 1;
            // 
            // labelOrder
            // 
            this.labelOrder.AutoSize = true;
            this.labelOrder.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOrder.Location = new System.Drawing.Point(400, 50);
            this.labelOrder.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelOrder.Name = "labelOrder";
            this.labelOrder.Size = new System.Drawing.Size(153, 19);
            this.labelOrder.TabIndex = 1;
            this.labelOrder.Text = "Оформление Заказа";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::MarvelBoots.Properties.Resources.Чудо_Обувь1;
            this.pictureBoxLogo.Location = new System.Drawing.Point(8, 8);
            this.pictureBoxLogo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(100, 100);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            // 
            // numericUpDownQuantity
            // 
            this.numericUpDownQuantity.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDownQuantity.Location = new System.Drawing.Point(565, 212);
            this.numericUpDownQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numericUpDownQuantity.Name = "numericUpDownQuantity";
            this.numericUpDownQuantity.Size = new System.Drawing.Size(155, 27);
            this.numericUpDownQuantity.TabIndex = 19;
            this.numericUpDownQuantity.ValueChanged += new System.EventHandler(this.numericUpDownQuantity_ValueChanged_1);
            // 
            // pictureBoxCancel
            // 
            this.pictureBoxCancel.Image = global::MarvelBoots.Properties.Resources.cancel;
            this.pictureBoxCancel.Location = new System.Drawing.Point(819, 174);
            this.pictureBoxCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBoxCancel.Name = "pictureBoxCancel";
            this.pictureBoxCancel.Size = new System.Drawing.Size(65, 65);
            this.pictureBoxCancel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxCancel.TabIndex = 18;
            this.pictureBoxCancel.TabStop = false;
            this.pictureBoxCancel.Click += new System.EventHandler(this.pictureBoxCancel_Click_1);
            // 
            // pictureBoxConfirm
            // 
            this.pictureBoxConfirm.Image = global::MarvelBoots.Properties.Resources.confirm;
            this.pictureBoxConfirm.Location = new System.Drawing.Point(734, 174);
            this.pictureBoxConfirm.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBoxConfirm.Name = "pictureBoxConfirm";
            this.pictureBoxConfirm.Size = new System.Drawing.Size(65, 65);
            this.pictureBoxConfirm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxConfirm.TabIndex = 17;
            this.pictureBoxConfirm.TabStop = false;
            this.pictureBoxConfirm.Click += new System.EventHandler(this.pictureBoxConfirm_Click_1);
            // 
            // productSizeComboBox
            // 
            this.productSizeComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productSizesBindingSource, "IdProductSize", true));
            this.productSizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.productSizeComboBox.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.productSizeComboBox.FormattingEnabled = true;
            this.productSizeComboBox.Location = new System.Drawing.Point(565, 67);
            this.productSizeComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.productSizeComboBox.Name = "productSizeComboBox";
            this.productSizeComboBox.Size = new System.Drawing.Size(155, 27);
            this.productSizeComboBox.TabIndex = 14;
            this.productSizeComboBox.SelectedIndexChanged += new System.EventHandler(this.productSizeComboBox_SelectedIndexChanged);
            // 
            // productSizesBindingSource
            // 
            this.productSizesBindingSource.DataMember = "ProductSizes";
            this.productSizesBindingSource.DataSource = this.pogorelov_marvelbootsDataSet;
            // 
            // pogorelov_marvelbootsDataSet
            // 
            this.pogorelov_marvelbootsDataSet.DataSetName = "pogorelov_marvelbootsDataSet";
            this.pogorelov_marvelbootsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // stockCurrentComboBox
            // 
            this.stockCurrentComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productSizesBindingSource, "IdProductSize", true));
            this.stockCurrentComboBox.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.stockCurrentComboBox.FormattingEnabled = true;
            this.stockCurrentComboBox.Location = new System.Drawing.Point(565, 36);
            this.stockCurrentComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.stockCurrentComboBox.Name = "stockCurrentComboBox";
            this.stockCurrentComboBox.Size = new System.Drawing.Size(155, 27);
            this.stockCurrentComboBox.TabIndex = 16;
            // 
            // pictureBoxProduct
            // 
            this.pictureBoxProduct.Image = global::MarvelBoots.Properties.Resources.picture;
            this.pictureBoxProduct.Location = new System.Drawing.Point(734, 10);
            this.pictureBoxProduct.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBoxProduct.Name = "pictureBoxProduct";
            this.pictureBoxProduct.Size = new System.Drawing.Size(150, 150);
            this.pictureBoxProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxProduct.TabIndex = 13;
            this.pictureBoxProduct.TabStop = false;
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDescription.Location = new System.Drawing.Point(10, 100);
            this.labelDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDescription.MaximumSize = new System.Drawing.Size(650, 0);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(50, 19);
            this.labelDescription.TabIndex = 12;
            this.labelDescription.Text = "label1";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPrice.Location = new System.Drawing.Point(11, 220);
            this.labelPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrice.MaximumSize = new System.Drawing.Size(900, 0);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(50, 19);
            this.labelPrice.TabIndex = 11;
            this.labelPrice.Text = "label6";
            // 
            // labelComposition
            // 
            this.labelComposition.AutoSize = true;
            this.labelComposition.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelComposition.Location = new System.Drawing.Point(10, 153);
            this.labelComposition.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelComposition.MaximumSize = new System.Drawing.Size(650, 0);
            this.labelComposition.Name = "labelComposition";
            this.labelComposition.Size = new System.Drawing.Size(50, 19);
            this.labelComposition.TabIndex = 10;
            this.labelComposition.Text = "label5";
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCategory.Location = new System.Drawing.Point(10, 67);
            this.labelCategory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(50, 19);
            this.labelCategory.TabIndex = 8;
            this.labelCategory.Text = "label3";
            // 
            // labelProduction
            // 
            this.labelProduction.AutoSize = true;
            this.labelProduction.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelProduction.Location = new System.Drawing.Point(10, 38);
            this.labelProduction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelProduction.Name = "labelProduction";
            this.labelProduction.Size = new System.Drawing.Size(50, 19);
            this.labelProduction.TabIndex = 7;
            this.labelProduction.Text = "label2";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelName.Location = new System.Drawing.Point(10, 10);
            this.labelName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(50, 19);
            this.labelName.TabIndex = 6;
            this.labelName.Text = "label1";
            // 
            // productSizesTableAdapter
            // 
            this.productSizesTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.ProductionsTableAdapter = null;
            this.tableAdapterManager.ProductNamesTableAdapter = null;
            this.tableAdapterManager.ProductSizesTableAdapter = this.productSizesTableAdapter;
            this.tableAdapterManager.ProductsTableAdapter = null;
            this.tableAdapterManager.RolesTableAdapter = null;
            this.tableAdapterManager.SubcategoriesTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = MarvelBoots.pogorelov_marvelbootsDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsersTableAdapter = null;
            // 
            // labelQuantity
            // 
            labelQuantity.AutoSize = true;
            labelQuantity.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            labelQuantity.Location = new System.Drawing.Point(451, 214);
            labelQuantity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            labelQuantity.Name = "labelQuantity";
            labelQuantity.Size = new System.Drawing.Size(102, 19);
            labelQuantity.TabIndex = 20;
            labelQuantity.Text = "Колличество:";
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 369);
            this.Controls.Add(this.splitContainer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximumSize = new System.Drawing.Size(911, 408);
            this.MinimumSize = new System.Drawing.Size(911, 408);
            this.Name = "OrderForm";
            this.Text = "Обработка заказа";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxConfirm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productSizesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pogorelov_marvelbootsDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Label labelOrder;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelComposition;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Label labelProduction;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.PictureBox pictureBoxProduct;
        private pogorelov_marvelbootsDataSet pogorelov_marvelbootsDataSet;
        private System.Windows.Forms.BindingSource productSizesBindingSource;
        private pogorelov_marvelbootsDataSetTableAdapters.ProductSizesTableAdapter productSizesTableAdapter;
        private pogorelov_marvelbootsDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.ComboBox productSizeComboBox;
        private System.Windows.Forms.ComboBox stockCurrentComboBox;
        private System.Windows.Forms.PictureBox pictureBoxCancel;
        private System.Windows.Forms.PictureBox pictureBoxConfirm;
        private System.Windows.Forms.NumericUpDown numericUpDownQuantity;
    }
}