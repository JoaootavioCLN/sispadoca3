
using SisPadoca.Controller;
using SisPadoca.Model;

namespace SisPadoca.View
{
    public partial class RltClientes : Form
    {
        private readonly ClienteController _controller =
            new ClienteController();

        public string CPFSelecionado { get; private set; }

        public RltClientes()
        {
            InitializeComponent();
        }

        private void RltClientes_Load(object sender, EventArgs e)
        {
            string erro;

            if (!new Conexao().Testar(out erro))
            {
                MessageBox.Show(
                    "Falha na conexão:\n" + erro,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            CarregarGrid();
        }

        private void CarregarGrid()
        {
            dgvClientes.DataSource = _controller.Listar();
        }

        private string ObterCPFSelecionado()
        {
            if (dgvClientes.CurrentRow == null ||
                dgvClientes.CurrentRow.IsNewRow)
                return null;

            return dgvClientes.CurrentRow.Cells["cpf"].Value?.ToString();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string nome = TxbBusca.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                CarregarGrid();
                return;
            }

            try
            {
                dgvClientes.DataSource = _controller.Buscar(nome);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao buscar clientes: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            string cpf = ObterCPFSelecionado();

            if (string.IsNullOrWhiteSpace(cpf))
            {
                MessageBox.Show("Selecione um cliente para editar.");
                return;
            }

            CPFSelecionado = cpf;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            string cpf = ObterCPFSelecionado();

            if (string.IsNullOrWhiteSpace(cpf))
            {
                MessageBox.Show("Selecione um cliente para excluir.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este cliente?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            string erro = _controller.Excluir(cpf);

            if (erro != null)
            {
                MessageBox.Show(
                    erro,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Cliente excluído com sucesso!",
                "Confirmação",
                MessageBoxButtons.OK);

            CarregarGrid();
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.E))
            {
                if (dgvClientes.ContainsFocus)
                    BtnEditar_Click(BtnEditar, EventArgs.Empty);

                return true;
            }

            if (keyData == Keys.Delete)
            {
                if (dgvClientes.ContainsFocus)
                    BtnExcluir_Click(BtnExcluir, EventArgs.Empty);

                return true;
            }

            if (keyData == (Keys.Control | Keys.F))
            {
                TxbBusca.Focus();
                TxbBusca.SelectAll();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
