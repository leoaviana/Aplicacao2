namespace Aplicacao2
{
    partial class Main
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
            listProducts = new ListBox();
            label1 = new Label();
            AddProduct = new Button();
            RemoveProduct = new Button();
            label2 = new Label();
            productName = new TextBox();
            productAmount = new TextBox();
            label3 = new Label();
            productPrice = new TextBox();
            label4 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            SuspendLayout();
            // 
            // listProducts
            // 
            listProducts.FormattingEnabled = true;
            listProducts.Location = new Point(14, 56);
            listProducts.Margin = new Padding(3, 4, 3, 4);
            listProducts.Name = "listProducts";
            listProducts.Size = new Size(350, 484);
            listProducts.TabIndex = 0;
            listProducts.SelectedIndexChanged += listProducts_DoubleClick;
            listProducts.DoubleClick += listProducts_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(153, 23);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 1;
            label1.Text = "Produtos";
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(14, 549);
            AddProduct.Margin = new Padding(3, 4, 3, 4);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(162, 31);
            AddProduct.TabIndex = 2;
            AddProduct.Text = "Adicionar";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // RemoveProduct
            // 
            RemoveProduct.Location = new Point(183, 549);
            RemoveProduct.Margin = new Padding(3, 4, 3, 4);
            RemoveProduct.Name = "RemoveProduct";
            RemoveProduct.Size = new Size(182, 31);
            RemoveProduct.TabIndex = 3;
            RemoveProduct.Text = "Remover";
            RemoveProduct.UseVisualStyleBackColor = true;
            RemoveProduct.Click += RemoveProduct_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(417, 203);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 4;
            label2.Text = "Nome:";
            // 
            // productName
            // 
            productName.BackColor = SystemColors.Window;
            productName.Location = new Point(503, 199);
            productName.Margin = new Padding(3, 4, 3, 4);
            productName.Name = "productName";
            productName.ReadOnly = true;
            productName.Size = new Size(169, 27);
            productName.TabIndex = 5;
            // 
            // productAmount
            // 
            productAmount.BackColor = SystemColors.Window;
            productAmount.Location = new Point(503, 249);
            productAmount.Margin = new Padding(3, 4, 3, 4);
            productAmount.Name = "productAmount";
            productAmount.ReadOnly = true;
            productAmount.Size = new Size(169, 27);
            productAmount.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(417, 253);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 6;
            label3.Text = "Quantidade:";
            // 
            // productPrice
            // 
            productPrice.BackColor = SystemColors.Window;
            productPrice.Location = new Point(503, 300);
            productPrice.Margin = new Padding(3, 4, 3, 4);
            productPrice.Name = "productPrice";
            productPrice.ReadOnly = true;
            productPrice.Size = new Size(169, 27);
            productPrice.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(417, 304);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 8;
            label4.Text = "Preço:";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(417, 56);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(233, 24);
            radioButton1.TabIndex = 10;
            radioButton1.TabStop = true;
            radioButton1.Text = "Banco Relacional (PostgreSQL)";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(417, 86);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(203, 24);
            radioButton2.TabIndex = 11;
            radioButton2.Text = "Banco NoSQL (MongoDB)";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 596);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(productPrice);
            Controls.Add(label4);
            Controls.Add(productAmount);
            Controls.Add(label3);
            Controls.Add(productName);
            Controls.Add(label2);
            Controls.Add(RemoveProduct);
            Controls.Add(AddProduct);
            Controls.Add(label1);
            Controls.Add(listProducts);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Main";
            Text = "Ver Produtos : Banco de Dados, Aplicação 2";
            Load += Main_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listProducts;
        private Label label1;
        private Button AddProduct;
        private Button RemoveProduct;
        private Label label2;
        private TextBox productName;
        private TextBox productAmount;
        private Label label3;
        private TextBox productPrice;
        private Label label4;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
    }
}
