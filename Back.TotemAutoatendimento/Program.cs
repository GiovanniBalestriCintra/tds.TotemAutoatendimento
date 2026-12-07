using Back.TotemAutoatendimento.Data;
using Back.TotemAutoatendimento.Repositories;

namespace Back.TotemAutoatendimento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TESTE DE CONEXÃO ===");

            Banco.TestarConexao();

            Console.WriteLine();
            Console.WriteLine("=== LISTANDO PRODUTOS ===");

            ProdutoRepository repository =
                new ProdutoRepository();

            var produtos = repository.Listar();

            foreach (var produto in produtos)
            {
                Console.WriteLine(
                    $"ID: {produto.IdProduto} | " +
                    $"Nome: {produto.Nome} | " +
                    $"Preço: R$ {produto.Preco:N2}");
            }

            Console.WriteLine();
            Console.WriteLine("Fim do teste.");

            Console.ReadKey();
        }
    }
}