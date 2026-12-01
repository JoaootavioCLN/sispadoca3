using SisPadoca.View;
using System.Diagnostics;

namespace SisPadoca
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime Local = DateTime.Now;
            TssDataHora.Text = Local.ToString();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var clientes = new FrmClientes())
                clientes.ShowDialog();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Instanciação de objetos
            FrmProdutos CadProdutos = new FrmProdutos();
            CadProdutos.StartPosition = FormStartPosition.CenterScreen;
            // CadProdutos.WindowState = FormWindowState.Maximized;
            CadProdutos.ShowDialog();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            string usuario = Environment.UserName;        // ex.: "joao"
            string dominio = Environment.UserDomainName;  // domínio ou nome do PC
            string maquina = Environment.MachineName;     // nome do computador
            TtsUsuario.Text = " | Usuário: " + usuario + " | Estação: " + maquina;
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "calc.exe",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível abrir a calculadora:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            RltClientes rltClientes = new RltClientes();
            rltClientes.ShowDialog();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N))
            {
                clientesToolStripMenuItem_Click(
                    clientesToolStripMenuItem, EventArgs.Empty);

                return true;
            }

            if (keyData == (Keys.Control | Keys.L))
            {
                clientesToolStripMenuItem1_Click(
                    clientesToolStripMenuItem1, EventArgs.Empty);

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void tutoriaisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FrmTutorial tutorial = new FrmTutorial())
            {
                tutorial.ShowDialog(this);
            }
        }

        private void Tutorial_Click(object sender, EventArgs e)
        {
            using (FrmTutorial tutorial = new FrmTutorial())
            {
                tutorial.ShowDialog(this);
            }
        }
    }
}    

