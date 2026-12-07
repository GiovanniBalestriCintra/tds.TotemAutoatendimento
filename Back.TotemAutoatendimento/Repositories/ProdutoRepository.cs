using Back.TotemAutoatendimento.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Back.TotemAutoatendimento.Data;

namespace Back.TotemAutoatendimento.Repositories
{
    public class ProdutoRepository
    {
       public List<Produto> Listar()
       {
           List<Produto> produtos = new();

           MySqlCommand cmd = new MySqlCommand();
           cmd.CommandText = "CALL sp_ListarProdutos();";

           using MySqlDataReader reader = Banco.ExecutarConsulta(cmd);

           while (reader.Read())
           {
               Produto produto = new Produto();

               produto.IdProduto = Convert.ToInt32(reader["Id"]);
               produto.Nome = reader["Nome"].ToString() ?? string.Empty;
               produto.Descricao = reader["Descricao"].ToString() ?? string.Empty;
               produto.Preco = Convert.ToDecimal(reader["Preco"]);
               produto.Imagem = reader["Imagem"].ToString() ?? string.Empty;

                produtos.Add(produto);
           }

           return produtos;
       }
        

    }
}
