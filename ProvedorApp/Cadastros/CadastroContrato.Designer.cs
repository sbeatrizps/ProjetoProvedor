namespace ProvedorApp.Cadastros
{
    partial class CadastroContrato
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
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            cboPlano = new ReaLTaiizor.Controls.MaterialComboBox();
            txtValorMensal = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblDataInicio = new ReaLTaiizor.Controls.MaterialLabel();
            dtpDataInicio = new DateTimePicker();
            lblDiaVencimento = new ReaLTaiizor.Controls.MaterialLabel();
            nudDiaVencimento = new NumericUpDown();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiaVencimento).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Controls.Add(cboPlano);
            tabPageCadastro.Controls.Add(txtValorMensal);
            tabPageCadastro.Controls.Add(txtEndereco);
            tabPageCadastro.Controls.Add(lblDataInicio);
            tabPageCadastro.Controls.Add(dtpDataInicio);
            tabPageCadastro.Controls.Add(lblDiaVencimento);
            tabPageCadastro.Controls.Add(nudDiaVencimento);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(639, 595);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCliente, 0);
            tabPageCadastro.Controls.SetChildIndex(cboPlano, 0);
            tabPageCadastro.Controls.SetChildIndex(txtValorMensal, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEndereco, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDataInicio, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataInicio, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDiaVencimento, 0);
            tabPageCadastro.Controls.SetChildIndex(nudDiaVencimento, 0);
            tabPageCadastro.Controls.SetChildIndex(cboStatus, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(647, 628);
            //
            // cboCliente
            //
            cboCliente.AutoResize = false;
            cboCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboCliente.Depth = 0;
            cboCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboCliente.DropDownHeight = 218;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.DropDownWidth = 121;
            cboCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente";
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 54;
            cboCliente.Location = new Point(116, 21);
            cboCliente.Margin = new Padding(3, 4, 3, 4);
            cboCliente.MaxDropDownItems = 4;
            cboCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(504, 60);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 0;
            //
            // cboPlano
            //
            cboPlano.AutoResize = false;
            cboPlano.BackColor = Color.FromArgb(255, 255, 255);
            cboPlano.Depth = 0;
            cboPlano.DrawMode = DrawMode.OwnerDrawVariable;
            cboPlano.DropDownHeight = 218;
            cboPlano.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPlano.DropDownWidth = 121;
            cboPlano.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboPlano.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboPlano.FormattingEnabled = true;
            cboPlano.Hint = "Plano";
            cboPlano.IntegralHeight = false;
            cboPlano.ItemHeight = 54;
            cboPlano.Location = new Point(21, 89);
            cboPlano.Margin = new Padding(3, 4, 3, 4);
            cboPlano.MaxDropDownItems = 4;
            cboPlano.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboPlano.Name = "cboPlano";
            cboPlano.Size = new Size(390, 60);
            cboPlano.StartIndex = 0;
            cboPlano.TabIndex = 1;
            //
            // txtValorMensal
            //
            txtValorMensal.AnimateReadOnly = false;
            txtValorMensal.AutoCompleteMode = AutoCompleteMode.None;
            txtValorMensal.AutoCompleteSource = AutoCompleteSource.None;
            txtValorMensal.BackgroundImageLayout = ImageLayout.None;
            txtValorMensal.CharacterCasing = CharacterCasing.Normal;
            txtValorMensal.Depth = 0;
            txtValorMensal.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorMensal.HideSelection = true;
            txtValorMensal.Hint = "Valor Mensal (R$)";
            txtValorMensal.LeadingIcon = null;
            txtValorMensal.Location = new Point(420, 89);
            txtValorMensal.Margin = new Padding(3, 4, 3, 4);
            txtValorMensal.MaxLength = 32767;
            txtValorMensal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorMensal.Name = "txtValorMensal";
            txtValorMensal.PasswordChar = '\0';
            txtValorMensal.PrefixSuffixText = null;
            txtValorMensal.ReadOnly = false;
            txtValorMensal.RightToLeft = RightToLeft.No;
            txtValorMensal.SelectedText = "";
            txtValorMensal.SelectionLength = 0;
            txtValorMensal.SelectionStart = 0;
            txtValorMensal.ShortcutsEnabled = true;
            txtValorMensal.Size = new Size(200, 60);
            txtValorMensal.TabIndex = 2;
            txtValorMensal.TabStop = false;
            txtValorMensal.TextAlign = HorizontalAlignment.Left;
            txtValorMensal.TrailingIcon = null;
            txtValorMensal.UseSystemPasswordChar = false;
            //
            // txtEndereco
            //
            txtEndereco.AnimateReadOnly = false;
            txtEndereco.AutoCompleteMode = AutoCompleteMode.None;
            txtEndereco.AutoCompleteSource = AutoCompleteSource.None;
            txtEndereco.BackgroundImageLayout = ImageLayout.None;
            txtEndereco.CharacterCasing = CharacterCasing.Normal;
            txtEndereco.Depth = 0;
            txtEndereco.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEndereco.HideSelection = true;
            txtEndereco.Hint = "Endereço de Instalação";
            txtEndereco.LeadingIcon = null;
            txtEndereco.Location = new Point(21, 157);
            txtEndereco.Margin = new Padding(3, 4, 3, 4);
            txtEndereco.MaxLength = 200;
            txtEndereco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEndereco.Name = "txtEndereco";
            txtEndereco.PasswordChar = '\0';
            txtEndereco.PrefixSuffixText = null;
            txtEndereco.ReadOnly = false;
            txtEndereco.RightToLeft = RightToLeft.No;
            txtEndereco.SelectedText = "";
            txtEndereco.SelectionLength = 0;
            txtEndereco.SelectionStart = 0;
            txtEndereco.ShortcutsEnabled = true;
            txtEndereco.Size = new Size(599, 60);
            txtEndereco.TabIndex = 3;
            txtEndereco.TabStop = false;
            txtEndereco.TextAlign = HorizontalAlignment.Left;
            txtEndereco.TrailingIcon = null;
            txtEndereco.UseSystemPasswordChar = false;
            //
            // lblDataInicio
            //
            lblDataInicio.AutoSize = true;
            lblDataInicio.Depth = 0;
            lblDataInicio.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDataInicio.Location = new Point(21, 229);
            lblDataInicio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDataInicio.Name = "lblDataInicio";
            lblDataInicio.Size = new Size(100, 24);
            lblDataInicio.TabIndex = 10;
            lblDataInicio.Text = "Data de Início";
            //
            // dtpDataInicio
            //
            dtpDataInicio.Font = new Font("Segoe UI", 12F);
            dtpDataInicio.Format = DateTimePickerFormat.Short;
            dtpDataInicio.Location = new Point(21, 257);
            dtpDataInicio.Margin = new Padding(3, 4, 3, 4);
            dtpDataInicio.Name = "dtpDataInicio";
            dtpDataInicio.Size = new Size(170, 34);
            dtpDataInicio.TabIndex = 4;
            //
            // lblDiaVencimento
            //
            lblDiaVencimento.AutoSize = true;
            lblDiaVencimento.Depth = 0;
            lblDiaVencimento.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDiaVencimento.Location = new Point(210, 229);
            lblDiaVencimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDiaVencimento.Name = "lblDiaVencimento";
            lblDiaVencimento.Size = new Size(100, 24);
            lblDiaVencimento.TabIndex = 11;
            lblDiaVencimento.Text = "Dia Vencimento";
            //
            // nudDiaVencimento
            //
            nudDiaVencimento.Font = new Font("Segoe UI", 12F);
            nudDiaVencimento.Location = new Point(210, 257);
            nudDiaVencimento.Margin = new Padding(3, 4, 3, 4);
            nudDiaVencimento.Maximum = new decimal(new int[] { 28, 0, 0, 0 });
            nudDiaVencimento.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiaVencimento.Name = "nudDiaVencimento";
            nudDiaVencimento.Size = new Size(130, 34);
            nudDiaVencimento.TabIndex = 5;
            nudDiaVencimento.TextAlign = HorizontalAlignment.Center;
            nudDiaVencimento.Value = new decimal(new int[] { 10, 0, 0, 0 });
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
            cboStatus.Items.AddRange(new object[] { "Ativo", "Suspenso", "Cancelado" });
            cboStatus.Location = new Point(360, 229);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(260, 60);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 6;
            //
            // CadastroContrato
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroContrato";
            Padding = new Padding(3, 78, 3, 5);
            Text = "CadastroContrato";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDiaVencimento).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboCliente;
        private ReaLTaiizor.Controls.MaterialComboBox cboPlano;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorMensal;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEndereco;
        private ReaLTaiizor.Controls.MaterialLabel lblDataInicio;
        private DateTimePicker dtpDataInicio;
        private ReaLTaiizor.Controls.MaterialLabel lblDiaVencimento;
        private NumericUpDown nudDiaVencimento;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
    }
}
