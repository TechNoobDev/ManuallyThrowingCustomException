namespace ProductList
{
    partial class frmAddProduct
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtSell = new Label();
            label6 = new Label();
            label7 = new Label();
            gridViewProductList = new DataGridView();
            cbCategory = new ComboBox();
            dtPickerMfgDate = new DateTimePicker();
            dtPickerExpDate = new DateTimePicker();
            txtProductName = new TextBox();
            txtQuantity = new TextBox();
            txtSellPrice = new TextBox();
            btnAddProduct = new Button();
            richTxtDescription = new RichTextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)gridViewProductList).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 27);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Add Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 76);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Product";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 138);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 189);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 3;
            label4.Text = "Mtg.Date";
            // 
            // txtSell
            // 
            txtSell.AutoSize = true;
            txtSell.Location = new Point(30, 361);
            txtSell.Name = "txtSell";
            txtSell.Size = new Size(69, 20);
            txtSell.TabIndex = 6;
            txtSell.Text = "Sell Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 310);
            label6.Name = "label6";
            label6.Size = new Size(32, 20);
            label6.TabIndex = 5;
            label6.Text = "Qty";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 248);
            label7.Name = "label7";
            label7.Size = new Size(68, 20);
            label7.TabIndex = 4;
            label7.Text = "Exp.Date";
            // 
            // gridViewProductList
            // 
            gridViewProductList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridViewProductList.Location = new Point(12, 403);
            gridViewProductList.Name = "gridViewProductList";
            gridViewProductList.RowHeadersWidth = 51;
            gridViewProductList.Size = new Size(837, 230);
            gridViewProductList.TabIndex = 7;
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(102, 130);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(297, 28);
            cbCategory.TabIndex = 8;
            // 
            // dtPickerMfgDate
            // 
            dtPickerMfgDate.Location = new Point(102, 182);
            dtPickerMfgDate.Name = "dtPickerMfgDate";
            dtPickerMfgDate.Size = new Size(297, 27);
            dtPickerMfgDate.TabIndex = 9;
            // 
            // dtPickerExpDate
            // 
            dtPickerExpDate.Location = new Point(102, 241);
            dtPickerExpDate.Name = "dtPickerExpDate";
            dtPickerExpDate.Size = new Size(297, 27);
            dtPickerExpDate.TabIndex = 10;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(102, 73);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(297, 27);
            txtProductName.TabIndex = 11;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(102, 303);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(297, 27);
            txtQuantity.TabIndex = 12;
            // 
            // txtSellPrice
            // 
            txtSellPrice.Location = new Point(102, 358);
            txtSellPrice.Name = "txtSellPrice";
            txtSellPrice.Size = new Size(297, 27);
            txtSellPrice.TabIndex = 13;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(692, 358);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(157, 29);
            btnAddProduct.TabIndex = 14;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // richTxtDescription
            // 
            richTxtDescription.Location = new Point(432, 110);
            richTxtDescription.Name = "richTxtDescription";
            richTxtDescription.Size = new Size(417, 235);
            richTxtDescription.TabIndex = 15;
            richTxtDescription.Text = "";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(432, 76);
            label8.Name = "label8";
            label8.Size = new Size(85, 20);
            label8.TabIndex = 16;
            label8.Text = "Description";
            // 
            // frmAddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(861, 645);
            Controls.Add(label8);
            Controls.Add(richTxtDescription);
            Controls.Add(btnAddProduct);
            Controls.Add(txtSellPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductName);
            Controls.Add(dtPickerExpDate);
            Controls.Add(dtPickerMfgDate);
            Controls.Add(cbCategory);
            Controls.Add(gridViewProductList);
            Controls.Add(txtSell);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmAddProduct";
            Text = "formAddProduct";
            Load += frmAddProduct_Load;
            ((System.ComponentModel.ISupportInitialize)gridViewProductList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label txtSell;
        private Label label6;
        private Label label7;
        private DataGridView gridViewProductList;
        private ComboBox cbCategory;
        private DateTimePicker dtPickerMfgDate;
        private DateTimePicker dtPickerExpDate;
        private TextBox txtProductName;
        private TextBox txtQuantity;
        private TextBox txtSellPrice;
        private Button btnAddProduct;
        private RichTextBox richTxtDescription;
        private Label label8;
    }
}
