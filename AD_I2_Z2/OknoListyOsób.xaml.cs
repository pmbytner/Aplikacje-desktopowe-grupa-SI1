using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace AD_I2_Z2
{
    /// <summary>
    /// Logika interakcji dla klasy OknoListyOsób.xaml
    /// </summary>
    public partial class OknoListyOsób : Window
    {
        private const string ŚCIEŻKA_ZAPISU = "Osoby.xml";
        public ObservableCollection<Osoba> Osoby = new();
        public OknoListyOsób()
        {
            Import(this, new());
            DataContext = Osoby;
            InitializeComponent();
        }

        private void Edycja(object sender, RoutedEventArgs e)
        {
            Osoba? wybranaOsoba = (Osoba)(ListaOsób.SelectedItem);
            if( wybranaOsoba != null )
                new OknoEdycjiOsoby(wybranaOsoba).Show();
        }

        private void Dodawanie(object sender, RoutedEventArgs e)
        {
            Osoba nowaOsoba = new();
            Osoby.Add(nowaOsoba);
            new OknoEdycjiOsoby(nowaOsoba).Show();
        }

        private void Usuwanie(object sender, RoutedEventArgs e)
        {
            Osoba? wybranaOsoba = (Osoba)(ListaOsób.SelectedItem);
            //przydałaby się akceptacja operacji
            //opcja 1 (na pewno się da): Iniekcja - przekazujemy do okna potwierdzającego refki na wybraną osobę oraz kolekcję Osoby
            //na potwierdzenie - usuwuwamy, zamykamy
            //opcja 2 (???): metoda Bool, która wyświetla okno/alert akceptacji i zwraca true przy potwierdzeniu
            Osoby.Remove(wybranaOsoba);
        }

        private void Eksport(object sender, RoutedEventArgs e)
        {
            XmlSerializer serializator = new XmlSerializer(typeof(ObservableCollection<Osoba>));
            TextWriter kanałZapisu = new StreamWriter(ŚCIEŻKA_ZAPISU);
            serializator.Serialize(kanałZapisu, Osoby);
            kanałZapisu.Close();
        }

        private void Import(object sender, RoutedEventArgs e)
        {
            XmlSerializer serializator = new XmlSerializer(typeof(ObservableCollection<Osoba>));
            try
            {
                FileStream strumień = new(ŚCIEŻKA_ZAPISU, FileMode.OpenOrCreate);
                Osoby.Clear();
                IEnumerable<Osoba> osoby = (IEnumerable<Osoba>)serializator.Deserialize(strumień);
                foreach (Osoba osoba in osoby)
                    Osoby.Add(osoba);
                strumień.Dispose();
            }
            catch (Exception) { }
        }
    }
}
