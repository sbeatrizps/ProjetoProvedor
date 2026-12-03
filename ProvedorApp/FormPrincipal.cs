using ProvedorApp.Cadastros;
using ProvedorApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace ProvedorApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }
        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }
        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider!.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void planoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroPlano>();
        }

        private void contratoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroContrato>();
        }

        private void equipamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEquipamento>();
        }

        private void faturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFatura>();
        }

        private void chamadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroChamado>();
        }
    }
}
