namespace MarvelBoots.MyUC
{
    partial class OrderControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBoxProductOrder = new System.Windows.Forms.PictureBox();
            this.labelNameProductOrder = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.labelSum = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelFIO = new System.Windows.Forms.Label();
            this.buttonCancelOrder = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxProductOrder
            // 
            this.pictureBoxProductOrder.Image = global::MarvelBoots.Properties.Resources.picture;
            this.pictureBoxProductOrder.Location = new System.Drawing.Point(597, 6);
            this.pictureBoxProductOrder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBoxProductOrder.Name = "pictureBoxProductOrder";
            this.pictureBoxProductOrder.Size = new System.Drawing.Size(150, 150);
            this.pictureBoxProductOrder.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxProductOrder.TabIndex = 7;
            this.pictureBoxProductOrder.TabStop = false;
            // 
            // labelNameProductOrder
            // 
            this.labelNameProductOrder.AutoSize = true;
            this.labelNameProductOrder.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNameProductOrder.Location = new System.Drawing.Point(9, 6);
            this.labelNameProductOrder.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNameProductOrder.Name = "labelNameProductOrder";
            this.labelNameProductOrder.Size = new System.Drawing.Size(50, 19);
            this.labelNameProductOrder.TabIndex = 8;
            this.labelNameProductOrder.Text = "label1";
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSize.Location = new System.Drawing.Point(9, 35);
            this.labelSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(50, 19);
            this.labelSize.TabIndex = 9;
            this.labelSize.Text = "label2";
            // 
            // labelQuantity
            // 
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelQuantity.Location = new System.Drawing.Point(9, 67);
            this.labelQuantity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(50, 19);
            this.labelQuantity.TabIndex = 10;
            this.labelQuantity.Text = "label3";
            // 
            // labelSum
            // 
            this.labelSum.AutoSize = true;
            this.labelSum.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSum.Location = new System.Drawing.Point(9, 98);
            this.labelSum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSum.Name = "labelSum";
            this.labelSum.Size = new System.Drawing.Size(50, 19);
            this.labelSum.TabIndex = 11;
            this.labelSum.Text = "label4";
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDate.Location = new System.Drawing.Point(9, 133);
            this.labelDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(50, 19);
            this.labelDate.TabIndex = 12;
            this.labelDate.Text = "label5";
            // 
            // labelFIO
            // 
            this.labelFIO.AutoSize = true;
            this.labelFIO.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFIO.Location = new System.Drawing.Point(9, 166);
            this.labelFIO.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelFIO.Name = "labelFIO";
            this.labelFIO.Size = new System.Drawing.Size(50, 19);
            this.labelFIO.TabIndex = 13;
            this.labelFIO.Text = "label6";
            // 
            // buttonCancelOrder
            // 
            this.buttonCancelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.buttonCancelOrder.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCancelOrder.Location = new System.Drawing.Point(597, 160);
            this.buttonCancelOrder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonCancelOrder.Name = "buttonCancelOrder";
            this.buttonCancelOrder.Size = new System.Drawing.Size(150, 30);
            this.buttonCancelOrder.TabIndex = 14;
            this.buttonCancelOrder.Text = "button1";
            this.buttonCancelOrder.UseVisualStyleBackColor = false;
            this.buttonCancelOrder.Click += new System.EventHandler(this.buttonCancelOrder_Click_1);
            // 
            // OrderControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.buttonCancelOrder);
            this.Controls.Add(this.labelFIO);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.labelSum);
            this.Controls.Add(this.labelQuantity);
            this.Controls.Add(this.labelSize);
            this.Controls.Add(this.labelNameProductOrder);
            this.Controls.Add(this.pictureBoxProductOrder);
            this.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.Name = "OrderControl";
            this.Size = new System.Drawing.Size(750, 193);
            this.Load += new System.EventHandler(this.OrderControl_Load_1);
            this.Click += new System.EventHandler(this.OrderControl_Click_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductOrder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxProductOrder;
        private System.Windows.Forms.Label labelNameProductOrder;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.Label labelSum;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelFIO;
        private System.Windows.Forms.Button buttonCancelOrder;
    }
}
