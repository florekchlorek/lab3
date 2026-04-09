using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class Osoba
    {
        public class Osobaa
        {
            public int ID { get; set; }
            public string Imie { get; set; }
            public string Nazwisko { get; set; }
            public int Wiek { get; set; }
            public string Stanowisko { get; set; }

            public Osobaa() { }

            public Osobaa(int id, string imie, string nazwisko, int wiek, string stanowisko)
            {
                ID = id;
                Imie = imie;
                Nazwisko = nazwisko;
                Wiek = wiek;
                Stanowisko = stanowisko;
            }
        }

    }
}
