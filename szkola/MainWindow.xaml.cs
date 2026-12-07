using System.Text;
using System.Windows;
using System.IO;
using System.Linq;

namespace szkola
{
    public partial class MainWindow : Window
    {
        List<Uczen> uczniowie = new List<Uczen>();
        public MainWindow()
        {
            InitializeComponent();
            wczytajDane();
            wczytajKlasy();  
        }

        public void wczytajDane()
        {
            string[] linie = File.ReadAllLines("dane.txt");
            foreach (string linia in linie)
            {
                string[] dane = linia.Split(' ');
                Uczen uczen = new Uczen();
                uczen.Imie = dane[0];
                uczen.Nazwisko = dane[1];
                uczen.Klasa = dane[2];
                uczen.Nr = int.Parse(dane[3]);
                uczniowie.Add(uczen);
            }
        }

        public void wczytajKlasy()
        {
            cbKlasy.ItemsSource = uczniowie
            .Select(u => u.Klasa)
            .Distinct()
            .ToList();
        }

        public void pokazDane()
        {
            
            string wybranaKlasa = cbKlasy.SelectedItem.ToString();
            var wynik = uczniowie
                .Where(u => u.Klasa == wybranaKlasa)
                .ToList();
            dgUczniowie.ItemsSource = wynik;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (cbKlasy.SelectedItem == null)
            {
                MessageBox.Show("Wybierz klasę!");
                return;
            }
            pokazDane();
        }

        public void sortuj()
        {
            var wynik = uczniowie 
                .Where(u => u.Klasa == cbKlasy.SelectedItem.ToString())
                .OrderBy(u => u.Nazwisko)
                .ToList();
        dgUczniowie.ItemsSource = wynik;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            sortuj();
        }

        
    }
}