namespace CinemaApp.Cadastros
{
    partial class CadastroIngresso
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
            txtDocumento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblDataCompra = new ReaLTaiizor.Controls.MaterialLabel();
            dtpDataCompra = new DateTimePicker();
            cboFormaPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            cboSessao = new ReaLTaiizor.Controls.MaterialComboBox();
            lblInfoSala = new ReaLTaiizor.Controls.MaterialLabel();
            lblFileira = new ReaLTaiizor.Controls.MaterialLabel();
            nudFileira = new NumericUpDown();
            lblAssento = new ReaLTaiizor.Controls.MaterialLabel();
            nudAssento = new NumericUpDown();
            chkMeiaEntrada = new ReaLTaiizor.Controls.MaterialCheckBox();
            btnAdicionarItem = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverItem = new ReaLTaiizor.Controls.MaterialButton();
            dgvItens = new DataGridView();
            txtValorTotal = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFileira).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAssento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtValorTotal);
            tabPageCadastro.Controls.Add(dgvItens);
            tabPageCadastro.Controls.Add(btnRemoverItem);
            tabPageCadastro.Controls.Add(btnAdicionarItem);
            tabPageCadastro.Controls.Add(chkMeiaEntrada);
            tabPageCadastro.Controls.Add(nudAssento);
            tabPageCadastro.Controls.Add(lblAssento);
            tabPageCadastro.Controls.Add(nudFileira);
            tabPageCadastro.Controls.Add(lblFileira);
            tabPageCadastro.Controls.Add(lblInfoSala);
            tabPageCadastro.Controls.Add(cboSessao);
            tabPageCadastro.Controls.Add(cboFormaPagamento);
            tabPageCadastro.Controls.Add(dtpDataCompra);
            tabPageCadastro.Controls.Add(lblDataCompra);
            tabPageCadastro.Controls.Add(txtDocumento);
            tabPageCadastro.Size = new Size(730, 490);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);

            tabControlCadastro.Size = new Size(738, 518);

            txtDocumento.AnimateReadOnly = false;
            txtDocumento.Depth = 0;
            txtDocumento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDocumento.Hint = "Documento (CPF/RG)";
            txtDocumento.Location = new Point(110, 16);
            txtDocumento.MaxLength = 20;
            txtDocumento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(210, 48);
            txtDocumento.TabIndex = 1;

            lblDataCompra.AutoSize = true;
            lblDataCompra.Depth = 0;
            lblDataCompra.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDataCompra.Location = new Point(335, 10);
            lblDataCompra.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDataCompra.Name = "lblDataCompra";
            lblDataCompra.Size = new Size(105, 19);
            lblDataCompra.TabIndex = 2;
            lblDataCompra.Text = "Data da Compra";

            dtpDataCompra.Font = new Font("Segoe UI", 12F);
            dtpDataCompra.Location = new Point(335, 32);
            dtpDataCompra.Name = "dtpDataCompra";
            dtpDataCompra.Size = new Size(175, 29);
            dtpDataCompra.TabIndex = 3;

            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboFormaPagamento.Depth = 0;
            cboFormaPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboFormaPagamento.DropDownHeight = 174;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFormaPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFormaPagamento.Hint = "Forma de Pagamento";
            cboFormaPagamento.IntegralHeight = false;
            cboFormaPagamento.ItemHeight = 43;
            cboFormaPagamento.Items.AddRange(new object[] { "Dinheiro", "Cartão de Crédito", "Cartão de Débito", "Pix" });
            cboFormaPagamento.Location = new Point(525, 16);
            cboFormaPagamento.MaxDropDownItems = 4;
            cboFormaPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(187, 49);
            cboFormaPagamento.TabIndex = 4;

            cboSessao.AutoResize = false;
            cboSessao.BackColor = Color.FromArgb(255, 255, 255);
            cboSessao.Depth = 0;
            cboSessao.DrawMode = DrawMode.OwnerDrawVariable;
            cboSessao.DropDownHeight = 174;
            cboSessao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSessao.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboSessao.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboSessao.Hint = "Sessão";
            cboSessao.IntegralHeight = false;
            cboSessao.ItemHeight = 43;
            cboSessao.Location = new Point(18, 78);
            cboSessao.MaxDropDownItems = 6;
            cboSessao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboSessao.Name = "cboSessao";
            cboSessao.Size = new Size(694, 49);
            cboSessao.TabIndex = 5;
            cboSessao.SelectedIndexChanged += cboSessao_SelectedIndexChanged;

            lblInfoSala.AutoSize = true;
            lblInfoSala.Depth = 0;
            lblInfoSala.Font = new Font("Roboto", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblInfoSala.Location = new Point(18, 134);
            lblInfoSala.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblInfoSala.Name = "lblInfoSala";
            lblInfoSala.Size = new Size(340, 18);
            lblInfoSala.TabIndex = 6;
            lblInfoSala.Text = "Selecione uma sessão para visualizar os limites da sala.";

            lblFileira.AutoSize = true;
            lblFileira.Depth = 0;
            lblFileira.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblFileira.Location = new Point(18, 162);
            lblFileira.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblFileira.Name = "lblFileira";
            lblFileira.Size = new Size(52, 19);
            lblFileira.TabIndex = 7;
            lblFileira.Text = "Fileira";

            nudFileira.Location = new Point(18, 185);
            nudFileira.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudFileira.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFileira.Name = "nudFileira";
            nudFileira.Size = new Size(85, 23);
            nudFileira.TabIndex = 8;
            nudFileira.TextAlign = HorizontalAlignment.Center;
            nudFileira.Value = new decimal(new int[] { 1, 0, 0, 0 });

            lblAssento.AutoSize = true;
            lblAssento.Depth = 0;
            lblAssento.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAssento.Location = new Point(118, 162);
            lblAssento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblAssento.Name = "lblAssento";
            lblAssento.Size = new Size(60, 19);
            lblAssento.TabIndex = 9;
            lblAssento.Text = "Assento";

            nudAssento.Location = new Point(118, 185);
            nudAssento.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudAssento.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAssento.Name = "nudAssento";
            nudAssento.Size = new Size(85, 23);
            nudAssento.TabIndex = 10;
            nudAssento.TextAlign = HorizontalAlignment.Center;
            nudAssento.Value = new decimal(new int[] { 1, 0, 0, 0 });

            chkMeiaEntrada.AutoSize = true;
            chkMeiaEntrada.Depth = 0;
            chkMeiaEntrada.Location = new Point(218, 178);
            chkMeiaEntrada.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            chkMeiaEntrada.Name = "chkMeiaEntrada";
            chkMeiaEntrada.Size = new Size(126, 37);
            chkMeiaEntrada.TabIndex = 11;
            chkMeiaEntrada.Text = "Meia-entrada";
            chkMeiaEntrada.UseVisualStyleBackColor = true;

            btnAdicionarItem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarItem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarItem.Depth = 0;
            btnAdicionarItem.HighEmphasis = true;
            btnAdicionarItem.Icon = null;
            btnAdicionarItem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarItem.Location = new Point(365, 178);
            btnAdicionarItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarItem.Name = "btnAdicionarItem";
            btnAdicionarItem.NoAccentTextColor = Color.Empty;
            btnAdicionarItem.Size = new Size(105, 36);
            btnAdicionarItem.TabIndex = 12;
            btnAdicionarItem.Text = "Adicionar";
            btnAdicionarItem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarItem.UseAccentColor = false;
            btnAdicionarItem.UseVisualStyleBackColor = true;
            btnAdicionarItem.Click += btnAdicionarItem_Click;

            btnRemoverItem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverItem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverItem.Depth = 0;
            btnRemoverItem.HighEmphasis = true;
            btnRemoverItem.Icon = null;
            btnRemoverItem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverItem.Location = new Point(480, 178);
            btnRemoverItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverItem.Name = "btnRemoverItem";
            btnRemoverItem.NoAccentTextColor = Color.Empty;
            btnRemoverItem.Size = new Size(95, 36);
            btnRemoverItem.TabIndex = 13;
            btnRemoverItem.Text = "Remover";
            btnRemoverItem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverItem.UseAccentColor = false;
            btnRemoverItem.UseVisualStyleBackColor = true;
            btnRemoverItem.Click += btnRemoverItem_Click;

            txtValorTotal.AnimateReadOnly = false;
            txtValorTotal.Depth = 0;
            txtValorTotal.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            txtValorTotal.Hint = "Valor Total";
            txtValorTotal.Location = new Point(585, 168);
            txtValorTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorTotal.Name = "txtValorTotal";
            txtValorTotal.ReadOnly = true;
            txtValorTotal.Size = new Size(127, 48);
            txtValorTotal.TabIndex = 14;
            txtValorTotal.TabStop = false;
            txtValorTotal.TextAlign = HorizontalAlignment.Right;

            dgvItens.AllowUserToAddRows = false;
            dgvItens.AllowUserToDeleteRows = false;
            dgvItens.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Location = new Point(18, 226);
            dgvItens.MultiSelect = false;
            dgvItens.Name = "dgvItens";
            dgvItens.ReadOnly = true;
            dgvItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItens.Size = new Size(694, 200);
            dgvItens.TabIndex = 15;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 585);
            MinimumSize = new Size(744, 585);
            Name = "CadastroIngresso";
            Text = "Venda de Ingresso";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudFileira).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAssento).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDocumento = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblDataCompra = null!;
        private DateTimePicker dtpDataCompra = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboFormaPagamento = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboSessao = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblInfoSala = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblFileira = null!;
        private NumericUpDown nudFileira = null!;
        private ReaLTaiizor.Controls.MaterialLabel lblAssento = null!;
        private NumericUpDown nudAssento = null!;
        private ReaLTaiizor.Controls.MaterialCheckBox chkMeiaEntrada = null!;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarItem = null!;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverItem = null!;
        private DataGridView dgvItens = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorTotal = null!;
    }
}
