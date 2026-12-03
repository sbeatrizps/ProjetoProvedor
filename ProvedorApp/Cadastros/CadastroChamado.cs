using ProvedorApp.Base;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroChamado : CadastroBase
    {
        private readonly IBaseService<Chamado> _chamadoService;
        private readonly IBaseService<Contrato> _contratoService;
        private List<ChamadoViewModel> _chamados = new();
        private List<ContratoViewModel> _contratos = new();
        private DateTime? _dataFechamento; 

        public CadastroChamado(IBaseService<Chamado> chamadoService, IBaseService<Contrato> contratoService)
        {
            _chamadoService = chamadoService;
            _contratoService = contratoService;
            InitializeComponent();
            txtDataAbertura.Enabled = false;   
            txtDataFechamento.Enabled = false;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
            CarregaComboContrato();
            NovoChamado();
        }

        private void CarregaComboContrato()
        {
            _contratos = _contratoService.ReadAll<ContratoViewModel>().OrderBy(c => c.ClienteNome).ToList();
            cboContrato.DisplayMember = nameof(ContratoViewModel.Descricao);
            cboContrato.ValueMember = nameof(ContratoViewModel.Id);
            cboContrato.DataSource = null;
            cboContrato.DataSource = _contratos;
            cboContrato.SelectedIndex = -1;
        }

        private bool StatusConcluido => string.Equals(cboStatus.SelectedItem?.ToString(), "Concluído", StringComparison.OrdinalIgnoreCase);

        private void cboStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtSolucao.Enabled = StatusConcluido;
            if (!StatusConcluido)
                txtSolucao.Clear();
        }

        private void NovoChamado()
        {
            _dataFechamento = null;
            cboStatus.SelectedItem = "Aberto";
            txtDataAbertura.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtDataFechamento.Clear();
            txtSolucao.Enabled = false;
        }

        private void PreencheObjeto(Chamado chamado)
        {
            chamado.Contrato = cboContrato.SelectedValue is null ? null! : _contratoService.ReadById<Contrato>(Convert.ToInt32(cboContrato.SelectedValue));
            chamado.Tipo = cboTipo.SelectedItem?.ToString() ?? string.Empty;
            chamado.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            chamado.Descricao = txtDescricao.Text.Trim();

            if (!IsEditMode)
                chamado.DataAbertura = DateTime.Now; 

            if (StatusConcluido)
            {
                chamado.DataFechamento = _dataFechamento ?? DateTime.Now;
                chamado.Solucao = txtSolucao.Text.Trim();
            }
            else
            {
                chamado.DataFechamento = null; 
                chamado.Solucao = null;
            }
        }

        private void PreencheTela(Chamado chamado)
        {
            cboContrato.SelectedValue = chamado.Contrato.Id;
            cboTipo.SelectedItem = chamado.Tipo;
            cboStatus.SelectedItem = chamado.Status;
            txtDescricao.Text = chamado.Descricao;
            txtSolucao.Text = chamado.Solucao ?? string.Empty;
            txtDataAbertura.Text = chamado.DataAbertura.ToString("dd/MM/yyyy HH:mm");
            _dataFechamento = chamado.DataFechamento;
            txtDataFechamento.Text = chamado.DataFechamento?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            CarregaComboContrato();
            NovoChamado();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var chamado = _chamadoService.ReadById<Chamado>(id);
                    PreencheObjeto(chamado);
                    _chamadoService.Update<Chamado, Chamado, ChamadoValidator>(chamado);
                }
                else
                {
                    var chamado = new Chamado();
                    PreencheObjeto(chamado);
                    _chamadoService.Create<Chamado, Chamado, ChamadoValidator>(chamado);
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
                _chamadoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _chamados = _chamadoService.ReadAll<ChamadoViewModel>().OrderByDescending(c => c.DataAbertura).ToList();
            dataGridViewConsulta.DataSource = _chamados;
            AjustaGrid(nameof(ChamadoViewModel.Cliente), nameof(ChamadoViewModel.ContratoId));
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var chamado = _chamadoService.ReadById<Chamado>(id);

            txtId.Text = chamado.Id.ToString();
            PreencheTela(chamado);
        }
    }
}
