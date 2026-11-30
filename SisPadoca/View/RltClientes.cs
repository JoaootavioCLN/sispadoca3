using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SisPadoca.Controller;
using SisPadoca.Model;

namespace SisPadoca.View
{
    public partial class RltClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();
        public RltClientes()
        {
            InitializeComponent();
        }

        private void RltClientes_Load(object sender, EventArgs e)
        {
            string erro;
            if (!new Conexao().Testar(out erro))
            {
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            CarregarGrid();
        }
        private void CarregarGrid()
        {
            dgvClientes.DataSource = _controller.Listar();
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /*private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var cliente = new Cliente();

            if (e.RowIndex < 0) return;
            var linha = dgvClientes.Rows[e.RowIndex];

            if (linha != null)
            {
                MtbCPF.Text = linha.Cells["cpf"].Value?.ToString() ?? "";
                TxbNome.Text = linha.Cells["nome"].Value?.ToString() ?? "";
                CmbSexo.SelectedItem = linha.Cells["sexo"].Value?.ToString();

                if (linha.Cells["data_nasc"].Value != null && linha.Cells["data_nasc"].Value != DBNull.Value)
                    DtpDataNasc.Value = Convert.ToDateTime(linha.Cells["data_nasc"].Value);

                MtbCelular.Text = linha.Cells["celular"].Value?.ToString() ?? "";
                TxbEmail.Text = linha.Cells["email"].Value?.ToString() ?? "";
                MtbCEP.Text = linha.Cells["cep"].Value?.ToString() ?? "";
                CmbCidades.Text = linha.Cells["cidade"].Value?.ToString() ?? "";
                CmbEstado.Text = linha.Cells["estado"].Value?.ToString() ?? "";
            }
        } */
    }
}
