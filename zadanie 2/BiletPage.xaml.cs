using Kino.Methods;

namespace Kino;

public partial class BiletPage : ContentPage
{
	public BiletPage(Rezerwacja rezerwacja)
	{
		InitializeComponent();
		BindingContext = rezerwacja;

	}

	public async void Wroc(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}