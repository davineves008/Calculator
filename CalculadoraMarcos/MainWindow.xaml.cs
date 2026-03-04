using System;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalculadoraMarcos
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //variaveis;
        private int temaAtual = 0;
        private string operador = "";
        private double primeiroNumero = 0;
        private bool novoNumero = true;
        public MainWindow()
        {
            InitializeComponent();
        }

        //Metodo pra adicionar os numeros;
        private void AdicionarNumero(string numero)
        {
            if (novoNumero)
            {
                TbTela.Text = numero;
                novoNumero = false;
            }
            else
            {
                TbTela.Text += numero;
            }
        }
        private void BtnParenteses_Click(object sender, RoutedEventArgs e)
        {
            int abre = TbTela.Text.Count(c => c == '(');
            int fecha = TbTela.Text.Count(c => c == ')');

            if (abre == fecha)
                TbTela.Text += "(";
            else
                TbTela.Text += ")";
        }

        private void BtnPorcentagem_Click(object sender, RoutedEventArgs e)
        {
            TbTela.Text += "%";
        }

        private void BtnDivisao_Click(object sender, RoutedEventArgs e)
        {
            DefinirOperador("/");
        }

        private void BtnMultiplicacao_Click(object sender, RoutedEventArgs e)
        {
            DefinirOperador("*");
        }

        private void BtnUm_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("1");
        }

        private void BtnDois_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("2");
        }

        private void BtnTres_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("3");
        }

        private void BtnSubtracao_Click(object sender, RoutedEventArgs e)
        {
            DefinirOperador("-");
        }

        private void BtnQuatro_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("4");
        }

        private void BtnCinco_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("5");
        }

        private void BtnSeis_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("6");
        }

        private void BtnAdicao_Click(object sender, RoutedEventArgs e)
        {
            DefinirOperador("+");
        }

        private void BtnSete_Click_(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("7");
        }

        private void BtnOito_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("8");
        }

        private void BntNove_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("9");
        }

        private void BtnAC_Click(object sender, RoutedEventArgs e)
        {

            TbTela.Text = "";
            primeiroNumero = 0;
            operador = "";
            novoNumero = true;
        }


        private void BtnZero_Click(object sender, RoutedEventArgs e)
        {
            AdicionarNumero("0");
        }

        private void BtnVirgula_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(TbTela.Text))
            {
                TbTela.Text = "0,";
                return;
            }

            // Pega o último número digitado
            string[] partes = TbTela.Text.Split('+', '-', '*', '/', '(', ')');

            if (!partes.Last().Contains(","))
            {
                TbTela.Text += ",";
            }

        }

        private void BtnApagar_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TbTela.Text))
            {
                TbTela.Text = TbTela.Text.Remove(TbTela.Text.Length - 1);
            }
        }

        private void BtnIgual_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string expressao = TbTela.Text;

                // Corrige multiplicação
                expressao = expressao.Replace("X", "*");

                // Corrige porcentagem
                if (expressao.Contains("%"))
                {
                    expressao = expressao.Replace("%", "/100");
                }

                var resultado = new DataTable().Compute(expressao, null);

                TbTela.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expressão inválida");
            }
        }
        //Define o operador;
        private void DefinirOperador(string op)
        {

            if (string.IsNullOrEmpty(TbTela.Text))
                return;

            char ultimo = TbTela.Text.Last();

            // Impede dois operadores seguidos
            if ("+-*/".Contains(ultimo))
                return;

            TbTela.Text += op;
        }
        Random random = new Random();
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            TbTela.Foreground = new SolidColorBrush(
        Color.FromRgb(
            (byte)random.Next(0, 256),
            (byte)random.Next(0, 256),
            (byte)random.Next(0, 256)
        ));
        }
    }
}