using System;
using System.Drawing;
using System.Windows.Forms;
using CadastroClientes.Model;
using CadastroClientes.BLL;

namespace CadastroClientes.UI
{
    public partial class FormCadastroClientes : Form
    {
        private readonly ClienteBLL bll = new ClienteBLL();

        // Controles usados no formulário (marcados como anuláveis para evitar warnings)
        private Panel? panelTop;
        private TextBox? txtNome;
        private TextBox? txtEmail;
        private TextBox? txtTelefone;
        private TextBox? txtEndereco;
        private Button? btnSalvar;
        private Button? btnAtualizar;
        private Button? btnExcluir;
        private DataGridView? dgvClientes;

        public FormCadastroClientes()
        {
            InitializeComponent();
            CarregarClientes();
        }

        private void InitializeComponent()
        {
            // Configurações básicas do formulário
            this.Text = "Cadastro de Clientes";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                Padding = new Padding(8)
            };

            var lblNome = new Label { Text = "Nome", AutoSize = true, Location = new Point(8, 8) };
            txtNome = new TextBox { Name = "txtNome", Location = new Point(8, 28), Width = 240 };

            var lblEmail = new Label { Text = "Email", AutoSize = true, Location = new Point(260, 8) };
            txtEmail = new TextBox { Name = "txtEmail", Location = new Point(260, 28), Width = 240 };

            var lblTelefone = new Label { Text = "Telefone", AutoSize = true, Location = new Point(8, 60) };
            txtTelefone = new TextBox { Name = "txtTelefone", Location = new Point(8, 80), Width = 240 };

            var lblEndereco = new Label { Text = "Endereço", AutoSize = true, Location = new Point(260, 60) };
            txtEndereco = new TextBox { Name = "txtEndereco", Location = new Point(260, 80), Width = 240 };

            btnSalvar = new Button { Name = "btnSalvar", Text = "Salvar", Location = new Point(520, 28), Width = 100 };
            btnAtualizar = new Button { Name = "btnAtualizar", Text = "Atualizar", Location = new Point(520, 58), Width = 100 };
            btnExcluir = new Button { Name = "btnExcluir", Text = "Excluir", Location = new Point(520, 88), Width = 100 };

            // Atrela os eventos
            btnSalvar.Click += btnSalvar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;

            panelTop.Controls.AddRange(new Control[]
            {
                lblNome, txtNome!,
                lblEmail, txtEmail!,
                lblTelefone, txtTelefone!,
                lblEndereco, txtEndereco!,
                btnSalvar!, btnAtualizar!, btnExcluir!
            });

            dgvClientes = new DataGridView
            {
                Name = "dgvClientes",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = true
            };

            // Adiciona controles ao formulário
            this.Controls.Add(dgvClientes);
            this.Controls.Add(panelTop);
        }

        private void CarregarClientes()
        {
            if (dgvClientes != null)
                dgvClientes.DataSource = bll.Listar();
        }

        private void btnSalvar_Click(object? sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                Nome = txtNome?.Text ?? string.Empty,
                Email = txtEmail?.Text ?? string.Empty,
                Telefone = txtTelefone?.Text ?? string.Empty,
                Endereco = txtEndereco?.Text ?? string.Empty
            };
            bll.Salvar(cliente);
            CarregarClientes();
        }

        private void btnAtualizar_Click(object? sender, EventArgs e)
        {
            if (dgvClientes?.CurrentRow != null && dgvClientes.CurrentRow.Cells["Id"].Value is int id)
            {
                var cliente = new Cliente
                {
                    Id = id,
                    Nome = txtNome?.Text ?? string.Empty,
                    Email = txtEmail?.Text ?? string.Empty,
                    Telefone = txtTelefone?.Text ?? string.Empty,
                    Endereco = txtEndereco?.Text ?? string.Empty
                };
                bll.Atualizar(cliente);
                CarregarClientes();
            }
        }

        private void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (dgvClientes?.CurrentRow != null && dgvClientes.CurrentRow.Cells["Id"].Value is int id)
            {
                bll.Excluir(id);
                CarregarClientes();
            }
        }
    }
}