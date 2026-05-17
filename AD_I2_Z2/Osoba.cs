using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace AD_I2_Z2
{
    public class Osoba : INotifyPropertyChanged
    {
        private string imię;
        private string nazwisko;
        private DateTime dataUrodzenia;

        public string Imię
        {
            get => imię;
            set
            {
                imię = value;
                NotyfikujOZmianieWłaściwości();
            }
        }
        public string Nazwisko
        {
            get => nazwisko;
            set
            {
                nazwisko = value;
                NotyfikujOZmianieWłaściwości();
            }
        }
        public DateTime DataUrodzenia
        {
            get => dataUrodzenia;
            set
            {
                dataUrodzenia = value;
                NotyfikujOZmianieWłaściwości();
            }
        }


        public string ImięNazwisko => $"{Imię} {Nazwisko}";
        public string Wiek => $"{Math.Floor((DateTime.Now - DataUrodzenia).Days / 365.25)}";

        //notyfikacje o zmianie właściwości
        public event PropertyChangedEventHandler? PropertyChanged;
        static Dictionary<string, IEnumerable<string>> PowiązaneWłaściwości = new()
        {
            ["Imię"] = new string[] { "ImięNazwisko" },
            ["Nazwisko"] = new string[] { "ImięNazwisko" },
            ["DataUrodzenia"] = new string[] { "Wiek" },
        };
        private void NotyfikujOZmianieWłaściwości([CallerMemberName] string identyfikatorWłaściwości = "")
        {
            PropertyChanged?.Invoke(this, new(identyfikatorWłaściwości));
            if (PowiązaneWłaściwości.ContainsKey(identyfikatorWłaściwości))
                foreach (string powiązanaWłaściwość in PowiązaneWłaściwości[identyfikatorWłaściwości])
                    PropertyChanged?.Invoke(this, new(powiązanaWłaściwość));
        }
    }
}
