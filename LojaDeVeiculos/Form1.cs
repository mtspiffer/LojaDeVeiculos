using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Para trabalhar com arquivos
using System.Text.Json; // Para trabalhar com JSON (salvar/carregar dados)

namespace LojaDeVeiculos
{
    public partial class Form1 : Form
    {
        // Caminho do arquivo onde os dados serão salvo
        private const string CaminhoArquivo = "veiculos.json";

        // Lista que guarda os veículos cadastrados
        private List<Veiculo> listaDeVeiculos = new List<Veiculo>();

        // Construtor do formulário
        public Form1()
        {
            InitializeComponent(); // Inicializa todos os elementos visuais (botões, caixas de texto, etc.)
            CarregarVeiculos();    // Tenta carregar os veículos salvos em disco ao iniciar o programa
        }

        // Evento executado ao clicar no botão "Salvar"
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                // Cria um novo veículo com os dados preenchidos pelo usuário
                Veiculo novoVeiculo = new Veiculo
                {
                    Marca = txtMarca.Text,
                    Modelo = txtModelo.Text,
                    Ano = int.Parse(txtAno.Text),
                    Cor = txtCor.Text,
                    KM = int.Parse(txtKm.Text),
                    ValorCompra = decimal.Parse(txtValorCompra.Text),
                    ValorVenda = decimal.Parse(txtValorVenda.Text)
                };

                // Adiciona o novo veículo à lista
                listaDeVeiculos.Add(novoVeiculo);

                // Converte toda a lista em texto JSON (com indentação para ficar legível)
                string json = JsonSerializer.Serialize(listaDeVeiculos, new JsonSerializerOptions { WriteIndented = true });

                // Salva o texto JSON no arquivo
                File.WriteAllText(CaminhoArquivo, json);

                // Mostra mensagem de sucesso
                MessageBox.Show("Veículo salvo com sucesso!");

                // Limpa os campos para um novo cadastro
                LimparCampos();
            }
            catch (Exception ex)
            {
                // Se der erro (ex: conversão de número), exibe o erro na tela
                MessageBox.Show("Erro ao salvar veículo: " + ex.Message);
            }
        }

        // Função que limpa todos os campos do formulário
        private void LimparCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtAno.Clear();
            txtCor.Clear();
            txtKm.Clear();
            txtValorCompra.Clear();
            txtValorVenda.Clear();
        }

        // Função que carrega os veículos salvos no arquivo JSON
        private void CarregarVeiculos()
        {
            try
            {
                // Verifica se o arquivo existe
                if (File.Exists(CaminhoArquivo))
                {
                    // Lê o conteúdo do arquivo JSON
                    string json = File.ReadAllText(CaminhoArquivo);

                    // Tenta converter o JSON de volta para a lista de veículos
                    listaDeVeiculos = JsonSerializer.Deserialize<List<Veiculo>>(json) ?? new List<Veiculo>();
                }
            }
            catch (Exception ex)
            {
                // Se der erro ao carregar, exibe uma mensagem
                MessageBox.Show("Erro ao carregar veículos: " + ex.Message);
            }
        }

        // Evento executado ao clicar no botão "Listar Veículos"
        private void btnListar_Click(object sender, EventArgs e)
        {
            dataGridVeiculos.DataSource = null; // Limpa qualquer dado anterior
            dataGridVeiculos.DataSource = listaDeVeiculos; // Mostra todos os veículos na tabela
            dataGridVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Ajusta as colunas para ocupar o espaço
        }

        // Evento executado ao clicar no botão "Pesquisar"
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            // Pega o texto digitado no campo de pesquisa (e coloca em minúsculo)
            string termoPesquisa = txtPesquisar.Text.ToLower();

            // Filtra a lista: modelo ou ano deve conter o termo pesquisado
            var listaFiltrada = listaDeVeiculos.Where(v =>
                v.Modelo.ToLower().Contains(termoPesquisa) ||
                v.Ano.ToString().Contains(termoPesquisa)).ToList();

            // Atualiza a tabela com os resultados encontrados
            dataGridVeiculos.DataSource = null;
            dataGridVeiculos.DataSource = listaFiltrada;
            dataGridVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
