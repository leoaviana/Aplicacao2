using System.Globalization; 

namespace Aplicacao2
{
    public partial class Main : Form
    {
        List<Produto> _produtos = new List<Produto>();
        CultureInfo culture = new CultureInfo("pt-BR");
        System.Windows.Forms.Timer timer;

        public Main()
        {
            InitializeComponent();
            SqlConnection.Instance.Connect(DatabaseConfig.PostgresConnectionString);
            MongoConnection.Instance.Connect(DatabaseConfig.MongoConnectionString);

            listProducts.DataSource = _produtos;

            UpdateProducts(DatabaseConfig.UseMongoDB);

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 5000;
            timer.Tick += Timer_Tick;
            timer.Start();

        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateProducts(DatabaseConfig.UseMongoDB);
        }

        private void UpdateProducts(bool UseMongo)
        {
            var prods = UseMongo ? MongoConnection.Instance.ListarProdutos() : SqlConnection.Instance.ListarProdutos();

            bool comp = true;

            var listcomp = ((List<Produto>)listProducts.DataSource);
            if (listcomp.Count != prods.Count)
                comp = false;

            if (comp)
            {
                for (int i = 0; i < prods.Count; i++)
                {
                    if (!listcomp[i].Equals(prods[i]))
                    {
                        comp = false;
                        break;
                    }
                }
            }

            if (!comp)
            {
                listProducts.DataSource = null;
                listProducts.DataSource = prods;
                listProducts.DisplayMember = "Nome";
            }
        }

        private void RemoverProduto(Produto prod)
        {
            if (prod == null)
                return;
            if (prod.Id == 0)
                return;

            bool result = DatabaseConfig.UseMongoDB ? MongoConnection.Instance.RemoverProduto(prod.Id) : SqlConnection.Instance.RemoverProduto(prod.Id);

            if (result)
            {
                UpdateProducts(DatabaseConfig.UseMongoDB);
            }
            else
            {
                MessageBox.Show("Erro ao remover produto.");
            }
        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            var l = new AddProductForm();

            if (l.ShowDialog() == DialogResult.OK)
            {
                UpdateProducts(DatabaseConfig.UseMongoDB);
            }

        }

        private void RemoveProduct_Click(object sender, EventArgs e)
        {
            timer.Stop();

            if (listProducts.SelectedIndex != -1)
            {
                if (MessageBox.Show("Tem certeza?", "Aviso", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
                    RemoverProduto((Produto)listProducts.SelectedItem);
            }
            else
            {
                MessageBox.Show("Nenhum produto selecionado.");
            }

            timer.Start();
        }

        private void Main_Load(object sender, EventArgs e)
        {
        }

        private void listProducts_DoubleClick(object sender, EventArgs e)
        {
            if (listProducts.SelectedIndex != -1)
            {
                productName.Text = ((Produto)listProducts.SelectedItem).Nome;
                productAmount.Text = ((Produto)listProducts.SelectedItem).Quantidade.ToString();
                productPrice.Text = ((Produto)listProducts.SelectedItem).Preco.ToString("C", culture);
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                DatabaseConfig.UseMongoDB = false;
                UpdateProducts(DatabaseConfig.UseMongoDB);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton2.Checked)
            { 
                DatabaseConfig.UseMongoDB = true;
                UpdateProducts(DatabaseConfig.UseMongoDB);
            }
        }
    }
}
