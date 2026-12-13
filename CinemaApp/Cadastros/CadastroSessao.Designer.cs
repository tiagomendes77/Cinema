namespace CinemaApp.Cadastros
{
    partial class CadastroSessao
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            cboFilme = new ReaLTaiizor.Controls.MaterialComboBox();
            cboSala = new ReaLTaiizor.Controls.MaterialComboBox();
            dtpData = new DateTimePicker();
            dtpHora = new DateTimePicker();
            materialLabel1 = new ReaLTaiizor.Controls.MaterialLabel();
            txtPreco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialLabel2 = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtPreco);
            tabPageCadastro.Controls.Add(materialLabel2);
            tabPageCadastro.Controls.Add(materialLabel1);
            tabPageCadastro.Controls.Add(cboFilme);
            tabPageCadastro.Controls.Add(cboSala);
            tabPageCadastro.Controls.Add(dtpData);
            tabPageCadastro.Controls.Add(dtpHora);
            tabPageCadastro.Size = new Size(486, 344);
            tabPageCadastro.Controls.SetChildIndex(dtpHora, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpData, 0);
            tabPageCadastro.Controls.SetChildIndex(cboSala, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFilme, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(materialLabel1, 0);
            tabPageCadastro.Controls.SetChildIndex(materialLabel2, 0);
            tabPageCadastro.Controls.SetChildIndex(txtPreco, 0);

            tabControlCadastro.Size = new Size(494, 372);

            cboFilme.AutoResize = false;
            cboFilme.BackColor = Color.FromArgb(255, 255, 255);
            cboFilme.Depth = 0;
            cboFilme.DrawMode = DrawMode.OwnerDrawVariable;
            cboFilme.DropDownHeight = 174;
            cboFilme.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilme.DropDownWidth = 121;
            cboFilme.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFilme.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFilme.Hint = "Filme";
            cboFilme.IntegralHeight = false;
            cboFilme.ItemHeight = 43;
            cboFilme.Location = new Point(18, 80);
            cboFilme.MaxDropDownItems = 4;
            cboFilme.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFilme.Name = "cboFilme";
            cboFilme.Size = new Size(451, 49);
            cboFilme.StartIndex = 0;
            cboFilme.TabIndex = 4;

            cboSala.AutoResize = false;
            cboSala.BackColor = Color.FromArgb(255, 255, 255);
            cboSala.Depth = 0;
            cboSala.DrawMode = DrawMode.OwnerDrawVariable;
            cboSala.DropDownHeight = 174;
            cboSala.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSala.DropDownWidth = 121;
            cboSala.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboSala.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboSala.Hint = "Sala";
            cboSala.IntegralHeight = false;
            cboSala.ItemHeight = 43;
            cboSala.Location = new Point(18, 150);
            cboSala.MaxDropDownItems = 4;
            cboSala.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboSala.Name = "cboSala";
            cboSala.Size = new Size(451, 49);
            cboSala.StartIndex = 0;
            cboSala.TabIndex = 5;

            dtpData.Font = new Font("Segoe UI", 14F);
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(102, 32);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(140, 32);
            dtpData.TabIndex = 6;

            dtpHora.CustomFormat = "HH:mm";
            dtpHora.Font = new Font("Segoe UI", 14F);
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.Location = new Point(266, 32);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(91, 32);
            dtpHora.TabIndex = 7;

            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(102, 10);
            materialLabel1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(35, 19);
            materialLabel1.TabIndex = 8;
            materialLabel1.Text = "Data";

            txtPreco.AnimateReadOnly = false;
            txtPreco.Depth = 0;
            txtPreco.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPreco.Hint = "Preço (R$)";
            txtPreco.Location = new Point(18, 220);
            txtPreco.MaxLength = 15;
            txtPreco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(209, 48);
            txtPreco.TabIndex = 9;
            txtPreco.TextAlign = HorizontalAlignment.Right;

            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(266, 10);
            materialLabel2.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(35, 19);
            materialLabel2.TabIndex = 10;
            materialLabel2.Text = "Hora";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 439);
            Location = new Point(0, 0);
            Name = "CadastroSessao";
            Text = "Cadastro de Sessão";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboFilme = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboSala = null!;
        private DateTimePicker dtpData = null!;
        private DateTimePicker dtpHora = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtPreco = null!;
        private ReaLTaiizor.Controls.MaterialLabel materialLabel1 = null!;
        private ReaLTaiizor.Controls.MaterialLabel materialLabel2 = null!;
    }
}
