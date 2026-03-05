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
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            var parts = InputTextBox.Text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
            {
                MessageBox.Show("Введите минимум 3 числа через пробел!");
                return;
            }

            var numbers = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out numbers[i]))
                {
                    MessageBox.Show($"'{parts[i]}' не является числом!");
                    return;
                }
            }

            int count = 0;
            for (int i = 1; i < numbers.Length - 1; i++)
            {
                if (numbers[i] > numbers[i - 1] && numbers[i] > numbers[i + 1])
                    count++;
            }

            NumbersListBox.ItemsSource = numbers;
            ResultTextBlock.Text = $"Элементов больше соседей: {count}";
        }
        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var next = new Window3();
            next.Show();
            this.Hide();
        }
    }
}
