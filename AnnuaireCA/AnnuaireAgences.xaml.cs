using AnnuaireCA.Models;
using AnnuaireCA.Services;
using Microsoft.Maui.Controls;

namespace AnnuaireCA;


public partial class AnnuaireAgences : ContentPage
{
	public AnnuaireAgences()
	{
		InitializeComponent();
	}

    private async void OnButton00280Clicked(object sender, EventArgs e)
    {       

        string eds = "00280";
        string nomeds = "Pointe Noire";

        // Encodage recommandé pour les espaces ou caractères spéciaux
        string paramEds = Uri.EscapeDataString(eds);
        string paramNomEds = Uri.EscapeDataString(nomeds);       

        await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");
    }

    private async void OnButton00240Clicked(object sender, EventArgs e)
    {

        string eds = "00240";
        string nomeds = "Saint François";

        

        // Encodage recommandé pour les espaces ou caractères spéciaux
        string paramEds = Uri.EscapeDataString(eds);
        string paramNomEds = Uri.EscapeDataString(nomeds);

        await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");
    }


}