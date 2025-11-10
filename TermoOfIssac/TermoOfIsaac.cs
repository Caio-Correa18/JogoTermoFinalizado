using TermoLib;
namespace TermoOfIssac
{
    public partial class TermoOfIsaac : Form
    {

        public Termo termo;
        int coluna = 1;

        public TermoOfIsaac()
        {
            InitializeComponent();
            termo = new Termo();
        }

        private void Teclado(object sender, EventArgs e)
        {
            if (coluna > 5) return;


            var button = sender as Control;
            if (button == null) return; // Segurança

            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";


            var buttonTabuleiro = RetornaBotao(nomeButton);
            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = button.Text;
                coluna++;
            }


        }



        private Control RetornaBotao(string name)
        {
            var controls = Controls.Find(name, true);
            if (controls.Length > 0)
            {
                return controls[0];
            }
            return null;
        }


        private void AtualizaTabuleiro()
        {
            for (int col = 1; col <= 5; col++)
            {
                var letra = termo.tabuleiro[termo.palavraAtual - 2][col - 1];
                var nomeBotaoTab = $"btn{termo.palavraAtual - 1}{col}";
                var botaoTab = RetornaBotao(nomeBotaoTab);
                var nomeBotaoKey = $"btnTecla{letra.Caracter}";
                var botaoKey = RetornaBotao(nomeBotaoKey);

                if (letra.Cor == 'A')
                {
                    botaoTab.BackColor = Color.Yellow;
                    botaoKey.BackColor = Color.Yellow;

                }
                else if (letra.Cor == 'V')
                {
                    botaoTab.BackColor = Color.Green;
                    botaoKey.BackColor = Color.Green;

                }
                else
                {
                    botaoTab.BackColor = Color.Gray;
                    botaoKey.BackColor = Color.Gray;
                }



            }
        }

        private void TermoOfIsaac_Load_1(object sender, EventArgs e)
        {
            gbTabuleiroIssac.BackColor = Color.Transparent;
        }



        private void btnEnter_Click_1(object sender, EventArgs e)
        {
            int checaPalavraValido;
            var palavra = string.Empty;
            for (int i = 1; i <= 5; i++)
            {
                var nomeBotao = $"btn{termo.palavraAtual}{i}";
                var botao = RetornaBotao(nomeBotao);
                palavra += botao.Text;
            }


            checaPalavraValido = termo.ChecaPalavra(palavra);
            if (checaPalavraValido == 1)
            {
                AtualizaTabuleiro();
                if (termo.jogoFinalizado)
                {
                    MessageBox.Show("Parabens, palavra correta",
                        "Jogo termo", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }

                coluna = 1;
            }

        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            if (coluna <= 1) return;
            coluna--;
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            var buttonTabuleiro = RetornaBotao(nomeButton);
            buttonTabuleiro.Text = "";
        }
    }
}
