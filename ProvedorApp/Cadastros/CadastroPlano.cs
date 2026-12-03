using ProvedorApp.Base;
using ProvedorApp.Infra;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroPlano : CadastroBase
    {
        private readonly IBaseService<Plano> _planoService;
        private readonly IBaseService<Contrato> _contratoService;
        private readonly CampoMoeda _valor;
        private List<PlanoViewModel> _planos = new();

        public CadastroPlano(IBaseService<Plano> planoService, IBaseService<Contrato> contratoService)
        {
            _planoService = planoService;
            _contratoService = contratoService;
            InitializeComponent();
            _valor = new CampoMoeda(txtValor);
            chkAtivo.Checked = true;       
        }

        private void PreencheObjeto(Plano plano)
        {
            plano.Nome = txtNome.Text.Trim();
            plano.VelocidadeDownload = (int)nudDownload.Value;
            plano.VelocidadeUpload = (int)nudUpload.Value;
            plano.Valor = _valor.Valor;
            plano.Tecnologia = cboTecnologia.SelectedItem?.ToString() ?? string.Empty;
            plano.Ativo = chkAtivo.Checked;
        }

        private void PreencheTela(Plano plano)
        {
            txtNome.Text = plano.Nome;
            nudDownload.Value = plano.VelocidadeDownload;
            nudUpload.Value = plano.VelocidadeUpload;
            _valor.Valor = plano.Valor;
            cboTecnologia.SelectedItem = plano.Tecnologia;
            chkAtivo.Checked = plano.Ativo;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            _valor.Limpar();
            chkAtivo.Checked = true;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var plano = _planoService.ReadById<Plano>(id);
                    PreencheObjeto(plano);
                    _planoService.Update<Plano, Plano, PlanoValidator>(plano);
                }
                else
                {
                    var plano = new Plano();
                    PreencheObjeto(plano);
                    _planoService.Create<Plano, Plano, PlanoValidator>(plano);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                if (_contratoService.ReadAll<ContratoViewModel>().Any(c => c.PlanoId == id))
                {
                    Aviso("Este plano está em uso em contratos e não pode ser excluído.\nDesmarque \"Ativo\" para deixar de oferecê-lo.");
                    return;
                }
                _planoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _planos = _planoService.ReadAll<PlanoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _planos;
            AjustaGrid(nameof(PlanoViewModel.Nome));
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var plano = _planoService.ReadById<Plano>(id);

            txtId.Text = plano.Id.ToString();
            PreencheTela(plano);
        }
    }
}
