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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            bool success = int.TryParse(requestText.Text, out int result);
            if (success)
            {
                if (result % 4 == 0)
                {
                    responseLabel.Content = "Год високосный";
                }
                else if (result < 0) {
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
            
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var next = new Window1();
            next.Show();
            this.Hide();
        }
    }
}
