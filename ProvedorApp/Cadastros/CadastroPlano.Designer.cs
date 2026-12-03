namespace ProvedorApp.Cadastros
{
    partial class CadastroPlano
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblDownload = new ReaLTaiizor.Controls.MaterialLabel();
            nudDownload = new NumericUpDown();
            lblUpload = new ReaLTaiizor.Controls.MaterialLabel();
            nudUpload = new NumericUpDown();
            txtValor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboTecnologia = new ReaLTaiizor.Controls.MaterialComboBox();
            chkAtivo = new ReaLTaiizor.Controls.MaterialCheckBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDownload).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUpload).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(lblDownload);
            tabPageCadastro.Controls.Add(nudDownload);
            tabPageCadastro.Controls.Add(lblUpload);
            tabPageCadastro.Controls.Add(nudUpload);
            tabPageCadastro.Controls.Add(txtValor);
            tabPageCadastro.Controls.Add(cboTecnologia);
            tabPageCadastro.Controls.Add(chkAtivo);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(639, 595);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDownload, 0);
            tabPageCadastro.Controls.SetChildIndex(nudDownload, 0);
            tabPageCadastro.Controls.SetChildIndex(lblUpload, 0);
            tabPageCadastro.Controls.SetChildIndex(nudUpload, 0);
            tabPageCadastro.Controls.SetChildIndex(txtValor, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTecnologia, 0);
            tabPageCadastro.Controls.SetChildIndex(chkAtivo, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(647, 628);
            //
            // txtNome
            //
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(116, 21);
            txtNome.Margin = new Padding(3, 4, 3, 4);
            txtNome.MaxLength = 50;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(504, 60);
            txtNome.TabIndex = 0;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            //
            // lblDownload
            //
            lblDownload.AutoSize = true;
            lblDownload.Depth = 0;
            lblDownload.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDownload.Location = new Point(21, 93);
            lblDownload.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDownload.Name = "lblDownload";
            lblDownload.Size = new Size(100, 24);
            lblDownload.TabIndex = 10;
            lblDownload.Text = "Download (Mbps)";
            //
            // nudDownload
            //
            nudDownload.Font = new Font("Segoe UI", 12F);
            nudDownload.Location = new Point(21, 121);
            nudDownload.Margin = new Padding(3, 4, 3, 4);
            nudDownload.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudDownload.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDownload.Name = "nudDownload";
            nudDownload.Size = new Size(180, 34);
            nudDownload.TabIndex = 1;
            nudDownload.TextAlign = HorizontalAlignment.Center;
            nudDownload.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblUpload
            //
            lblUpload.AutoSize = true;
            lblUpload.Depth = 0;
            lblUpload.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblUpload.Location = new Point(220, 93);
            lblUpload.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblUpload.Name = "lblUpload";
            lblUpload.Size = new Size(100, 24);
            lblUpload.TabIndex = 11;
            lblUpload.Text = "Upload (Mbps)";
            //
            // nudUpload
            //
            nudUpload.Font = new Font("Segoe UI", 12F);
            nudUpload.Location = new Point(220, 121);
            nudUpload.Margin = new Padding(3, 4, 3, 4);
            nudUpload.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudUpload.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudUpload.Name = "nudUpload";
            nudUpload.Size = new Size(180, 34);
            nudUpload.TabIndex = 2;
            nudUpload.TextAlign = HorizontalAlignment.Center;
            nudUpload.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // txtValor
            //
            txtValor.AnimateReadOnly = false;
            txtValor.AutoCompleteMode = AutoCompleteMode.None;
            txtValor.AutoCompleteSource = AutoCompleteSource.None;
            txtValor.BackgroundImageLayout = ImageLayout.None;
            txtValor.CharacterCasing = CharacterCasing.Normal;
            txtValor.Depth = 0;
            txtValor.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValor.HideSelection = true;
            txtValor.Hint = "Mensalidade (R$)";
            txtValor.LeadingIcon = null;
            txtValor.Location = new Point(21, 175);
            txtValor.Margin = new Padding(3, 4, 3, 4);
            txtValor.MaxLength = 32767;
            txtValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValor.Name = "txtValor";
            txtValor.PasswordChar = '\0';
            txtValor.PrefixSuffixText = null;
            txtValor.ReadOnly = false;
            txtValor.RightToLeft = RightToLeft.No;
            txtValor.SelectedText = "";
            txtValor.SelectionLength = 0;
            txtValor.SelectionStart = 0;
            txtValor.ShortcutsEnabled = true;
            txtValor.Size = new Size(200, 60);
            txtValor.TabIndex = 3;
            txtValor.TabStop = false;
            txtValor.TextAlign = HorizontalAlignment.Left;
            txtValor.TrailingIcon = null;
            txtValor.UseSystemPasswordChar = false;
            //
            // cboTecnologia
            //
            cboTecnologia.AutoResize = false;
            cboTecnologia.BackColor = Color.FromArgb(255, 255, 255);
            cboTecnologia.Depth = 0;
            cboTecnologia.DrawMode = DrawMode.OwnerDrawVariable;
            cboTecnologia.DropDownHeight = 218;
            cboTecnologia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTecnologia.DropDownWidth = 121;
            cboTecnologia.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboTecnologia.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboTecnologia.FormattingEnabled = true;
            cboTecnologia.Hint = "Tecnologia";
            cboTecnologia.IntegralHeight = false;
            cboTecnologia.ItemHeight = 54;
            cboTecnologia.Items.AddRange(new object[] { "Fibra", "Rádio" });
            cboTecnologia.Location = new Point(240, 175);
            cboTecnologia.Margin = new Padding(3, 4, 3, 4);
            cboTecnologia.MaxDropDownItems = 4;
            cboTecnologia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboTecnologia.Name = "cboTecnologia";
            cboTecnologia.Size = new Size(200, 60);
            cboTecnologia.StartIndex = 0;
            cboTecnologia.TabIndex = 4;
            //
            // chkAtivo
            //
            chkAtivo.AutoSize = true;
            chkAtivo.Depth = 0;
            chkAtivo.Location = new Point(460, 185);
            chkAtivo.Margin = new Padding(0);
            chkAtivo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(100, 37);
            chkAtivo.TabIndex = 5;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            //
            // CadastroPlano
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroPlano";
            Padding = new Padding(3, 78, 3, 5);
            Text = "CadastroPlano";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDownload).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUpload).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialLabel lblDownload;
        private NumericUpDown nudDownload;
        private ReaLTaiizor.Controls.MaterialLabel lblUpload;
        private NumericUpDown nudUpload;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValor;
        private ReaLTaiizor.Controls.MaterialComboBox cboTecnologia;
        private ReaLTaiizor.Controls.MaterialCheckBox chkAtivo;
    }
}
