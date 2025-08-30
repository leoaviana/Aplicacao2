using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplicacao2
{
    public class Produto
    {
        private int _quantidade = 0;

        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }

        public int Quantidade {
            get {
                if (DatabaseConfig.UseMongoDB)
                {
                    _quantidade = MongoConnection.Instance.ObterQuantidadeProduto(Id);
                }
                else
                {
                    _quantidade = SqlConnection.Instance.ObterQuantidadeProduto(Id);
                }

                return _quantidade;
            }
            set { _quantidade = value; }

        }

        public List<Ingrediente> Ingredientes { get; set; }


        public Produto()
        {
            Ingredientes = new List<Ingrediente>();
        }

        public override bool Equals(object obj)
        {
            if (obj is Produto other)
            {
                return Id == other.Id && Nome == other.Nome;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{Nome}"; 
        }
    }

    public class Ingrediente
    {
        public int IdProd { get; set; }
        public int IdSup { get; set; }
        public int Quantidade { get; set; }

    }
}
