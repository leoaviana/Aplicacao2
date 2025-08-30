using System;
using System.Collections.Generic;
using Aplicacao2;

namespace Aplicacao2
{
    public interface IDatabaseConnection
    {
        bool AdicionarProduto(Produto produto, int quantidade);
        bool RemoverProduto(int id);
        int ObterQuantidadeProduto(int idProduto);
        List<Produto> ListarProdutos();
    }
}