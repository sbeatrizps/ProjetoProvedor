namespace ProvedorApp
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            planoToolStripMenuItem = new ToolStripMenuItem();
            contratoToolStripMenuItem = new ToolStripMenuItem();
            equipamentoToolStripMenuItem = new ToolStripMenuItem();
            financeiroToolStripMenuItem = new ToolStripMenuItem();
            faturaToolStripMenuItem = new ToolStripMenuItem();
            atendimentoToolStripMenuItem = new ToolStripMenuItem();
            chamadoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, financeiroToolStripMenuItem, atendimentoToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(534, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            //
            // cadastrosToolStripMenuItem
            //
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clienteToolStripMenuItem, planoToolStripMenuItem, contratoToolStripMenuItem, equipamentoToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            //
            // clienteToolStripMenuItem
            //
            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(144, 22);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;
            //
            // planoToolStripMenuItem
            //
            planoToolStripMenuItem.Name = "planoToolStripMenuItem";
            planoToolStripMenuItem.Size = new Size(144, 22);
            planoToolStripMenuItem.Text = "Plano";
            planoToolStripMenuItem.Click += planoToolStripMenuItem_Click;
            //
            // contratoToolStripMenuItem
            //
            contratoToolStripMenuItem.Name = "contratoToolStripMenuItem";
            contratoToolStripMenuItem.Size = new Size(144, 22);
            contratoToolStripMenuItem.Text = "Contrato";
            contratoToolStripMenuItem.Click += contratoToolStripMenuItem_Click;
            //
            // equipamentoToolStripMenuItem
            //
            equipamentoToolStripMenuItem.Name = "equipamentoToolStripMenuItem";
            equipamentoToolStripMenuItem.Size = new Size(144, 22);
            equipamentoToolStripMenuItem.Text = "Equipamento";
            equipamentoToolStripMenuItem.Click += equipamentoToolStripMenuItem_Click;
            //
            // financeiroToolStripMenuItem
            //
            financeiroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { faturaToolStripMenuItem });
            financeiroToolStripMenuItem.Name = "financeiroToolStripMenuItem";
            financeiroToolStripMenuItem.Size = new Size(74, 20);
            financeiroToolStripMenuItem.Text = "Financeiro";
            //
            // faturaToolStripMenuItem
            //
            faturaToolStripMenuItem.Name = "faturaToolStripMenuItem";
            faturaToolStripMenuItem.Size = new Size(144, 22);
            faturaToolStripMenuItem.Text = "Fatura";
            faturaToolStripMenuItem.Click += faturaToolStripMenuItem_Click;
            //
            // atendimentoToolStripMenuItem
            //
            atendimentoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { chamadoToolStripMenuItem });
            atendimentoToolStripMenuItem.Name = "atendimentoToolStripMenuItem";
            atendimentoToolStripMenuItem.Size = new Size(87, 20);
            atendimentoToolStripMenuItem.Text = "Atendimento";
            //
            // chamadoToolStripMenuItem
            //
            chamadoToolStripMenuItem.Name = "chamadoToolStripMenuItem";
            chamadoToolStripMenuItem.Size = new Size(144, 22);
            chamadoToolStripMenuItem.Text = "Chamado";
            chamadoToolStripMenuItem.Click += chamadoToolStripMenuItem_Click;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 356);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Sistema de Gerenciamento de Provedor";
            WindowState = FormWindowState.Maximized;
            FormClosing += FormPrincipal_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem clienteToolStripMenuItem;
        private ToolStripMenuItem planoToolStripMenuItem;
        private ToolStripMenuItem contratoToolStripMenuItem;
        private ToolStripMenuItem equipamentoToolStripMenuItem;
        private ToolStripMenuItem financeiroToolStripMenuItem;
        private ToolStripMenuItem faturaToolStripMenuItem;
        private ToolStripMenuItem atendimentoToolStripMenuItem;
        private ToolStripMenuItem chamadoToolStripMenuItem;
    }
}
