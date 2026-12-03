using System.ComponentModel;
using ProvedorApp.Base;
using ProvedorApp.Infra;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroFatura : CadastroBase
    {
        private readonly IBaseService<Fatura> _faturaService;
        private readonly IBaseService<Contrato> _contratoService;
        private readonly CampoMoeda _valorItem;
        private List<FaturaViewModel> _faturas = new();
        private List<ContratoViewModel> _contratos = new();
        private List<FaturaItem> _itens = new();

        public CadastroFatura(IBaseService<Fatura> faturaService, IBaseService<Contrato> contratoService)
        {
            _faturaService = faturaService;
            _contratoService = contratoService;
            InitializeComponent();

            txtValorTotal.Enabled = false; 
            txtValorTotal.TextAlign = HorizontalAlignment.Right;
            _valorItem = new CampoMoeda(txtValorItem);

            ConfiguraGrid();
            btnAdicionar.Click += btnAdicionar_Click;
            btnRemover.Click += btnRemover_Click;
            cboContrato.SelectedIndexChanged += (s, e) => SugereVencimento();
            dtpCompetencia.ValueChanged += (s, e) => SugereVencimento();
            cboDescricao.SelectedIndexChanged += cboDescricao_SelectedIndexChanged;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;

            CarregaComboContrato();
            NovaFatura();
        }

        #region Configuração
        private void ConfiguraGrid()
        {
            dataGridViewItens.AutoGenerateColumns = false;
            dataGridViewItens.AllowUserToAddRows = false;
            dataGridViewItens.AllowUserToDeleteRows = false;
            dataGridViewItens.ReadOnly = true;
            dataGridViewItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewItens.MultiSelect = false;
            dataGridViewItens.Columns.Clear();

            dataGridViewItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FaturaItem.Descricao),
                HeaderText = "Descrição",
                Name = nameof(FaturaItem.Descricao),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridViewItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FaturaItem.Valor),
                HeaderText = "Valor",
                Name = nameof(FaturaItem.Valor),
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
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

        private void NovaFatura()
        {
            _itens = new List<FaturaItem>();
            AtualizaGrid();
            AtualizaValorTotal();
            _valorItem.Limpar();
            dtpCompetencia.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            cboStatus.SelectedItem = "Aberta";
            dtpPagamento.Checked = false;
        }
        #endregion

        #region Eventos
        private void SugereVencimento()
        {
            if (IsEditMode || cboContrato.SelectedItem is not ContratoViewModel contrato)
                return;

            var competencia = dtpCompetencia.Value;
            dtpVencimento.Value = new DateTime(competencia.Year, competencia.Month, contrato.DiaVencimento);
        }

        private void cboDescricao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboDescricao.SelectedItem?.ToString() == "Mensalidade" &&
                cboContrato.SelectedItem is ContratoViewModel contrato)
            {
                _valorItem.Valor = contrato.ValorMensal;
            }
        }

        private void cboStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboStatus.SelectedItem?.ToString() == "Paga")
            {
                if (!dtpPagamento.Checked)
                {
                    dtpPagamento.Value = DateTime.Today;
                    dtpPagamento.Checked = true;
                }
            }
            else
            {
                dtpPagamento.Checked = false;
            }
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            var descricao = cboDescricao.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(descricao))
            {
                Aviso("Selecione a descrição do item.");
                return;
            }
            if (_valorItem.Valor <= 0)
            {
                Aviso("Informe o valor do item.");
                return;
            }

            var valor = descricao == "Desconto" ? -_valorItem.Valor : _valorItem.Valor;
            _itens.Add(new FaturaItem { Descricao = descricao, Valor = valor });

            AtualizaGrid();
            AtualizaValorTotal();
            cboDescricao.SelectedIndex = -1;
            cboDescricao.SelectedIndex = -1;
            _valorItem.Limpar();
        }

        private void btnRemover_Click(object? sender, EventArgs e)
        {
            if (dataGridViewItens.SelectedRows.Count == 0)
            {
                Aviso("Selecione um item para remover.");
                return;
            }

            if (dataGridViewItens.SelectedRows[0].DataBoundItem is FaturaItem item)
                _itens.Remove(item);

            AtualizaGrid();
            AtualizaValorTotal();
        }
        #endregion

        #region Itens
        private void AtualizaGrid()
        {
            dataGridViewItens.EndEdit();
            dataGridViewItens.CurrentCell = null;
            dataGridViewItens.DataSource = null;

            if (_itens.Count > 0)
                dataGridViewItens.DataSource = new BindingList<FaturaItem>(_itens);
        }

        private void AtualizaValorTotal()
        {
            txtValorTotal.Text = _itens.Sum(i => i.Valor).ToString("N2");
        }
        #endregion

        #region CRUD
        private bool CompetenciaJaFaturada(int contratoId, DateTime competencia, int idAtual)
        {
            return _faturaService.ReadAll<FaturaViewModel>().Any(f =>
                f.ContratoId == contratoId &&
                f.Competencia.Year == competencia.Year &&
                f.Competencia.Month == competencia.Month &&
                f.Status != "Cancelada" &&
                f.Id != idAtual);
        }

        private void PreencheObjeto(Fatura fatura)
        {
            fatura.Contrato = cboContrato.SelectedValue is null ? null! : _contratoService.ReadById<Contrato>(Convert.ToInt32(cboContrato.SelectedValue));
            fatura.Competencia = new DateTime(dtpCompetencia.Value.Year, dtpCompetencia.Value.Month, 1);
            fatura.DataVencimento = dtpVencimento.Value.Date;
            fatura.DataPagamento = dtpPagamento.Checked ? dtpPagamento.Value.Date : null;
            fatura.FormaPagamento = cboFormaPagamento.SelectedItem?.ToString() ?? string.Empty;
            fatura.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;

            fatura.Itens ??= new List<FaturaItem>();
            fatura.Itens.Clear();
            fatura.Itens.AddRange(_itens);
            fatura.ValorTotal = _itens.Sum(i => i.Valor);
        }

        private void PreencheTela(Fatura fatura)
        {
            cboContrato.SelectedValue = fatura.Contrato.Id;
            dtpCompetencia.Value = fatura.Competencia;
            dtpVencimento.Value = fatura.DataVencimento;
            cboFormaPagamento.SelectedItem = fatura.FormaPagamento;
            cboStatus.SelectedItem = fatura.Status;

            if (fatura.DataPagamento.HasValue)
            {
                dtpPagamento.Value = fatura.DataPagamento.Value;
                dtpPagamento.Checked = true;
            }
            else
            {
                dtpPagamento.Checked = false;
            }

            _itens = fatura.Itens?.ToList() ?? new List<FaturaItem>();
            AtualizaGrid();
            AtualizaValorTotal();
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            CarregaComboContrato();
            NovaFatura();
        }

        protected override void Salvar()
        {
            try
            {
                var idAtual = IsEditMode ? Convert.ToInt32(txtId.Text) : 0;
                if (cboContrato.SelectedValue is not null &&
                    cboStatus.SelectedItem?.ToString() != "Cancelada" &&
                    CompetenciaJaFaturada(Convert.ToInt32(cboContrato.SelectedValue), dtpCompetencia.Value, idAtual))
                {
                    Aviso($"Este contrato já tem uma fatura para a competência {dtpCompetencia.Value:MM/yyyy}!");
                    return;
                }

                if (IsEditMode)
                {
                    var fatura = _faturaService.ReadById<Fatura>(idAtual);
                    PreencheObjeto(fatura);
                    _faturaService.Update<Fatura, Fatura, FaturaValidator>(fatura);
                }
                else
                {
                    var fatura = new Fatura();
                    PreencheObjeto(fatura);
                    _faturaService.Create<Fatura, Fatura, FaturaValidator>(fatura);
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
                _faturaService.Delete(id); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _faturas = _faturaService.ReadAll<FaturaViewModel>()
                .OrderByDescending(f => f.Competencia).ToList();
            dataGridViewConsulta.DataSource = _faturas;
            AjustaGrid(nameof(FaturaViewModel.Cliente), nameof(FaturaViewModel.ContratoId));

            var colunaCompetencia = dataGridViewConsulta.Columns[nameof(FaturaViewModel.Competencia)];
            if (colunaCompetencia is not null)
                colunaCompetencia.DefaultCellStyle.Format = "MM/yyyy";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var fatura = _faturaService.ReadById<Fatura>(id);

            txtId.Text = fatura.Id.ToString();
            PreencheTela(fatura);
        }
        #endregion
    }
}
