namespace SisPadoca.View
{
    partial class RltClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvClientes = new DataGridView();
            LblBusca = new Label();
            TxbBusca = new TextBox();
            BtnBuscar = new Button();
            BtnFechar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 72);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(995, 438);
            dgvClientes.TabIndex = 83;
            // 
            // LblBusca
            // 
            LblBusca.AutoSize = true;
            LblBusca.Font = new Font("Tahoma", 12F);
            LblBusca.Location = new Point(12, 24);
            LblBusca.Name = "LblBusca";
            LblBusca.Size = new Size(70, 19);
            LblBusca.TabIndex = 86;
            LblBusca.Text = "Pesquisa";
            // 
            // TxbBusca
            // 
            TxbBusca.Font = new Font("Tahoma", 12F);
            TxbBusca.Location = new Point(99, 24);
            TxbBusca.Name = "TxbBusca";
            TxbBusca.Size = new Size(479, 27);
            TxbBusca.TabIndex = 85;
            // 
            // BtnBuscar
            // 
            BtnBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnBuscar.Location = new Point(596, 24);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(93, 42);
            BtnBuscar.TabIndex = 87;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = true;
            // 
            // BtnFechar
            // 
            BtnFechar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnFechar.Location = new Point(914, 24);
            BtnFechar.Name = "BtnFechar";
            BtnFechar.Size = new Size(93, 42);
            BtnFechar.TabIndex = 88;
            BtnFechar.Text = "Fechar";
            BtnFechar.UseVisualStyleBackColor = true;
            BtnFechar.Click += BtnFechar_Click;
            // 
            // RltClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 522);
            Controls.Add(BtnFechar);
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
    }
}