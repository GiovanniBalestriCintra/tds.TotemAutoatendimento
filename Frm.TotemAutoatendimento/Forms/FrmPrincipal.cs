using Back.TotemAutoatendimento.Data;
using Frm.TotemAutoatendimento.Parts;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void frmCategorias_Load(object sender, EventArgs e)
        {
            AdicionarCategorias();
        }



        private void AdicionarCategorias()
        {
            // Lanches
            ctrCategoria lanche = new ctrCategoria();
            lanche.IdCategoria = 1;
            lanche.NomeCategoria = "Lanches";
            lanche.ImagemCategoria = Properties.Resources.catBurguer;
            lanche.CategoriaSelecionada += CategoriaSelecionada;
            flpCategorias.Controls.Add(lanche);

            // Acompanhamentos
            ctrCategoria acompanhamento = new ctrCategoria();
            acompanhamento.IdCategoria = 2;
            acompanhamento.NomeCategoria = "Acompanhamentos";
            acompanhamento.ImagemCategoria = Properties.Resources.catBatata;
            acompanhamento.CategoriaSelecionada += CategoriaSelecionada;
            flpCategorias.Controls.Add(acompanhamento);

            // Bebidas
            ctrCategoria bebida = new ctrCategoria();
            bebida.IdCategoria = 3;
            bebida.NomeCategoria = "Bebidas";
            bebida.ImagemCategoria = Properties.Resources.catBebida;
            bebida.CategoriaSelecionada += CategoriaSelecionada;
            flpCategorias.Controls.Add(bebida);

            // Sobremesas
            ctrCategoria sobremesa = new ctrCategoria();
            sobremesa.IdCategoria = 4;
            sobremesa.NomeCategoria = "Sobremesas";
            sobremesa.ImagemCategoria = Properties.Resources.catSobremesa;
            sobremesa.CategoriaSelecionada += CategoriaSelecionada;
            flpCategorias.Controls.Add(sobremesa);
        }


        private void CategoriaSelecionada(object sender, EventArgs e)
        {
            ctrCategoria categoria = (ctrCategoria)sender;

            CarregarProdutos(categoria.IdCategoria);
        }

        private void CarregarProdutos(int idCategoria)
        {
            flpProdutos.Controls.Clear();

            MySqlCommand command = new MySqlCommand();

            command.CommandText = @"
        SELECT Nome,
               Descricao,
               Preco,
               Imagem
        FROM Produtos
        WHERE CategoriaId = @CategoriaId";

            command.Parameters.AddWithValue(
                "@CategoriaId",
                idCategoria);

            using (var reader = Banco.ExecutarConsulta(command))
            {
                while (reader.Read())
                {
                    ctrCardProduto card = new ctrCardProduto();

                    card.NomeProduto = reader["Nome"].ToString();
                    card.Descricao = reader["Descricao"].ToString();
                    card.Preco = Convert.ToDecimal(reader["Preco"]);

                    string caminhoImagem =
                    reader["Imagem"].ToString();

                    string caminhoCompleto =
                        Path.Combine(
                            Application.StartupPath,
                            caminhoImagem);

                    if (File.Exists(caminhoCompleto))
                    {
                        card.ImagemProduto =
                            Image.FromFile(caminhoCompleto);
                    }

                    flpProdutos.Controls.Add(card);

                }
            }
        }

    }
}
