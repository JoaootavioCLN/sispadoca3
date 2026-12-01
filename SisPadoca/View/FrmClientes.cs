
using SisPadoca.Controller;
using SisPadoca.Model;
using System.Text.Json;

namespace SisPadoca.View
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteController _controller = new ClienteController();

        private static readonly HttpClient _http = new HttpClient();

        private static readonly JsonSerializerOptions _json =
            new() { PropertyNameCaseInsensitive = true };

        private bool _modoEdicao = false;
        private bool _suspendendoEventoEstado = false;

        public FrmClientes()
        {
            InitializeComponent();

            CmbEstado.SelectedIndexChanged += CmbEstado_SelectedIndexChanged;
            CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbCidades.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void FrmClientes_LoadAsync(object sender, EventArgs e)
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

            await CarregarEstadosAsync();
        }

        private async Task CarregarEstadosAsync()
        {
            try
            {
                _suspendendoEventoEstado = true;

                string url = "https://servicodados.ibge.gov.br/api/v1/localidades/estados?orderBy=nome";

                string resposta = await _http.GetStringAsync(url);

                var estados = JsonSerializer.Deserialize<List<Estado>>(
                    resposta, _json) ?? new List<Estado>();

                CmbEstado.DisplayMember = "Nome";
                CmbEstado.ValueMember = "Sigla";
                CmbEstado.DataSource = estados;
                CmbEstado.SelectedIndex = -1;

                CmbCidades.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar estados:\n" + ex.Message);
            }
            finally
            {
                _suspendendoEventoEstado = false;
            }
        }

        private async void CmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suspendendoEventoEstado)
                return;

            if (CmbEstado.SelectedIndex < 0)
            {
                CmbCidades.DataSource = null;
                return;
            }

            if (CmbEstado.SelectedValue is not string uf)
                return;

            await CarregarCidadesAsync(uf);
        }

        private async Task CarregarCidadesAsync(
            string uf, string cidadeSelecionada = null)
        {
            try
            {
                CmbCidades.DataSource = null;

                string url =
                    $"https://servicodados.ibge.gov.br/api/v1/localidades/estados/{uf}/municipios?orderBy=nome";

                string resposta = await _http.GetStringAsync(url);

                var cidades = JsonSerializer.Deserialize<List<Municipio>>(
                    resposta, _json) ?? new List<Municipio>();

                CmbCidades.DisplayMember = "Nome";
                CmbCidades.ValueMember = "Id";
                CmbCidades.DataSource = cidades;
                CmbCidades.SelectedIndex = -1;

                if (!string.IsNullOrWhiteSpace(cidadeSelecionada))
                {
                    int indice = cidades.FindIndex(c =>
                        string.Equals(
                            c.Nome,
                            cidadeSelecionada,
                            StringComparison.OrdinalIgnoreCase));

                    CmbCidades.SelectedIndex = indice;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar cidades:\n" + ex.Message);
            }
        }

        private async Task CarregarClienteParaEdicao(string cpf)
        {
            try
            {
                Cliente cliente = _controller.BuscarPorCPF(cpf);

                if (cliente == null)
                {
                    MessageBox.Show("Cliente não encontrado.");
                    return;
                }

                _modoEdicao = true;

                MtbCPF.Text = cliente.CPF;
                MtbCPF.Enabled = false;

                TxbNome.Text = cliente.Nome;
                CmbSexo.Text = cliente.Sexo;
                DtpDataNasc.Value = cliente.Data_Nasc;
                MtbCelular.Text = cliente.Celular;
                TxbEmail.Text = cliente.Email;
                MtbCEP.Text = cliente.Cep;

                _suspendendoEventoEstado = true;

                int indiceEstado = -1;

                for (int i = 0; i < CmbEstado.Items.Count; i++)
                {
                    Estado estado = CmbEstado.Items[i] as Estado;

                    if (estado != null &&
                        (string.Equals(
                            estado.Nome,
                            cliente.Estado,
                            StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(
                            estado.Sigla,
                            cliente.Estado,
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        indiceEstado = i;
                        break;
                    }
                }

                CmbEstado.SelectedIndex = indiceEstado;

                _suspendendoEventoEstado = false;

                if (indiceEstado >= 0)
                {
                    Estado estadoSelecionado =
                        CmbEstado.SelectedItem as Estado;

                    if (estadoSelecionado != null)
                    {
                        await CarregarCidadesAsync(
                            estadoSelecionado.Sigla,
                            cliente.Cidade);
                    }
                }
                else
                {
                    CmbCidades.DataSource = null;
                }

                BtnSalvar.Enabled = true;
                BtnListar.Enabled = false;

                MessageBox.Show(
                    "Cadastro carregado para edição.",
                    "Editar cliente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _suspendendoEventoEstado = false;
                _modoEdicao = false;
                MtbCPF.Enabled = true;
                BtnListar.Enabled = true;

                MessageBox.Show(
                    "Erro ao carregar cliente: " + ex.Message);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente()
            {
                CPF = MtbCPF.Text.Trim(),
                Nome = TxbNome.Text.Trim(),
                Sexo = CmbSexo.Text.Trim(),
                Data_Nasc = DtpDataNasc.Value,
                Celular = MtbCelular.Text.Trim(),
                Email = TxbEmail.Text.Trim(),
                Cep = MtbCEP.Text.Trim(),
                Cidade = CmbCidades.Text.Trim(),
                Estado = CmbEstado.Text.Trim()
            };

            string erro;

            if (_modoEdicao)
                erro = _controller.Atualizar(cliente);
            else
                erro = _controller.Salvar(cliente);

            if (erro != null)
            {
                MessageBox.Show(
                    erro,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                _modoEdicao
                    ? "Cliente atualizado com sucesso!"
                    : "Cliente cadastrado com sucesso!",
                "Confirmação",
                MessageBoxButtons.OK);

            _modoEdicao = false;
            MtbCPF.Enabled = true;
            BtnListar.Enabled = true;

            LimparCampos(this);
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _modoEdicao = false;

            MtbCPF.Enabled = true;
            BtnListar.Enabled = true;
            BtnSalvar.Enabled = true;

            HabilitarCampos(this);
            LimparCampos(this);

            MtbCPF.Focus();
        }

        private void HabilitarCampos(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is TextBox or ComboBox
                    or DateTimePicker or MaskedTextBox)
                {
                    ctrl.Enabled = true;
                }

                if (ctrl.HasChildren)
                    HabilitarCampos(ctrl);
            }
        }

        private async void BtnListar_Click(object sender, EventArgs e)
        {
            if (!BtnListar.Enabled)
                return;

            BtnListar.Enabled = false;

            try
            {
                using (RltClientes relatorio = new RltClientes())
                {
                    if (relatorio.ShowDialog(this) == DialogResult.OK)
                    {
                        string cpf = relatorio.CPFSelecionado;

                        if (!string.IsNullOrWhiteSpace(cpf))
                        {
                            await CarregarClienteParaEdicao(cpf);
                        }
                    }
                }
            }
            finally
            {
                if (!_modoEdicao)
                    BtnListar.Enabled = true;
            }
        }

        private void LimparCampos(Control container)
        {
            foreach (Control c in container.Controls)
            {
                switch (c)
                {
                    case TextBox txt:
                        txt.Clear();
                        break;

                    case MaskedTextBox msk:
                        msk.Clear();
                        break;

                    case ComboBox cmb:
                        cmb.SelectedIndex = -1;
                        break;

                    case CheckBox chk:
                        chk.Checked = false;
                        break;

                    case DateTimePicker dtp:
                        dtp.Value = DateTime.Today;
                        break;
                }

                if (c.HasChildren)
                    LimparCampos(c);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                if (BtnSalvar.Enabled)
                    btnSalvar_Click(BtnSalvar, EventArgs.Empty);

                return true;
            }

            if (keyData == (Keys.Control | Keys.L))
            {
                if (BtnListar.Enabled)
                    BtnListar_Click(BtnListar, EventArgs.Empty);

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
