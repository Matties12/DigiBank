using DigiBank_Business;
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
using DigiBank_Business;

namespace WPF_Digibank_examen
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Controller _controller;
        public MainWindow()
        {
            InitializeComponent();
            _controller = new Controller();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string voornaam;
            string achternaam;
            string genderGebruiker;
            DateTime geboorteDatum;
            voornaam = txtVoornaam.Text;
            achternaam = txtAchternaam.Text;
            genderGebruiker = txtGender.Text;
            geboorteDatum = Convert.ToDateTime(txtGeboortedatum.Text);

        }
    }
}