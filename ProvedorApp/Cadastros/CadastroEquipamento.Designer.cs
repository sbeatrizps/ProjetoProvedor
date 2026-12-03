namespace ProvedorApp.Cadastros
{
    partial class CadastroEquipamento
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
            cboTipo = new ReaLTaiizor.Controls.MaterialComboBox();
            txtModelo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumeroSerie = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtMac = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboContrato = new ReaLTaiizor.Controls.MaterialComboBox();
            btnEstoque = new ReaLTaiizor.Controls.MaterialButton();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboTipo);
            tabPageCadastro.Controls.Add(txtModelo);
            tabPageCadastro.Controls.Add(txtNumeroSerie);
            tabPageCadastro.Controls.Add(txtMac);
            tabPageCadastro.Controls.Add(cboContrato);
            tabPageCadastro.Controls.Add(btnEstoque);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(639, 595);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTipo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtModelo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumeroSerie, 0);
            tabPageCadastro.Controls.SetChildIndex(txtMac, 0);
            tabPageCadastro.Controls.SetChildIndex(cboContrato, 0);
            tabPageCadastro.Controls.SetChildIndex(btnEstoque, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(647, 628);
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
            cboTipo.Items.AddRange(new object[] { "Roteador", "ONU" });
            cboTipo.Location = new Point(116, 21);
            cboTipo.Margin = new Padding(3, 4, 3, 4);
            cboTipo.MaxDropDownItems = 4;
            cboTipo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(200, 60);
            cboTipo.StartIndex = 0;
            cboTipo.TabIndex = 0;
            //
            // txtModelo
            //
            txtModelo.AnimateReadOnly = false;
            txtModelo.AutoCompleteMode = AutoCompleteMode.None;
            txtModelo.AutoCompleteSource = AutoCompleteSource.None;
            txtModelo.BackgroundImageLayout = ImageLayout.None;
            txtModelo.CharacterCasing = CharacterCasing.Normal;
            txtModelo.Depth = 0;
            txtModelo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtModelo.HideSelection = true;
            txtModelo.Hint = "Modelo";
            txtModelo.LeadingIcon = null;
            txtModelo.Location = new Point(322, 21);
            txtModelo.Margin = new Padding(3, 4, 3, 4);
            txtModelo.MaxLength = 50;
            txtModelo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtModelo.Name = "txtModelo";
            txtModelo.PasswordChar = '\0';
            txtModelo.PrefixSuffixText = null;
            txtModelo.ReadOnly = false;
            txtModelo.RightToLeft = RightToLeft.No;
            txtModelo.SelectedText = "";
            txtModelo.SelectionLength = 0;
            txtModelo.SelectionStart = 0;
            txtModelo.ShortcutsEnabled = true;
            txtModelo.Size = new Size(298, 60);
            txtModelo.TabIndex = 1;
            txtModelo.TabStop = false;
            txtModelo.TextAlign = HorizontalAlignment.Left;
            txtModelo.TrailingIcon = null;
            txtModelo.UseSystemPasswordChar = false;
            //
            // txtNumeroSerie
            //
            txtNumeroSerie.AnimateReadOnly = false;
            txtNumeroSerie.AutoCompleteMode = AutoCompleteMode.None;
            txtNumeroSerie.AutoCompleteSource = AutoCompleteSource.None;
            txtNumeroSerie.BackgroundImageLayout = ImageLayout.None;
            txtNumeroSerie.CharacterCasing = CharacterCasing.Upper;
            txtNumeroSerie.Depth = 0;
            txtNumeroSerie.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroSerie.HideSelection = true;
            txtNumeroSerie.Hint = "Número de Série";
            txtNumeroSerie.LeadingIcon = null;
            txtNumeroSerie.Location = new Point(21, 89);
            txtNumeroSerie.Margin = new Padding(3, 4, 3, 4);
            txtNumeroSerie.MaxLength = 50;
            txtNumeroSerie.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.PasswordChar = '\0';
            txtNumeroSerie.PrefixSuffixText = null;
            txtNumeroSerie.ReadOnly = false;
            txtNumeroSerie.RightToLeft = RightToLeft.No;
            txtNumeroSerie.SelectedText = "";
            txtNumeroSerie.SelectionLength = 0;
            txtNumeroSerie.SelectionStart = 0;
            txtNumeroSerie.ShortcutsEnabled = true;
            txtNumeroSerie.Size = new Size(300, 60);
            txtNumeroSerie.TabIndex = 2;
            txtNumeroSerie.TabStop = false;
            txtNumeroSerie.TextAlign = HorizontalAlignment.Left;
            txtNumeroSerie.TrailingIcon = null;
            txtNumeroSerie.UseSystemPasswordChar = false;
            //
            // txtMac
            //
            txtMac.AnimateReadOnly = false;
            txtMac.AutoCompleteMode = AutoCompleteMode.None;
            txtMac.AutoCompleteSource = AutoCompleteSource.None;
            txtMac.BackgroundImageLayout = ImageLayout.None;
            txtMac.CharacterCasing = CharacterCasing.Upper;
            txtMac.Depth = 0;
            txtMac.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtMac.HideSelection = true;
            txtMac.Hint = "MAC (AA:BB:CC:DD:EE:FF)";
            txtMac.LeadingIcon = null;
            txtMac.Location = new Point(327, 89);
            txtMac.Margin = new Padding(3, 4, 3, 4);
            txtMac.MaxLength = 17;
            txtMac.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtMac.Name = "txtMac";
            txtMac.PasswordChar = '\0';
            txtMac.PrefixSuffixText = null;
            txtMac.ReadOnly = false;
            txtMac.RightToLeft = RightToLeft.No;
            txtMac.SelectedText = "";
            txtMac.SelectionLength = 0;
            txtMac.SelectionStart = 0;
            txtMac.ShortcutsEnabled = true;
            txtMac.Size = new Size(293, 60);
            txtMac.TabIndex = 3;
            txtMac.TabStop = false;
            txtMac.TextAlign = HorizontalAlignment.Left;
            txtMac.TrailingIcon = null;
            txtMac.UseSystemPasswordChar = false;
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
            cboContrato.Hint = "Contrato (em comodato)";
            cboContrato.IntegralHeight = false;
            cboContrato.ItemHeight = 54;
            cboContrato.Location = new Point(21, 157);
            cboContrato.Margin = new Padding(3, 4, 3, 4);
            cboContrato.MaxDropDownItems = 4;
            cboContrato.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboContrato.Name = "cboContrato";
            cboContrato.Size = new Size(599, 60);
            cboContrato.StartIndex = 0;
            cboContrato.TabIndex = 4;
            //
            // btnEstoque
            //
            btnEstoque.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEstoque.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEstoque.Depth = 0;
            btnEstoque.HighEmphasis = true;
            btnEstoque.Icon = null;
            btnEstoque.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnEstoque.Location = new Point(21, 230);
            btnEstoque.Margin = new Padding(5, 8, 5, 8);
            btnEstoque.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnEstoque.Name = "btnEstoque";
            btnEstoque.NoAccentTextColor = Color.Empty;
            btnEstoque.Size = new Size(220, 45);
            btnEstoque.TabIndex = 5;
            btnEstoque.Text = "Devolver ao estoque";
            btnEstoque.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnEstoque.UseAccentColor = false;
            btnEstoque.UseVisualStyleBackColor = true;
            //
            // CadastroEquipamento
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroEquipamento";
            Padding = new Padding(3, 78, 3, 5);
            Text = "CadastroEquipamento";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboTipo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtModelo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroSerie;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtMac;
        private ReaLTaiizor.Controls.MaterialComboBox cboContrato;
        private ReaLTaiizor.Controls.MaterialButton btnEstoque;
    }
}
