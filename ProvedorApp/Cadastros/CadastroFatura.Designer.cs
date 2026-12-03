namespace ProvedorApp.Cadastros
{
    partial class CadastroFatura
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
            cboContrato = new ReaLTaiizor.Controls.MaterialComboBox();
            lblCompetencia = new ReaLTaiizor.Controls.MaterialLabel();
            dtpCompetencia = new DateTimePicker();
            lblVencimento = new ReaLTaiizor.Controls.MaterialLabel();
            dtpVencimento = new DateTimePicker();
            cboFormaPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPagamento = new ReaLTaiizor.Controls.MaterialLabel();
            dtpPagamento = new DateTimePicker();
            txtValorTotal = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            groupBoxItens = new GroupBox();
            cboDescricao = new ReaLTaiizor.Controls.MaterialComboBox();
            txtValorItem = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnAdicionar = new ReaLTaiizor.Controls.MaterialButton();
            btnRemover = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewItens = new DataGridView();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            groupBoxItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItens).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboContrato);
            tabPageCadastro.Controls.Add(lblCompetencia);
            tabPageCadastro.Controls.Add(dtpCompetencia);
            tabPageCadastro.Controls.Add(lblVencimento);
            tabPageCadastro.Controls.Add(dtpVencimento);
            tabPageCadastro.Controls.Add(cboFormaPagamento);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Controls.Add(lblPagamento);
            tabPageCadastro.Controls.Add(dtpPagamento);
            tabPageCadastro.Controls.Add(txtValorTotal);
            tabPageCadastro.Controls.Add(groupBoxItens);
            tabPageCadastro.Controls.Add(btnRemover);
            tabPageCadastro.Controls.Add(dataGridViewItens);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(729, 684);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboContrato, 0);
            tabPageCadastro.Controls.SetChildIndex(lblCompetencia, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpCompetencia, 0);
            tabPageCadastro.Controls.SetChildIndex(lblVencimento, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpVencimento, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFormaPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(cboStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtValorTotal, 0);
            tabPageCadastro.Controls.SetChildIndex(groupBoxItens, 0);
            tabPageCadastro.Controls.SetChildIndex(btnRemover, 0);
            tabPageCadastro.Controls.SetChildIndex(dataGridViewItens, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(737, 717);
            //
            // cboContrato
            //
            cboContrato.AutoResize = false;
            cboContrato.BackColor = Color.FromArgb(255, 255, 255);
            cboContrato.Depth = 0;
            cboContrato.DrawMode = DrawMode.OwnerDrawVariable;
            cboContrato.DropDownHeight = 218;
            cboContrato.DropDownStyle = ComboBoxStyle.DropDownList;
            cboContrato.DropDownWidth = 121;
            cboContrato.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboContrato.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboContrato.FormattingEnabled = true;
            cboContrato.Hint = "Contrato";
            cboContrato.IntegralHeight = false;
            cboContrato.ItemHeight = 54;
            cboContrato.Location = new Point(116, 21);
            cboContrato.Margin = new Padding(3, 4, 3, 4);
            cboContrato.MaxDropDownItems = 4;
            cboContrato.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboContrato.Name = "cboContrato";
            cboContrato.Size = new Size(604, 60);
            cboContrato.StartIndex = 0;
            cboContrato.TabIndex = 0;
            //
            // lblCompetencia
            //
            lblCompetencia.AutoSize = true;
            lblCompetencia.Depth = 0;
            lblCompetencia.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCompetencia.Location = new Point(21, 93);
            lblCompetencia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblCompetencia.Name = "lblCompetencia";
            lblCompetencia.Size = new Size(100, 24);
            lblCompetencia.TabIndex = 20;
            lblCompetencia.Text = "Competência";
            //
            // dtpCompetencia
            //
            dtpCompetencia.CustomFormat = "MM/yyyy";
            dtpCompetencia.Font = new Font("Segoe UI", 12F);
            dtpCompetencia.Format = DateTimePickerFormat.Custom;
            dtpCompetencia.Location = new Point(21, 121);
            dtpCompetencia.Margin = new Padding(3, 4, 3, 4);
            dtpCompetencia.Name = "dtpCompetencia";
            dtpCompetencia.Size = new Size(150, 34);
            dtpCompetencia.TabIndex = 1;
            //
            // lblVencimento
            //
            lblVencimento.AutoSize = true;
            lblVencimento.Depth = 0;
            lblVencimento.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblVencimento.Location = new Point(190, 93);
            lblVencimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblVencimento.Name = "lblVencimento";
            lblVencimento.Size = new Size(100, 24);
            lblVencimento.TabIndex = 21;
            lblVencimento.Text = "Vencimento";
            //
            // dtpVencimento
            //
            dtpVencimento.Font = new Font("Segoe UI", 12F);
            dtpVencimento.Format = DateTimePickerFormat.Short;
            dtpVencimento.Location = new Point(190, 121);
            dtpVencimento.Margin = new Padding(3, 4, 3, 4);
            dtpVencimento.Name = "dtpVencimento";
            dtpVencimento.Size = new Size(160, 34);
            dtpVencimento.TabIndex = 2;
            //
            // cboFormaPagamento
            //
            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboFormaPagamento.Depth = 0;
            cboFormaPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboFormaPagamento.DropDownHeight = 218;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.DropDownWidth = 121;
            cboFormaPagamento.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFormaPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFormaPagamento.FormattingEnabled = true;
            cboFormaPagamento.Hint = "Forma Pagamento";
            cboFormaPagamento.IntegralHeight = false;
            cboFormaPagamento.ItemHeight = 54;
            cboFormaPagamento.Items.AddRange(new object[] { "Boleto", "PIX", "Cartão" });
            cboFormaPagamento.Location = new Point(370, 89);
            cboFormaPagamento.Margin = new Padding(3, 4, 3, 4);
            cboFormaPagamento.MaxDropDownItems = 4;
            cboFormaPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(350, 60);
            cboFormaPagamento.StartIndex = 0;
            cboFormaPagamento.TabIndex = 3;
            //
            // cboStatus
            //
            cboStatus.AutoResize = false;
            cboStatus.BackColor = Color.FromArgb(255, 255, 255);
            cboStatus.Depth = 0;
            cboStatus.DrawMode = DrawMode.OwnerDrawVariable;
            cboStatus.DropDownHeight = 218;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.DropDownWidth = 121;
            cboStatus.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboStatus.FormattingEnabled = true;
            cboStatus.Hint = "Status";
            cboStatus.IntegralHeight = false;
            cboStatus.ItemHeight = 54;
            cboStatus.Items.AddRange(new object[] { "Aberta", "Paga", "Vencida", "Cancelada" });
            cboStatus.Location = new Point(21, 165);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 60);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 4;
            //
            // lblPagamento
            //
            lblPagamento.AutoSize = true;
            lblPagamento.Depth = 0;
            lblPagamento.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPagamento.Location = new Point(240, 165);
            lblPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPagamento.Name = "lblPagamento";
            lblPagamento.Size = new Size(100, 24);
            lblPagamento.TabIndex = 22;
            lblPagamento.Text = "Data de Pagamento";
            //
            // dtpPagamento
            //
            dtpPagamento.ShowCheckBox = true;
            dtpPagamento.Checked = false;
            dtpPagamento.Font = new Font("Segoe UI", 12F);
            dtpPagamento.Format = DateTimePickerFormat.Short;
            dtpPagamento.Location = new Point(240, 193);
            dtpPagamento.Margin = new Padding(3, 4, 3, 4);
            dtpPagamento.Name = "dtpPagamento";
            dtpPagamento.Size = new Size(190, 34);
            dtpPagamento.TabIndex = 5;
            //
            // txtValorTotal
            //
            txtValorTotal.AnimateReadOnly = false;
            txtValorTotal.AutoCompleteMode = AutoCompleteMode.None;
            txtValorTotal.AutoCompleteSource = AutoCompleteSource.None;
            txtValorTotal.BackgroundImageLayout = ImageLayout.None;
            txtValorTotal.CharacterCasing = CharacterCasing.Normal;
            txtValorTotal.Depth = 0;
            txtValorTotal.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorTotal.HideSelection = true;
            txtValorTotal.Hint = "Valor Total (R$)";
            txtValorTotal.LeadingIcon = null;
            txtValorTotal.Location = new Point(450, 165);
            txtValorTotal.Margin = new Padding(3, 4, 3, 4);
            txtValorTotal.MaxLength = 32767;
            txtValorTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorTotal.Name = "txtValorTotal";
            txtValorTotal.PasswordChar = '\0';
            txtValorTotal.PrefixSuffixText = null;
            txtValorTotal.ReadOnly = false;
            txtValorTotal.RightToLeft = RightToLeft.No;
            txtValorTotal.SelectedText = "";
            txtValorTotal.SelectionLength = 0;
            txtValorTotal.SelectionStart = 0;
            txtValorTotal.ShortcutsEnabled = true;
            txtValorTotal.Size = new Size(270, 60);
            txtValorTotal.TabIndex = 6;
            txtValorTotal.TabStop = false;
            txtValorTotal.TextAlign = HorizontalAlignment.Left;
            txtValorTotal.TrailingIcon = null;
            txtValorTotal.UseSystemPasswordChar = false;
            //
            // groupBoxItens
            //
            groupBoxItens.Controls.Add(cboDescricao);
            groupBoxItens.Controls.Add(txtValorItem);
            groupBoxItens.Controls.Add(btnAdicionar);
            groupBoxItens.Font = new Font("Segoe UI", 12F);
            groupBoxItens.Location = new Point(21, 240);
            groupBoxItens.Margin = new Padding(3, 4, 3, 4);
            groupBoxItens.Name = "groupBoxItens";
            groupBoxItens.Padding = new Padding(3, 4, 3, 4);
            groupBoxItens.Size = new Size(699, 110);
            groupBoxItens.TabIndex = 7;
            groupBoxItens.TabStop = false;
            groupBoxItens.Text = "..:: Itens da Fatura ::..";
            //
            // cboDescricao
            //
            cboDescricao.AutoResize = false;
            cboDescricao.BackColor = Color.FromArgb(255, 255, 255);
            cboDescricao.Depth = 0;
            cboDescricao.DrawMode = DrawMode.OwnerDrawVariable;
            cboDescricao.DropDownHeight = 218;
            cboDescricao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDescricao.DropDownWidth = 121;
            cboDescricao.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboDescricao.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboDescricao.FormattingEnabled = true;
            cboDescricao.Hint = "Descrição";
            cboDescricao.IntegralHeight = false;
            cboDescricao.ItemHeight = 54;
            cboDescricao.Items.AddRange(new object[] { "Mensalidade", "Taxa de instalação", "Desconto", "Multa" });
            cboDescricao.Location = new Point(15, 35);
            cboDescricao.Margin = new Padding(3, 4, 3, 4);
            cboDescricao.MaxDropDownItems = 4;
            cboDescricao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboDescricao.Name = "cboDescricao";
            cboDescricao.Size = new Size(290, 60);
            cboDescricao.StartIndex = 0;
            cboDescricao.TabIndex = 0;
            //
            // txtValorItem
            //
            txtValorItem.AnimateReadOnly = false;
            txtValorItem.AutoCompleteMode = AutoCompleteMode.None;
            txtValorItem.AutoCompleteSource = AutoCompleteSource.None;
            txtValorItem.BackgroundImageLayout = ImageLayout.None;
            txtValorItem.CharacterCasing = CharacterCasing.Normal;
            txtValorItem.Depth = 0;
            txtValorItem.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorItem.HideSelection = true;
            txtValorItem.Hint = "Valor (R$)";
            txtValorItem.LeadingIcon = null;
            txtValorItem.Location = new Point(315, 35);
            txtValorItem.Margin = new Padding(3, 4, 3, 4);
            txtValorItem.MaxLength = 32767;
            txtValorItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorItem.Name = "txtValorItem";
            txtValorItem.PasswordChar = '\0';
            txtValorItem.PrefixSuffixText = null;
            txtValorItem.ReadOnly = false;
            txtValorItem.RightToLeft = RightToLeft.No;
            txtValorItem.SelectedText = "";
            txtValorItem.SelectionLength = 0;
            txtValorItem.SelectionStart = 0;
            txtValorItem.ShortcutsEnabled = true;
            txtValorItem.Size = new Size(180, 60);
            txtValorItem.TabIndex = 1;
            txtValorItem.TabStop = false;
            txtValorItem.TextAlign = HorizontalAlignment.Left;
            txtValorItem.TrailingIcon = null;
            txtValorItem.UseSystemPasswordChar = false;
            //
            // btnAdicionar
            //
            btnAdicionar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionar.Depth = 0;
            btnAdicionar.HighEmphasis = true;
            btnAdicionar.Icon = null;
            btnAdicionar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionar.Location = new Point(505, 43);
            btnAdicionar.Margin = new Padding(5, 8, 5, 8);
            btnAdicionar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.NoAccentTextColor = Color.Empty;
            btnAdicionar.Size = new Size(180, 45);
            btnAdicionar.TabIndex = 2;
            btnAdicionar.Text = "+  Adicionar Item";
            btnAdicionar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionar.UseAccentColor = false;
            btnAdicionar.UseVisualStyleBackColor = true;
            //
            // btnRemover
            //
            btnRemover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemover.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemover.Depth = 0;
            btnRemover.HighEmphasis = true;
            btnRemover.Icon = null;
            btnRemover.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemover.Location = new Point(21, 362);
            btnRemover.Margin = new Padding(5, 8, 5, 8);
            btnRemover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemover.Name = "btnRemover";
            btnRemover.NoAccentTextColor = Color.Empty;
            btnRemover.Size = new Size(180, 45);
            btnRemover.TabIndex = 8;
            btnRemover.Text = "-  Remover Item";
            btnRemover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemover.UseAccentColor = false;
            btnRemover.UseVisualStyleBackColor = true;
            //
            // dataGridViewItens
            //
            dataGridViewItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItens.Location = new Point(21, 420);
            dataGridViewItens.Margin = new Padding(3, 4, 3, 4);
            dataGridViewItens.Name = "dataGridViewItens";
            dataGridViewItens.RowHeadersWidth = 51;
            dataGridViewItens.Size = new Size(699, 175);
            dataGridViewItens.TabIndex = 9;
            //
            // CadastroFatura
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 800);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MaximumSize = new Size(743, 800);
            MinimumSize = new Size(743, 800);
            Name = "CadastroFatura";
            Padding = new Padding(3, 78, 3, 5);
            Text = "CadastroFatura";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewItens).EndInit();
            groupBoxItens.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboContrato;
        private ReaLTaiizor.Controls.MaterialLabel lblCompetencia;
        private DateTimePicker dtpCompetencia;
        private ReaLTaiizor.Controls.MaterialLabel lblVencimento;
        private DateTimePicker dtpVencimento;
        private ReaLTaiizor.Controls.MaterialComboBox cboFormaPagamento;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialLabel lblPagamento;
        private DateTimePicker dtpPagamento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorTotal;
        private GroupBox groupBoxItens;
        private ReaLTaiizor.Controls.MaterialComboBox cboDescricao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorItem;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionar;
        private ReaLTaiizor.Controls.MaterialButton btnRemover;
        private DataGridView dataGridViewItens;
    }
}
