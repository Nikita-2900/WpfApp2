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

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int[,] a = new int[5, 5]; // Инициализируем массив
            int i, j;
            int N = 0;
            string NN = "";

            // Заполняем матрицу случайными числами
            Random rand = new Random();
            for (i = 0; i < 5; i++)
            {
                for (j = 0; j < 5; j++)
                {
                    a[i, j] = rand.Next(-100, 100);
                    if (a[i, 4] > 0)
                    {
                        N += 1;
                    }
                    if (a[i, j] > 0)
                    {
                        NN += $"{a[i, j]} ";
                    }
                }
            }

            // Выводим матрицу в dataGrid1
            dataGrid1.Columns.Clear();
            for (j = 0; j < 5; j++)
            {
                dataGrid1.Columns.Add(new DataGridTextColumn
                {
                    Binding = new Binding($"[{j}]"),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }

            List<int[]> rows = new List<int[]>();
            for (i = 0; i < 5; i++)
            {
                int[] row = new int[5];
                for (j = 0; j < 5; j++)
                    row[j] = a[i, j];
                rows.Add(row);
            }
            dataGrid1.ItemsSource = rows;
            if (N < 3)
            {
                textBox1.Text = Convert.ToString(NN);
            }
            else
            {
                int sum = 0;
                for (i = 0; i < 5; i++)
                {
                    sum += a[i, i];
                }
                textBox1.Text = Convert.ToString(sum);
            }

                
        }
    }
}