using ProvedorApp.Base;
using ProvedorApp.Models;
using ProvedorDomain;
using ProvedorService.Base;
using ProvedorService.Validators;

namespace ProvedorApp.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<Contrato> _contratoService;
        private List<ClienteViewModel> _clientes = new();

        public CadastroCliente(IBaseService<Cliente> clienteService, IBaseService<Contrato> contratoService)
        {
            _clienteService = clienteService;
            _contratoService = contratoService;
            InitializeComponent();
            txtDataCadastro.Enabled = false; 
            txtDataCadastro.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private static string SomenteDigitos(string valor)
        {
            return new string(valor.Where(char.IsDigit).ToArray());
        }

        private bool DocumentoJaExiste(string documento, int idAtual)
        {
            var digitos = SomenteDigitos(documento);
            return _clienteService.ReadAll<ClienteViewModel>()
                .Any(c => SomenteDigitos(c.Documento) == digitos && c.Id != idAtual);
        }

        private void PreencheObjeto(Cliente cliente)
        {
            cliente.Nome = txtNome.Text.Trim();
            cliente.Documento = txtDocumento.Text.Trim();
            cliente.Email = txtEmail.Text.Trim();
            cliente.Telefone = txtTelefone.Text.Trim();
            if (!IsEditMode)
                cliente.DataCadastro = DateTime.Now; 
        }

        private void PreencheTela(Cliente cliente)
        {
            txtNome.Text = cliente.Nome;
            txtDocumento.Text = cliente.Documento;
            txtEmail.Text = cliente.Email;
            txtTelefone.Text = cliente.Telefone;
            txtDataCadastro.Text = cliente.DataCadastro.ToString("dd/MM/yyyy HH:mm");
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            txtDataCadastro.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        protected override void Salvar()
        {
            try
            {
                var idAtual = IsEditMode ? Convert.ToInt32(txtId.Text) : 0;
                if (!string.IsNullOrWhiteSpace(txtDocumento.Text) && DocumentoJaExiste(txtDocumento.Text, idAtual))
                {
                    Aviso("Já existe um cliente cadastrado com este CPF/CNPJ!");
                    txtDocumento.Focus();
                    return;
                }

                if (IsEditMode)
                {
                    var cliente = _clienteService.ReadById<Cliente>(idAtual);
                    PreencheObjeto(cliente);
                    _clienteService.Update<Cliente, Cliente, ClienteValidator>(cliente);
                }
                else
                {
                    var cliente = new Cliente();
                    PreencheObjeto(cliente);
                    _clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);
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
                if (_contratoService.ReadAll<ContratoViewModel>().Any(c => c.ClienteId == id))
                {
                    Aviso("Este cliente possui contratos e não pode ser excluído.\nCancele ou exclua os contratos primeiro.");
                    return;
                }
                _clienteService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().ToList();
            dataGridViewConsulta.DataSource = _clientes;
            AjustaGrid(nameof(ClienteViewModel.Nome));
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var cliente = _clienteService.ReadById<Cliente>(id);

            txtId.Text = cliente.Id.ToString();
            PreencheTela(cliente);
        }
    }
}
