using Kino.Methods;
using System.Collections.ObjectModel;

namespace Kino
{
    public partial class MainPage : ContentPage
    {
        List<string> titleList = new List<string>()
        {
            "Shrek",
            "Forrest Gump",
            "Ojciec chrzestny",
            "Nietykalni"
        };

        List<Dodatek> przekaskiList = new List<Dodatek>()
        {
            new Dodatek("Chipsy", 6.90),
            new Dodatek("Cola", 7.99),
            new Dodatek("Popcorn", 10.99),
            new Dodatek("Nachosy", 13.50),
        };
        ObservableCollection<Dodatek> koszykLista = [];

        public MainPage()
        {
            InitializeComponent();
            tytulPicker.ItemsSource = titleList;
            przekaskiPicker.ItemsSource = przekaskiList;
            przekaskiPicker.ItemDisplayBinding = new Binding("Name");
            koszyk.ItemsSource = koszykLista;

        }

        private void DodajPrzekaski(object sender, EventArgs e)
        {
            //przekaskiLabel.Text += "\n" + przekaskiPicker.SelectedItem;
            var koszElement = przekaskiPicker.SelectedItem as Dodatek;
            koszykLista.Add(koszElement);

        }

        public void Usun(object sender, EventArgs e)
        {
            koszykLista.RemoveAt(koszykLista.Count-1);
        }

        private async void KupBilet(object sender, EventArgs e)
        {
            int bilety = (int)biletyStepper.Value;
            double kwota = 25.0;

            if (znizkaSwitch.IsToggled)
            {
                kwota += 0.8;
            }

            foreach (var item in koszykLista)
            {
                kwota += item.Price;
            }

            Rezerwacja rezerwacja = new Rezerwacja()
            {
                Name = imieEntry.Text,
                LastName = nazwiskoEntry.Text,
                Film = tytulPicker.SelectedItem.ToString(),
                LiczbaBiletow = bilety,
                MaZnizke = znizkaSwitch.IsToggled,
                Dodatki = koszykLista,
                SumPrice = kwota
            };

            await Navigation.PushAsync(new BiletPage(rezerwacja));
        }
    }
}
