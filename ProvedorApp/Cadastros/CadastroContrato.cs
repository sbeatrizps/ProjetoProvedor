using ProvedorApp.Base;
using ProvedorApp.Infra;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroContrato : CadastroBase
    {
        private readonly IBaseService<Contrato> _contratoService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<Plano> _planoService;
        private readonly IBaseService<Fatura> _faturaService;
        private readonly IBaseService<Chamado> _chamadoService;
        private readonly CampoMoeda _valorMensal;
        private List<ContratoViewModel> _contratos = new();
        private List<ClienteViewModel> _clientes = new();
        private List<PlanoViewModel> _planos = new();

        public CadastroContrato(
            IBaseService<Contrato> contratoService,
            IBaseService<Cliente> clienteService,
            IBaseService<Plano> planoService,
            IBaseService<Fatura> faturaService,
            IBaseService<Chamado> chamadoService)
        {
            _contratoService = contratoService;
            _clienteService = clienteService;
            _planoService = planoService;
            _faturaService = faturaService;
            _chamadoService = chamadoService;
            InitializeComponent();
            _valorMensal = new CampoMoeda(txtValorMensal);
            cboPlano.SelectedIndexChanged += cboPlano_SelectedIndexChanged;
            CarregaCombos();
            cboStatus.SelectedItem = "Ativo";
        }

        private void CarregaCombos()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().OrderBy(c => c.Nome).ToList();
            cboCliente.DisplayMember = nameof(ClienteViewModel.Nome);
            cboCliente.ValueMember = nameof(ClienteViewModel.Id);
            cboCliente.DataSource = null;
            cboCliente.DataSource = _clientes;
            cboCliente.SelectedIndex = -1;

            _planos = _planoService.ReadAll<PlanoViewModel>().Where(p => p.Ativo).OrderBy(p => p.Nome).ToList();
            CarregaComboPlano();
        }

        private void CarregaComboPlano()
        {
            cboPlano.DisplayMember = nameof(PlanoViewModel.Nome);
            cboPlano.ValueMember = nameof(PlanoViewModel.Id);
            cboPlano.DataSource = null;
            cboPlano.DataSource = _planos;
            cboPlano.SelectedIndex = -1;
        }

        private void cboPlano_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!IsEditMode && cboPlano.SelectedItem is PlanoViewModel plano)
                _valorMensal.Valor = plano.Valor;
        }

        private void PreencheObjeto(Contrato contrato)
        {
            contrato.Cliente = cboCliente.SelectedValue is null ? null! : _clienteService.ReadById<Cliente>(Convert.ToInt32(cboCliente.SelectedValue));
            contrato.Plano = cboPlano.SelectedValue is null ? null! : _planoService.ReadById<Plano>(Convert.ToInt32(cboPlano.SelectedValue));
            contrato.ValorMensal = _valorMensal.Valor;
            contrato.EnderecoInstalacao = txtEndereco.Text.Trim();
            contrato.DataInicio = dtpDataInicio.Value.Date;
            contrato.DiaVencimento = (int)nudDiaVencimento.Value;
            contrato.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
        }

        private void PreencheTela(Contrato contrato)
        {
            cboCliente.SelectedValue = contrato.Cliente.Id;

            if (!_planos.Any(p => p.Id == contrato.Plano.Id))
            {
                _planos.Add(_planoService.ReadById<PlanoViewModel>(contrato.Plano.Id));
                CarregaComboPlano();
            }
            cboPlano.SelectedValue = contrato.Plano.Id;

            _valorMensal.Valor = contrato.ValorMensal;
            txtEndereco.Text = contrato.EnderecoInstalacao;
            dtpDataInicio.Value = contrato.DataInicio;
            nudDiaVencimento.Value = contrato.DiaVencimento;
            cboStatus.SelectedItem = contrato.Status;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            CarregaCombos();
            _valorMensal.Limpar();
            nudDiaVencimento.Value = 10;
            cboStatus.SelectedItem = "Ativo";
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var contrato = _contratoService.ReadById<Contrato>(id);
                    PreencheObjeto(contrato);
                    _contratoService.Update<Contrato, Contrato, ContratoValidator>(contrato);
                }
                else
                {
                    var contrato = new Contrato();
                    PreencheObjeto(contrato);
                    _contratoService.Create<Contrato, Contrato, ContratoValidator>(contrato);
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
                var temFaturas = _faturaService.ReadAll<FaturaViewModel>().Any(f => f.ContratoId == id);
                var temChamados = _chamadoService.ReadAll<ChamadoViewModel>().Any(c => c.ContratoId == id);
                if (temFaturas || temChamados)
                {
                    Aviso("Este contrato possui faturas ou chamados e não pode ser excluído.\nAltere o status para \"Cancelado\".");
                    return;
                }
                _contratoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _contratos = _contratoService.ReadAll<ContratoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _contratos;
            AjustaGrid(nameof(ContratoViewModel.EnderecoInstalacao),
                nameof(ContratoViewModel.ClienteId), nameof(ContratoViewModel.PlanoId), nameof(ContratoViewModel.Descricao));
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var contrato = _contratoService.ReadById<Contrato>(id);

            txtId.Text = contrato.Id.ToString();
            PreencheTela(contrato);
        }
    }
}
