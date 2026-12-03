using ReaLTaiizor.Controls;

namespace ProvedorApp.Infra
{
    public class CampoMoeda
    {
        private readonly MaterialTextBoxEdit _campo;
        private readonly long _maximoCentavos;
        private long _centavos;

        public CampoMoeda(MaterialTextBoxEdit campo, decimal valorMaximo = 99999.99m)
        {
            _campo = campo;
            _maximoCentavos = (long)(valorMaximo * 100);
            _campo.ShortcutsEnabled = false;
            _campo.TextAlign = HorizontalAlignment.Right;
            _campo.KeyPress += Campo_KeyPress;
            _campo.KeyDown += Campo_KeyDown;
            Limpar();
        }

        public decimal Valor
        {
            get => _centavos / 100m;
            set => Atualiza((long)Math.Round(Math.Abs(value) * 100));
        }

        public void Limpar() => Atualiza(0);

        private void Atualiza(long centavos)
        {
            _centavos = centavos;
            _campo.Text = (centavos / 100m).ToString("N2"); 
            _campo.SelectionStart = _campo.Text.Length; 
        }

        private void Campo_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                var novo = _centavos * 10 + (e.KeyChar - '0');
                if (novo <= _maximoCentavos)
                    Atualiza(novo);
            }
            else if (e.KeyChar == (char)Keys.Back)
            {
                Atualiza(_centavos / 10);
            }
            e.Handled = true; 
        }

        private void Campo_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                Atualiza(0);
                e.SuppressKeyPress = true;
            }
        }
    }
}
