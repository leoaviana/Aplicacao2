using Npgsql;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Aplicacao2
{
    internal class SqlConnection : IDatabaseConnection
    {
        private static readonly Lazy<SqlConnection> _instance =
            new Lazy<SqlConnection>(() => new SqlConnection());

        public static SqlConnection Instance => _instance.Value;

        private NpgsqlConnection _conn;
        private bool _connected = false;
         
        private SqlConnection() { }

        public bool Connect(string connString)
        {
            try
            {
                _conn = new NpgsqlConnection(connString);
                _conn.Open();
                _connected = true;
                return true;
            }
            catch (Exception ex)
            {
                _connected = false;
                MessageBox.Show($"Conexão com PostgreSQL falhou: {ex.Message}");
                return false;
            }
        }

        public bool AdicionarProduto(Produto produto, int quantidade)
        {
            if (!_connected) return false;

            using var transaction = _conn.BeginTransaction();
            try
            {
                string query = "INSERT INTO lizcontrol.Produtos (nome, preco) VALUES (@nome, @preco) RETURNING idProduto;";

                using (var cmd = new NpgsqlCommand(query, _conn, transaction))
                {
                    cmd.Parameters.AddWithValue("nome", produto.Nome);
                    cmd.Parameters.AddWithValue("preco", produto.Preco);

                    var result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    int idProduto = Convert.ToInt32(result);

                    if (quantidade > 0)
                    {
                        query = "INSERT INTO lizcontrol.EstoqueProdutos (idProduto, quantidade) VALUES (@produto, @quantidade);";
                        using var estoqueCmd = new NpgsqlCommand(query, _conn, transaction);
                        estoqueCmd.Parameters.AddWithValue("produto", idProduto);
                        estoqueCmd.Parameters.AddWithValue("quantidade", quantidade);
                        estoqueCmd.ExecuteNonQuery();
                    }

                    foreach (var ingrediente in produto.Ingredientes)
                    {
                        query = "INSERT INTO lizcontrol.Ingredientes (idProduto, idSuprimento, quantidade) VALUES (@produto, @suprimento, @quantidade);";
                        using var ingredienteCmd = new NpgsqlCommand(query, _conn, transaction);
                        ingredienteCmd.Parameters.AddWithValue("produto", idProduto);
                        ingredienteCmd.Parameters.AddWithValue("suprimento", ingrediente.IdSup);
                        ingredienteCmd.Parameters.AddWithValue("quantidade", ingrediente.Quantidade);
                        ingredienteCmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public bool RemoverProduto(int id)
        {
            if (!_connected) return false;

            string query = "DELETE FROM lizcontrol.Produtos WHERE idProduto = @produto;";
            using var cmd = new NpgsqlCommand(query, _conn);
            cmd.Parameters.AddWithValue("produto", id);
            cmd.ExecuteNonQuery();
            return true;
        }

        public int ObterQuantidadeProduto(int idProduto)
        {
            if (!_connected) return 0;

            string query = "SELECT quantidade FROM lizcontrol.EstoqueProdutos WHERE idProduto = @produto;";
            using var cmd = new NpgsqlCommand(query, _conn);
            cmd.Parameters.AddWithValue("produto", idProduto);
            var result = cmd.ExecuteScalar();
            return result == null ? 0 : (int)result;
        }

        public List<Produto> ListarProdutos()
        {
            var produtos = new List<Produto>();
            if (!_connected) return produtos;

            string query = "SELECT idProduto, nome, preco FROM lizcontrol.Produtos";
            using var cmd = new NpgsqlCommand(query, _conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                produtos.Add(new Produto
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Preco = reader.GetDouble(2)
                });
            }

            return produtos;
        }
    }
}
