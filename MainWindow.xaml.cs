using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ariketa1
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
        }
        public void Suma(object sender, RoutedEventArgs e)
        {
            cinco.Text = "This is your text now";
            Console.WriteLine("!");
            int uno = int.Parse(unoT.Text);
            int dos = int.Parse(dosT.Text);
            int tres = int.Parse(tresT.Text);
            int cuatro = int.Parse(cuatroT.Text);
            int a = ((uno + 2 * dos + 3 * tres + 4 * cuatro)/4);
            cinco.Text = a.ToString();
        }
        public void limpia(object sender, RoutedEventArgs e)
        {
            cinco.Text = "";
            unoT.Text = "";
            dosT.Text = "";
            tresT.Text = "";
            cuatroT.Text = "";
        }
        public void sal(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}