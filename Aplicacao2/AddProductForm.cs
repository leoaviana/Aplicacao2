using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Aplicacao2
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void cancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void criarProduto_Click(object sender, EventArgs e)
        {
            if (productName.Text.Length == 0)
            {
                MessageBox.Show("Digite um nome para o produto");
                return;
            }

            if (productPrice.Text.Length == 0)
            {
                MessageBox.Show("Digite o preço do produto");
                return;
            }

            var produto = new Produto();
            produto.Nome = productName.Text;

            double preco = 0;
            double.TryParse(productPrice.Text, out preco);

            produto.Preco = preco;
            int Quantidade = productAmount.Text.Length > 0 ? Convert.ToInt32(productAmount.Text) : 0;

            var ingrediente = new Ingrediente();
            ingrediente.IdSup = 1;
            ingrediente.Quantidade = 1;

            produto.Ingredientes.Add(ingrediente);

            bool result = DatabaseConfig.UseMongoDB ? MongoConnection.Instance.AdicionarProduto(produto, Quantidade) : SqlConnection.Instance.AdicionarProduto(produto, Quantidade);

            if (result)
            {
                MessageBox.Show("Produto adicionado.");

                DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void productPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) || (e.KeyChar == '.' && !productPrice.Text.Contains(".")))
            {
                return;
            }

            e.Handled = true;
        }

        private void productAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
