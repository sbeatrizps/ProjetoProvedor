using ProvedorApp.Base;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroEquipamento : CadastroBase
    {
        private readonly IBaseService<Equipamento> _equipamentoService;
        private readonly IBaseService<Contrato> _contratoService;
        private List<EquipamentoViewModel> _equipamentos = new();
        private List<ContratoViewModel> _contratos = new();

        public CadastroEquipamento(IBaseService<Equipamento> equipamentoService, IBaseService<Contrato> contratoService)
        {
            _equipamentoService = equipamentoService;
            _contratoService = contratoService;
            InitializeComponent();
            btnEstoque.Click += btnEstoque_Click;
            CarregaComboContrato();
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

        private void btnEstoque_Click(object? sender, EventArgs e)
        {
            cboContrato.SelectedIndex = -1;
            cboContrato.SelectedIndex = -1;
        }

        private bool NumeroSerieJaExiste(string numeroSerie, int idAtual)
        {
            return _equipamentoService.ReadAll<EquipamentoViewModel>()
                .Any(e => string.Equals(e.NumeroSerie, numeroSerie, StringComparison.OrdinalIgnoreCase) && e.Id != idAtual);
        }

        private void PreencheObjeto(Equipamento equipamento)
        {
            equipamento.Tipo = cboTipo.SelectedItem?.ToString() ?? string.Empty;
            equipamento.Modelo = txtModelo.Text.Trim();
            equipamento.NumeroSerie = txtNumeroSerie.Text.Trim();
            equipamento.Mac = txtMac.Text.Trim();
            equipamento.Contrato = cboContrato.SelectedValue is null
                ? null
                : _contratoService.ReadById<Contrato>(Convert.ToInt32(cboContrato.SelectedValue));
        }

        private void PreencheTela(Equipamento equipamento)
        {
            cboTipo.SelectedItem = equipamento.Tipo;
            txtModelo.Text = equipamento.Modelo;
            txtNumeroSerie.Text = equipamento.NumeroSerie;
            txtMac.Text = equipamento.Mac;
            if (equipamento.Contrato is not null)
                cboContrato.SelectedValue = equipamento.Contrato.Id;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            CarregaComboContrato();
        }

        protected override void Salvar()
        {
            try
            {
                var idAtual = IsEditMode ? Convert.ToInt32(txtId.Text) : 0;
                if (!string.IsNullOrWhiteSpace(txtNumeroSerie.Text) && NumeroSerieJaExiste(txtNumeroSerie.Text.Trim(), idAtual))
                {
                    Aviso("Já existe um equipamento com este número de série!");
                    txtNumeroSerie.Focus();
                    return;
                }

                if (IsEditMode)
                {
                    var equipamento = _equipamentoService.ReadById<Equipamento>(idAtual);
                    PreencheObjeto(equipamento);
                    _equipamentoService.Update<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
                }
                else
                {
                    var equipamento = new Equipamento();
                    PreencheObjeto(equipamento);
                    _equipamentoService.Create<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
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
                _equipamentoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _equipamentos = _equipamentoService.ReadAll<EquipamentoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _equipamentos;
            AjustaGrid(nameof(EquipamentoViewModel.Situacao), nameof(EquipamentoViewModel.ContratoId));
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var equipamento = _equipamentoService.ReadById<Equipamento>(id);

            txtId.Text = equipamento.Id.ToString();
            PreencheTela(equipamento);
        }
    }
}
