using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            TextLabel.Text = "Остров Манхэттен был приобретен поселенцами $24 в 1826 году.Каково было в настоящее время состояние их счета, если бы эти $24 были помещены тогда в банк под 8 % годового дохода ? ";
        }
         private void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            var prev = new MainWindow();
            prev.Show();
            this.Hide();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            decimal initialAmount = 24;

            bool success = double.TryParse(InterestRate.Text, out double interestRate);
            if (success)
            {
                if (interestRate % 4 == 0)
                {
                    responseLabel.Content = "Год високосный";
                }
                else if (interestRate < 0)
                {
                    responseLabel.Content = "Год отрицательный";
                }
                else
                {
                    responseLabel.Content = "Год не високосный";
                }
            }
            else
            {
                responseLabel.Content = "Неправильный ввод";
            }

            int startYear = 1826;
            int currentYear = DateTime.Now.Year;

            int years = currentYear - startYear;

            decimal finalAmount = initialAmount * (decimal)Math.Pow(1 + interestRate / 100, years);

            responseLabel.Content = $"\nСумма на счете сегодня: ${finalAmount:N2}";
        }
        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var next = new Window2();
            next.Show();
            this.Hide();
        }
    }
}
