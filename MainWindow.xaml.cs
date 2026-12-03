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

namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtx_TextChanged(object sender, TextChangedEventArgs e)
        {
          

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double x = double.Parse(txtx.Text);
            double y = double.Parse(txty.Text);
            double z = double.Parse(txtz.Text);
            double s = x + y + z;
            string result = "Ссумма чисел:{S:F2} \n";
            if (x > 0 && y > 0 && z > 0)
            {
                result += "Все положительные";


            }
            else
                if (z == 0)
                {
                    MessageBox.Show(
                        " Невозможно вычислить K: z равно нулю!");
                    return;

                }
            double K = (x * y) / z;
            result += "Значение выражения K = {K: F2}";

            txtResult.Text = result;

            {
                MessageBox.Show(
                    " Выведите коректные числовые значения!");
            }

        }
    }
}
