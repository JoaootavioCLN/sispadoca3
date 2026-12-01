
namespace SisPadoca.View
{
    partial class FrmTutorial
    {
        private System.ComponentModel.IContainer components = null;

        private Label LblTitulo;
        private Label LblSubtitulo;
        private Label LblCadastro;
        private Label LblSalvar;
        private Label LblListarCadastro;
        private Label LblPrincipal;
        private Label LblAbrirCadastro;
        private Label LblAbrirRelatorio;
        private Label LblRelatorio;
        private Label LblEditar;
        private Label LblExcluir;
        private Label LblPesquisar;
        private Label LblObservacao;
        private Button BtnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            LblTitulo = new Label();
            LblSubtitulo = new Label();
            LblCadastro = new Label();
            LblSalvar = new Label();
            LblListarCadastro = new Label();
            LblPrincipal = new Label();
            LblAbrirCadastro = new Label();
            LblAbrirRelatorio = new Label();
            LblRelatorio = new Label();
            LblEditar = new Label();
            LblExcluir = new Label();
            LblPesquisar = new Label();
            LblObservacao = new Label();
            BtnFechar = new Button();

            SuspendLayout();

            // LblTitulo
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Tahoma", 22F, FontStyle.Bold);
            LblTitulo.Location = new Point(30, 20);
            LblTitulo.Text = "TUTORIAL DO SISTEMA";

            // LblSubtitulo
            LblSubtitulo.AutoSize = true;
            LblSubtitulo.Font = new Font("Tahoma", 10F);
            LblSubtitulo.Location = new Point(34, 65);
            LblSubtitulo.Text = "Atalhos de teclado e comandos do SisPadoca";

            // LblCadastro
            LblCadastro.AutoSize = true;
            LblCadastro.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            LblCadastro.Location = new Point(35, 115);
            LblCadastro.Text = "CADASTRO DE CLIENTES";

            // LblSalvar
            LblSalvar.AutoSize = true;
            LblSalvar.Font = new Font("Tahoma", 11F);
            LblSalvar.Location = new Point(45, 155);
            LblSalvar.Text = "Ctrl + S  -  Salvar ou atualizar o cadastro do cliente";

            // LblListarCadastro
            LblListarCadastro.AutoSize = true;
            LblListarCadastro.Font = new Font("Tahoma", 11F);
            LblListarCadastro.Location = new Point(45, 185);
            LblListarCadastro.Text = "Ctrl + L  -  Abrir a lista de clientes";

            // LblPrincipal
            LblPrincipal.AutoSize = true;
            LblPrincipal.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            LblPrincipal.Location = new Point(35, 235);
            LblPrincipal.Text = "TELA PRINCIPAL";

            // LblAbrirCadastro
            LblAbrirCadastro.AutoSize = true;
            LblAbrirCadastro.Font = new Font("Tahoma", 11F);
            LblAbrirCadastro.Location = new Point(45, 275);
            LblAbrirCadastro.Text = "Ctrl + N  -  Abrir o cadastro de clientes";

            // LblAbrirRelatorio
            LblAbrirRelatorio.AutoSize = true;
            LblAbrirRelatorio.Font = new Font("Tahoma", 11F);
            LblAbrirRelatorio.Location = new Point(45, 305);
            LblAbrirRelatorio.Text = "Ctrl + L  -  Abrir o relatório de clientes";

            // LblRelatorio
            LblRelatorio.AutoSize = true;
            LblRelatorio.Font = new Font("Tahoma", 14F, FontStyle.Bold);
            LblRelatorio.Location = new Point(425, 115);
            LblRelatorio.Text = "RELATÓRIO DE CLIENTES";

            // LblEditar
            LblEditar.AutoSize = true;
            LblEditar.Font = new Font("Tahoma", 11F);
            LblEditar.Location = new Point(435, 155);
            LblEditar.Text = "Ctrl + E  -  Editar o cliente selecionado";

            // LblExcluir
            LblExcluir.AutoSize = true;
            LblExcluir.Font = new Font("Tahoma", 11F);
            LblExcluir.Location = new Point(435, 185);
            LblExcluir.Text = "Delete  -  Excluir o cliente selecionado";

            // LblPesquisar
            LblPesquisar.AutoSize = true;
            LblPesquisar.Font = new Font("Tahoma", 11F);
            LblPesquisar.Location = new Point(435, 215);
            LblPesquisar.Text = "Ctrl + F  -  Ir para o campo de pesquisa";

            // LblObservacao
            LblObservacao.AutoSize = true;
            LblObservacao.Font = new Font("Tahoma", 9F, FontStyle.Italic);
            LblObservacao.Location = new Point(435, 275);
            LblObservacao.Size = new Size(320, 70);
            LblObservacao.Text =
                "Observação:\n" +
                "Os atalhos de edição e exclusão funcionam\n" +
                "quando a tabela de clientes está em foco.";

            // BtnFechar
            BtnFechar.Font = new Font("Tahoma", 12F);
            BtnFechar.Location = new Point(650, 365);
            BtnFechar.Size = new Size(110, 45);
            BtnFechar.Text = "Fechar";
            BtnFechar.UseVisualStyleBackColor = true;
            BtnFechar.Click += BtnFechar_Click;

            // FrmTutorial
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(800, 450);
            Controls.Add(LblTitulo);
            Controls.Add(LblSubtitulo);
            Controls.Add(LblCadastro);
            Controls.Add(LblSalvar);
            Controls.Add(LblListarCadastro);
            Controls.Add(LblPrincipal);
            Controls.Add(LblAbrirCadastro);
            Controls.Add(LblAbrirRelatorio);
            Controls.Add(LblRelatorio);
            Controls.Add(LblEditar);
            Controls.Add(LblExcluir);
            Controls.Add(LblPesquisar);
            Controls.Add(LblObservacao);
            Controls.Add(BtnFechar);
            Name = "FrmTutorial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tutorial - SisPadoca";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
