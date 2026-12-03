using Back.TotemAutoatendimento.Data;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.TotemAutoatendimento.Repositories
{
    public class PedidoRepository
    {

        public int CriarPedido(decimal valorTotal)
        {
            MySqlCommand cmd = new MySqlCommand();

            cmd.CommandText =
                "CALL sp_CriarPedido(@valorTotal);";

            cmd.Parameters.AddWithValue(
                "@valorTotal",
                valorTotal);

            return Banco.ExecutarComandoRetornandoId(cmd);
        }


        public bool InserirItemPedido(
            int pedidoId,
            int produtoId,
            int quantidade,
            decimal precoUnitario)
        {
            MySqlCommand cmd = new MySqlCommand();

            cmd.CommandText =
                "CALL sp_InserirItemPedido(@pedidoId,@produtoId,@quantidade,@preco);";

            cmd.Parameters.AddWithValue(
                "@pedidoId",
                pedidoId);

            cmd.Parameters.AddWithValue(
                "@produtoId",
                produtoId);

            cmd.Parameters.AddWithValue(
                "@quantidade",
                quantidade);

            cmd.Parameters.AddWithValue(
                "@preco",
                precoUnitario);

            return Banco.ExecutarComando(cmd) > 0;
        }

    }
}
