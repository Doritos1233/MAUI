using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kino.Methods
{
    public class Rezerwacja
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Film { get; set; }
        public int LiczbaBiletow { get; set; }
        public bool MaZnizke;
        public string ZnizkaText => MaZnizke ? "Ma znizke -20%" : "Nie ma znizki";
        public ObservableCollection<Dodatek> Dodatki { get; set; } = new();
        public double SumPrice { get; set; }
    }
}
