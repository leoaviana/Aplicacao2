namespace Aplicacao2
{
    partial class AddProductForm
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
            productPrice = new TextBox();
            label4 = new Label();
            productAmount = new TextBox();
            label3 = new Label();
            productName = new TextBox();
            label2 = new Label();
            criarProduto = new Button();
            cancelar = new Button();
            groupBox1 = new GroupBox();
            button4 = new Button();
            button3 = new Button();
            listBox1 = new ListBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // productPrice
            // 
            productPrice.Location = new Point(111, 111);
            productPrice.Name = "productPrice";
            productPrice.Size = new Size(148, 23);
            productPrice.TabIndex = 15;
            productPrice.KeyPress += productPrice_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 114);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 14;
            label4.Text = "Preço:";
            // 
            // productAmount
            // 
            productAmount.Location = new Point(111, 73);
            productAmount.Name = "productAmount";
            productAmount.Size = new Size(148, 23);
            productAmount.TabIndex = 13;
            productAmount.KeyPress += productAmount_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 76);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 12;
            label3.Text = "Quantidade:";
            // 
            // productName
            // 
            productName.Location = new Point(111, 35);
            productName.Name = "productName";
            productName.Size = new Size(148, 23);
            productName.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 38);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 10;
            label2.Text = "Nome:";
            // 
            // criarProduto
            // 
            criarProduto.Location = new Point(12, 386);
            criarProduto.Name = "criarProduto";
            criarProduto.Size = new Size(122, 23);
            criarProduto.TabIndex = 16;
            criarProduto.Text = "Adicionar";
            criarProduto.UseVisualStyleBackColor = true;
            criarProduto.Click += criarProduto_Click;
            // 
            // cancelar
            // 
            cancelar.Location = new Point(165, 386);
            cancelar.Name = "cancelar";
            cancelar.Size = new Size(122, 23);
            cancelar.TabIndex = 17;
            cancelar.Text = "Cancelar";
            cancelar.UseVisualStyleBackColor = true;
            cancelar.Click += cancelar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(listBox1);
            groupBox1.Enabled = false;
            groupBox1.Location = new Point(36, 156);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(223, 224);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingredientes";
            // 
            // button4
            // 
            button4.Enabled = false;
            button4.Location = new Point(125, 197);
            button4.Name = "button4";
            button4.Size = new Size(92, 23);
            button4.TabIndex = 18;
            button4.Text = "Remover";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Enabled = false;
            button3.Location = new Point(6, 197);
            button3.Name = "button3";
            button3.Size = new Size(92, 23);
            button3.TabIndex = 17;
            button3.Text = "Adicionar";
            button3.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.Enabled = false;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Items.AddRange(new object[] { "Leite: 1L" });
            listBox1.Location = new Point(6, 22);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(211, 169);
            listBox1.TabIndex = 0;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(299, 421);
            Controls.Add(groupBox1);
            Controls.Add(cancelar);
            Controls.Add(criarProduto);
            Controls.Add(productPrice);
            Controls.Add(label4);
            Controls.Add(productAmount);
            Controls.Add(label3);
            Controls.Add(productName);
            Controls.Add(label2);
            Name = "AddProductForm";
            Text = "Adicionar Produto";
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox productPrice;
        private Label label4;
        private TextBox productAmount;
        private Label label3;
        private TextBox productName;
        private Label label2;
        private Button criarProduto;
        private Button cancelar;
        private GroupBox groupBox1;
        private Button button4;
        private Button button3;
        private ListBox listBox1;
    }
}