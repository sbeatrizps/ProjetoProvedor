namespace ProvedorApp.Cadastros
{
    partial class CadastroChamado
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
            cboTipo = new ReaLTaiizor.Controls.MaterialComboBox();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtSolucao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataAbertura = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataFechamento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboContrato);
            tabPageCadastro.Controls.Add(cboTipo);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Controls.Add(txtDescricao);
            tabPageCadastro.Controls.Add(txtSolucao);
            tabPageCadastro.Controls.Add(txtDataAbertura);
            tabPageCadastro.Controls.Add(txtDataFechamento);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(639, 595);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboContrato, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTipo, 0);
            tabPageCadastro.Controls.SetChildIndex(cboStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDescricao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtSolucao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDataAbertura, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDataFechamento, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(647, 628);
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
            cboContrato.Size = new Size(504, 60);
            cboContrato.StartIndex = 0;
            cboContrato.TabIndex = 0;
            //
            // cboTipo
            //
            cboTipo.AutoResize = false;
            cboTipo.BackColor = Color.FromArgb(255, 255, 255);
            cboTipo.Depth = 0;
            cboTipo.DrawMode = DrawMode.OwnerDrawVariable;
            cboTipo.DropDownHeight = 218;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.DropDownWidth = 121;
            cboTipo.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboTipo.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboTipo.FormattingEnabled = true;
            cboTipo.Hint = "Tipo";
            cboTipo.IntegralHeight = false;
            cboTipo.ItemHeight = 54;
            cboTipo.Items.AddRange(new object[] { "Instalação", "Suporte", "Mudança de endereço", "Cancelamento" });
            cboTipo.Location = new Point(21, 89);
            cboTipo.Margin = new Padding(3, 4, 3, 4);
            cboTipo.MaxDropDownItems = 4;
            cboTipo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(300, 60);
            cboTipo.StartIndex = 0;
            cboTipo.TabIndex = 1;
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
            cboStatus.Items.AddRange(new object[] { "Aberto", "Em atendimento", "Concluído" });
            cboStatus.Location = new Point(327, 89);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(293, 60);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 2;
            //
            // txtDescricao
            //
            txtDescricao.AnimateReadOnly = false;
            txtDescricao.AutoCompleteMode = AutoCompleteMode.None;
            txtDescricao.AutoCompleteSource = AutoCompleteSource.None;
            txtDescricao.BackgroundImageLayout = ImageLayout.None;
            txtDescricao.CharacterCasing = CharacterCasing.Normal;
            txtDescricao.Depth = 0;
            txtDescricao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDescricao.HideSelection = true;
            txtDescricao.Hint = "Descrição do problema";
            txtDescricao.LeadingIcon = null;
            txtDescricao.Location = new Point(21, 157);
            txtDescricao.Margin = new Padding(3, 4, 3, 4);
            txtDescricao.MaxLength = 500;
            txtDescricao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PasswordChar = '\0';
            txtDescricao.PrefixSuffixText = null;
            txtDescricao.ReadOnly = false;
            txtDescricao.RightToLeft = RightToLeft.No;
            txtDescricao.SelectedText = "";
            txtDescricao.SelectionLength = 0;
            txtDescricao.SelectionStart = 0;
            txtDescricao.ShortcutsEnabled = true;
            txtDescricao.Size = new Size(599, 60);
            txtDescricao.TabIndex = 3;
            txtDescricao.TabStop = false;
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
            //
            // txtSolucao
            //
            txtSolucao.AnimateReadOnly = false;
            txtSolucao.AutoCompleteMode = AutoCompleteMode.None;
            txtSolucao.AutoCompleteSource = AutoCompleteSource.None;
            txtSolucao.BackgroundImageLayout = ImageLayout.None;
            txtSolucao.CharacterCasing = CharacterCasing.Normal;
            txtSolucao.Depth = 0;
            txtSolucao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSolucao.HideSelection = true;
            txtSolucao.Hint = "Solução (ao concluir)";
            txtSolucao.LeadingIcon = null;
            txtSolucao.Location = new Point(21, 225);
            txtSolucao.Margin = new Padding(3, 4, 3, 4);
            txtSolucao.MaxLength = 500;
            txtSolucao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtSolucao.Name = "txtSolucao";
            txtSolucao.PasswordChar = '\0';
            txtSolucao.PrefixSuffixText = null;
            txtSolucao.ReadOnly = false;
            txtSolucao.RightToLeft = RightToLeft.No;
            txtSolucao.SelectedText = "";
            txtSolucao.SelectionLength = 0;
            txtSolucao.SelectionStart = 0;
            txtSolucao.ShortcutsEnabled = true;
            txtSolucao.Size = new Size(599, 60);
            txtSolucao.TabIndex = 4;
            txtSolucao.TabStop = false;
            txtSolucao.TextAlign = HorizontalAlignment.Left;
            txtSolucao.TrailingIcon = null;
            txtSolucao.UseSystemPasswordChar = false;
            //
            // txtDataAbertura
            //
            txtDataAbertura.AnimateReadOnly = false;
            txtDataAbertura.AutoCompleteMode = AutoCompleteMode.None;
            txtDataAbertura.AutoCompleteSource = AutoCompleteSource.None;
            txtDataAbertura.BackgroundImageLayout = ImageLayout.None;
            txtDataAbertura.CharacterCasing = CharacterCasing.Normal;
            txtDataAbertura.Depth = 0;
            txtDataAbertura.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataAbertura.HideSelection = true;
            txtDataAbertura.Hint = "Data de Abertura";
            txtDataAbertura.LeadingIcon = null;
            txtDataAbertura.Location = new Point(21, 293);
            txtDataAbertura.Margin = new Padding(3, 4, 3, 4);
            txtDataAbertura.MaxLength = 32767;
            txtDataAbertura.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataAbertura.Name = "txtDataAbertura";
            txtDataAbertura.PasswordChar = '\0';
            txtDataAbertura.PrefixSuffixText = null;
            txtDataAbertura.ReadOnly = false;
            txtDataAbertura.RightToLeft = RightToLeft.No;
            txtDataAbertura.SelectedText = "";
            txtDataAbertura.SelectionLength = 0;
            txtDataAbertura.SelectionStart = 0;
            txtDataAbertura.ShortcutsEnabled = true;
            txtDataAbertura.Size = new Size(290, 60);
            txtDataAbertura.TabIndex = 5;
            txtDataAbertura.TabStop = false;
            txtDataAbertura.TextAlign = HorizontalAlignment.Left;
            txtDataAbertura.TrailingIcon = null;
            txtDataAbertura.UseSystemPasswordChar = false;
            //
            // txtDataFechamento
            //
            txtDataFechamento.AnimateReadOnly = false;
            txtDataFechamento.AutoCompleteMode = AutoCompleteMode.None;
            txtDataFechamento.AutoCompleteSource = AutoCompleteSource.None;
            txtDataFechamento.BackgroundImageLayout = ImageLayout.None;
            txtDataFechamento.CharacterCasing = CharacterCasing.Normal;
            txtDataFechamento.Depth = 0;
            txtDataFechamento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataFechamento.HideSelection = true;
            txtDataFechamento.Hint = "Data de Fechamento";
            txtDataFechamento.LeadingIcon = null;
            txtDataFechamento.Location = new Point(327, 293);
            txtDataFechamento.Margin = new Padding(3, 4, 3, 4);
            txtDataFechamento.MaxLength = 32767;
            txtDataFechamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataFechamento.Name = "txtDataFechamento";
            txtDataFechamento.PasswordChar = '\0';
            txtDataFechamento.PrefixSuffixText = null;
            txtDataFechamento.ReadOnly = false;
            txtDataFechamento.RightToLeft = RightToLeft.No;
            txtDataFechamento.SelectedText = "";
            txtDataFechamento.SelectionLength = 0;
            txtDataFechamento.SelectionStart = 0;
            txtDataFechamento.ShortcutsEnabled = true;
            txtDataFechamento.Size = new Size(293, 60);
            txtDataFechamento.TabIndex = 6;
            txtDataFechamento.TabStop = false;
            txtDataFechamento.TextAlign = HorizontalAlignment.Left;
            txtDataFechamento.TrailingIcon = null;
            txtDataFechamento.UseSystemPasswordChar = false;
            //
            // CadastroChamado
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroChamado";
            Padding = new Padding(3, 78, 3, 5);
            Text = "CadastroChamado";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboContrato;
        private ReaLTaiizor.Controls.MaterialComboBox cboTipo;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtSolucao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDataAbertura;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDataFechamento;
    }
}
