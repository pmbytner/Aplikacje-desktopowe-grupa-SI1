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

namespace AD_I2_Z2
{
    /// <summary>
    /// Interaction logic for OknoEdycjiOsoby.xaml
    /// </summary>
    public partial class OknoEdycjiOsoby : Window
    {
        public Osoba Osoba { get; set; }
        public OknoEdycjiOsoby(Osoba osoba)
        {
            Osoba = osoba;
            DataContext = Osoba;
            InitializeComponent();
        }

        private void Zamknij(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}