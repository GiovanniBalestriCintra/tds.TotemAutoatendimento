using Back.TotemAutoatendimento.Data;
using Back.TotemAutoatendimento.Models;
using Frm.TotemAutoatendimento.Parts;
using MySqlConnector;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq; // vai ser usado na lógica do carrinho abaixo

namespace Frm.TotemAutoatendimento.Forms
{
    public partial class FrmPrincipal : Form
    {
        private List<ItemCarrinho> _carrinho = new List<ItemCarrinho>();


        public FrmPrincipal()
        {
            InitializeComponent();

        }

        private void frmCategorias_Load(object sender, EventArgs e)
        {
            // Carrega as categorias disponíveis
            AdicionarCategorias();

            // Aplica os cantos arredondados dos painéis principais
            ArredondarPanel(flpCategorias);
            ArredondarPanel(flpProdutos);
            ArredondarPanel(pnlPerfumariaCategoria);
            ArredondarPanel(flpCarrinho);

            AtualizarCarrinho();


        }

        private void AdicionarCategorias()
        {

            // Todos
            ctrCategoria todos = new ctrCategoria();
            todos.IdCategoria = 5;
            todos.NomeCategoria = "Todos";
            todos.ImagemCategoria = Properties.Resources.catTodos;
            todos.CategoriaSelecionada += CategoriaSelecionada;
            flpCategorias.Controls.Add(todos);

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
            // Recupera a categoria clicada
            ctrCategoria categoria = (ctrCategoria)sender;

            // Atualiza os produtos exibidos
            CarregarProdutos(categoria.IdCategoria);
        }

        private void CarregarProdutos(int idCategoria)
        {
            flpProdutos.Controls.Clear();

            MySqlCommand command = new MySqlCommand();

            if (idCategoria == 5)
            {
                // Categoria Todos
                command.CommandText = @"
            SELECT
                Id,
                Nome,
                Descricao,
                Preco,
                Imagem
            FROM Produtos";
            }
            else
            {
                command.CommandText = @"
            SELECT
                Id,
                Nome,
                Descricao,
                Preco,
                Imagem
            FROM Produtos
            WHERE CategoriaId = @CategoriaId";

                command.Parameters.AddWithValue(
                    "@CategoriaId",
                    idCategoria);
            }

            using (var reader = Banco.ExecutarConsulta(command))
            {
                while (reader.Read())
                {
                    ctrCardProduto card = new ctrCardProduto();

                    card.NomeProduto = reader["Nome"].ToString();
                    card.Descricao = reader["Descricao"].ToString();
                    card.Preco = Convert.ToDecimal(reader["Preco"]);

                    card.Produto = new Produto
                    {
                        IdProduto = Convert.ToInt32(reader["Id"]),
                        Nome = card.NomeProduto,
                        Preco = card.Preco,
                        Imagem = reader["Imagem"].ToString()
                    };

                    card.ProdutoAdicionado += Card_ProdutoAdicionado;

                    string caminhoImagem = reader["Imagem"].ToString();

                    string caminhoCompleto = Path.Combine(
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


        private void Card_ProdutoAdicionado(object sender, EventArgs e)
        {
            ctrCardProduto card = (ctrCardProduto)sender;

            // Procura se o produto já está no carrinho
            ItemCarrinho? item = _carrinho
                .FirstOrDefault(i => i.Produto.IdProduto == card.Produto.IdProduto);

            if (item == null)
            {
                // Produto novo: cria um item no carrinho
                _carrinho.Add(new ItemCarrinho
                {
                    Produto = card.Produto,
                    Quantidade = card.Quantidade
                });
            }
            else
            {
                // Produto repetido: soma a quantidade
                item.Quantidade += card.Quantidade;
            }

            AtualizarCarrinho();
        }

        private void AtualizarCarrinho()
        {
            flpCarrinho.Controls.Clear();

            decimal total = 0;

            foreach (ItemCarrinho item in _carrinho)
            {
                ctrItensCarrinho linha = new ctrItensCarrinho();
                linha.Preencher(item);

                linha.Aumentar += (s, e) =>
                {
                    item.Quantidade++;
                    AtualizarCarrinho();
                };

                linha.Diminuir += (s, e) =>
                {
                    if (item.Quantidade > 1)
                        item.Quantidade--;
                    AtualizarCarrinho();
                };

                linha.Remover += (s, e) =>
                {
                    _carrinho.Remove(item);
                    AtualizarCarrinho();
                };

                flpCarrinho.Controls.Add(linha);

                total += item.SubTotal;
            }

            lblTotal.Text = $"Total: R$ {total:N2}";

            btnFinalizar.Enabled = _carrinho.Count > 0;
        }

















        private void ArredondarPanel(Panel panel)
        {
            GraphicsPath path = new GraphicsPath();

            int raio = 20;

            path.AddArc(0, 0, raio, raio, 180, 90);
            path.AddArc(panel.Width - raio, 0, raio, raio, 270, 90);
            path.AddArc(panel.Width - raio, panel.Height - raio, raio, raio, 0, 90);
            path.AddArc(0, panel.Height - raio, raio, raio, 90, 90);

            path.CloseFigure();

            panel.Region = new Region(path);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Valida se existe item no carrinho
                if (_carrinho.Count == 0)
                {
                    MessageBox.Show(
                        "Adicione pelo menos um produto ao carrinho.",
                        "Carrinho vazio",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                decimal total = _carrinho.Sum(i => i.SubTotal);

                // Valida o valor total
                if (total <= 0)
                {
                    MessageBox.Show(
                        "O total do pedido é inválido.",
                        "Validação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                int idPedido = Banco.SalvarPedido(_carrinho, total);

                if (idPedido <= 0)
                {
                    MessageBox.Show(
                        "Erro ao salvar pedido.",
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                MessageBox.Show(
                    $"Pedido nº {idPedido} realizado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _carrinho.Clear();
                AtualizarCarrinho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    } // Classe
} //Namespace