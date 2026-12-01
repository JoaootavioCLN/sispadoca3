
namespace SisPadoca.View
{
    partial class RltClientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvClientes = new DataGridView();
            LblBusca = new Label();
            TxbBusca = new TextBox();
            BtnBuscar = new Button();
            BtnFechar = new Button();
            BtnEditar = new Button();
            BtnExcluir = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();

            // dgvClientes
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 72);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(995, 438);
            dgvClientes.TabIndex = 83;

            // LblBusca
            LblBusca.AutoSize = true;
            LblBusca.Font = new Font("Tahoma", 12F);
            LblBusca.Location = new Point(12, 24);
            LblBusca.Name = "LblBusca";
            LblBusca.Size = new Size(70, 19);
            LblBusca.TabIndex = 86;
            LblBusca.Text = "Pesquisa";

            // TxbBusca
            TxbBusca.Font = new Font("Tahoma", 12F);
            TxbBusca.Location = new Point(99, 24);
            TxbBusca.Name = "TxbBusca";
            TxbBusca.Size = new Size(479, 27);
            TxbBusca.TabIndex = 85;

            // BtnBuscar
            BtnBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnBuscar.Location = new Point(596, 24);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(93, 42);
            BtnBuscar.TabIndex = 87;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = true;
            BtnBuscar.Click += BtnBuscar_Click;

            // BtnEditar
            BtnEditar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnEditar.Location = new Point(700, 24);
            BtnEditar.Name = "BtnEditar";
            BtnEditar.Size = new Size(93, 42);
            BtnEditar.TabIndex = 89;
            BtnEditar.Text = "Editar";
            BtnEditar.UseVisualStyleBackColor = true;
            BtnEditar.Click += BtnEditar_Click;

            // BtnExcluir
            BtnExcluir.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnExcluir.Location = new Point(804, 24);
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Size = new Size(93, 42);
            BtnExcluir.TabIndex = 90;
            BtnExcluir.Text = "Excluir";
            BtnExcluir.UseVisualStyleBackColor = true;
            BtnExcluir.Click += BtnExcluir_Click;

            // BtnFechar
            BtnFechar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnFechar.Location = new Point(914, 24);
            BtnFechar.Name = "BtnFechar";
            BtnFechar.Size = new Size(93, 42);
            BtnFechar.TabIndex = 88;
            BtnFechar.Text = "Fechar";
            BtnFechar.UseVisualStyleBackColor = true;
            BtnFechar.Click += BtnFechar_Click;

            // RltClientes
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 522);
            Controls.Add(BtnFechar);
            Controls.Add(BtnExcluir);
            Controls.Add(BtnEditar);
            Controls.Add(BtnBuscar);
            Controls.Add(LblBusca);
            Controls.Add(TxbBusca);
            Controls.Add(dgvClientes);
            Name = "RltClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Relatório de Clientes";
            Load += RltClientes_Load;

            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Label LblBusca;
        private TextBox TxbBusca;
        private Button BtnBuscar;
        private Button BtnFechar;
        private Button BtnEditar;
        private Button BtnExcluir;
    }
}
