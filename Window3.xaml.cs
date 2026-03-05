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
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        Random rnd = new Random();

        public Window3()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(SizeTextBox.Text, out int n) || n < 2) return;

            int[,] m = new int[n, n];
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    m[i, j] = rnd.Next(3);
                    m[j, i] = m[i, j] == 1 ? 1 : (m[i, j] == 2 ? 0 : 2);
                }

            var rows = new List<List<Cell>>();
            var wins = new int[n];
            var losses = new int[n];

            for (int i = 0; i < n; i++)
            {
                var row = new List<Cell>();
                for (int j = 0; j < n; j++)
                {
                    string color = m[i, j] == 2 ? "#90EE90" : m[i, j] == 1 ? "#FFD700" : "#FFB6C1";
                    row.Add(new Cell { Value = m[i, j].ToString(), Color = color });

                    if (i != j)
                    {
                        if (m[i, j] == 2) wins[i]++;
                        if (m[i, j] == 0) losses[i]++;
                    }
                }
                rows.Add(row);
            }

            MatrixControl.ItemsSource = rows;

            int moreWins = 0;
            var noLoss = new List<int>();

            for (int i = 0; i < n; i++)
            {
                if (wins[i] > losses[i]) moreWins++;
                if (losses[i] == 0) noLoss.Add(i + 1);
            }

            ResultTextBlock.Text = $"Побед > поражений: {moreWins}\nБез поражений: {(noLoss.Count > 0 ? string.Join(", ", noLoss) : "нет")}";
        }

        class Cell
        {
            public string Value { get; set; }
            public string Color { get; set; }
        }
        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var next = new Window3();
            next.Show();
            this.Hide();
        }
    }
    
}
