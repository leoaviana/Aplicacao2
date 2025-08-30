using MongoDB.Bson;
using MongoDB.Driver;
using System.Net.NetworkInformation;
using System.Text.Json;

namespace Aplicacao2
{
    internal class MongoConnection : IDatabaseConnection
    {
        private static readonly Lazy<MongoConnection> _instance =
            new Lazy<MongoConnection>(() => new MongoConnection());

        public static MongoConnection Instance => _instance.Value;

        private IMongoCollection<BsonDocument> _produtos;
        private IMongoCollection<BsonDocument> _estoque;
        private IMongoCollection<BsonDocument> _ingredientes;

        private bool _connected = false; 
         
        private MongoConnection() { }

        public bool Connect(string connString, string dbName = "lizcontrol")
        {
            try
            {
                var client = new MongoClient(connString);
                var db = client.GetDatabase(dbName);

                var command = new BsonDocument("ping", 1);
                db.RunCommand<BsonDocument>(command);

                _produtos = db.GetCollection<BsonDocument>("Produtos");
                _estoque = db.GetCollection<BsonDocument>("EstoqueProdutos");
                _ingredientes = db.GetCollection<BsonDocument>("Ingredientes");

                _produtos.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
                    Builders<BsonDocument>.IndexKeys.Ascending("nome"),
                    new CreateIndexOptions { Unique = true }));

                _ingredientes.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
                    Builders<BsonDocument>.IndexKeys.Ascending("idProduto").Ascending("idSuprimento"),
                    new CreateIndexOptions { Unique = true }));

                _connected = true;
                return true;
            }
            catch (MongoException ex)
            {
                _connected = false;
                MessageBox.Show($"Conexão com o MongoDB falhou: {ex.Message}");
                return false;
            }
        }

        public bool AdicionarProduto(Produto produto, int quantidade)
        {
            if (!_connected) return false;


            if (produto.Quantidade < 0) return false;

            int idProduto;
            if (produto.Id > 0)
            {
                idProduto = produto.Id;
            }
            else
            {
                var counters = _produtos.Database.GetCollection<BsonDocument>("Counters");
                var filter = Builders<BsonDocument>.Filter.Eq("_id", "Produtos");
                var update = Builders<BsonDocument>.Update.Inc("seq", 1);
                var options = new FindOneAndUpdateOptions<BsonDocument>
                {
                    IsUpsert = true,
                    ReturnDocument = ReturnDocument.After
                };
                var result = counters.FindOneAndUpdate(filter, update, options);
                idProduto = result["seq"].AsInt32;
            }

            var produtoDoc = new BsonDocument
            {
                { "idProduto", idProduto },
                { "nome", produto.Nome },
                { "preco", produto.Preco }
            };
            _produtos.InsertOne(produtoDoc);

            if (quantidade > 0)
            {
                var estoqueDoc = new BsonDocument
                {
                    { "idProduto", idProduto },
                    { "quantidade", quantidade }
                };
                _estoque.InsertOne(estoqueDoc);
            }

            foreach (var ingrediente in produto.Ingredientes)
            {
                if (ingrediente.Quantidade <= 0) continue;

                var ingDoc = new BsonDocument
                {
                    { "idProduto", idProduto },
                    { "idSuprimento", ingrediente.IdSup },
                    { "quantidade", ingrediente.Quantidade }
                };
                _ingredientes.InsertOne(ingDoc);
            }

            return true;
        }

        public bool RemoverProduto(int id)
        {
            if (!_connected) return false;

            var filter = Builders<BsonDocument>.Filter.Eq("idProduto", id);
            var result = _produtos.DeleteOne(filter);

            _estoque.DeleteMany(filter);
            _ingredientes.DeleteMany(filter);

            return result.DeletedCount > 0;
        }

        public int ObterQuantidadeProduto(int idProduto)
        {
            if (!_connected) return 0;

            var filter = Builders<BsonDocument>.Filter.Eq("idProduto", idProduto);
            var estoque = _estoque.Find(filter).FirstOrDefault();

            return estoque == null ? 0 : estoque["quantidade"].AsInt32;
        }

        public List<Produto> ListarProdutos()
        {
            if (!_connected) return new List<Produto>();

            var docs = _produtos.Find(new BsonDocument()).ToList();
            return docs.Select(d => new Produto
            {
                Id = d["idProduto"].AsInt32,
                Nome = d["nome"].AsString,
                Preco = d["preco"].AsDouble
            }).ToList();
        } 
    }
}
