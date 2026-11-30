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

        public FrmClientes()
        {
            InitializeComponent();
            CmbEstado.SelectedIndexChanged += CmbEstado_SelectedIndexChanged;
            CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;            
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void FrmClientes_LoadAsync(object sender, EventArgs e)
        {
            string erro;
            if (!new Conexao().Testar(out erro))
            {
                MessageBox.Show("Falha na conexão:\n" + erro, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            await CarregarEstadosAsync();
        }

        private async Task CarregarEstadosAsync()
        {
            try
            {
                var url = "https://servicodados.ibge.gov.br/api/v1/localidades/estados?orderBy=nome";
                var json = await _http.GetStringAsync(url);
                var estados = JsonSerializer.Deserialize<List<Estado>>(json, _json);

                CmbEstado.DisplayMember = "Sigla";
                CmbEstado.ValueMember = "Sigla";
                CmbEstado.DataSource = estados;
                CmbEstado.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // ex.ToString() mostra a InnerException com a causa real do SSL
                MessageBox.Show("Erro ao carregar UFs:\n" + ex.ToString());
            }
        }
        private async void CmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbEstado.SelectedValue is not string uf) return;

            try
            {
                CmbCidades.DataSource = null;
                var url = $"https://servicodados.ibge.gov.br/api/v1/localidades/estados/{uf}/municipios?orderBy=nome";
                var json = await _http.GetStringAsync(url);
                var cidades = JsonSerializer.Deserialize<List<Municipio>>(json, _json);

                CmbCidades.DisplayMember = "Nome";
                CmbCidades.ValueMember = "Id";
                CmbCidades.DataSource = cidades;
                CmbCidades.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar cidades: " + ex.Message);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente()
            {
                CPF = MtbCPF.Text.Trim(),
                Nome = TxbNome.Text.Trim(),
                Sexo = CmbSexo.Text.Trim(),
                Data_Nasc = Convert.ToDateTime(DtpDataNasc.Text.Trim()),
                Celular = MtbCelular.Text,
                Email = TxbEmail.Text.Trim(),
                Cep = MtbCEP.Text.Trim(),
                Cidade = CmbCidades.Text.Trim(),
                Estado = CmbEstado.Text.Trim()
            };

            string erro = _controller.Salvar(cliente);

            if (erro != null)
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                MessageBox.Show("Registro salvo com sucesso!!!", "Confirmação",
                MessageBoxButtons.OK);                
            }
            LimparCampos(this);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // teste
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox or ComboBox
                    or DateTimePicker or MaskedTextBox)
                {
                    ctrl.Enabled = true;
                }
            }

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox or ComboBox
                    or DateTimePicker or MaskedTextBox)
                {
                    ctrl.Text = null;
                }
            }

            MtbCPF.Focus();
            BtnExcluir.Enabled = false;
            BtnEditar.Enabled = false;
            BtnSalvar.Enabled = true;
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {

        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MtbCPF.Text)) return;

            if (MessageBox.Show("Excluir este cliente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string erro = _controller.Excluir(MtbCPF.Text);
            if (erro != null)
            {
                MessageBox.Show(erro);
                return;
            }
        }

        private void BtnListar_Click(object sender, EventArgs e)
        {
            RltClientes relatorio = new RltClientes();
            relatorio.Show();
            LimparCampos(this);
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

                // Percorre controles dentro de Panel, GroupBox, TabPage etc.
                if (c.HasChildren)
                    LimparCampos(c);
            }
        }
    }
}

