//using Microsoft.Maui.Controls;
//using static Android.Webkit.ConsoleMessage;

//using AnnuaireCA.Models;
//using AnnuaireCA.Services;
//using Microsoft.Maui.Controls;


namespace AnnuaireCA;

[QueryProperty(nameof(EdsText), "eds")]
[QueryProperty(nameof(NomEdsText), "nomeds")]

public partial class DetailAgence : ContentPage
{

    


    private string _edsText;  

    public string EdsText
    {
        get => _edsText;
        set
        {
            _edsText = value;
            //EdsLabel.Text = _edsText; // mettre à jour l'UI
        }
    }

    private string _nomEdsText;

    public string NomEdsText
    {
        get => _nomEdsText;
        set
        {
            _nomEdsText = value;
            //NomEdsLabel.Text = _nomEdsText; // mettre à jour l'UI       }
        }

    }

    public DetailAgence()
	{
		InitializeComponent();

        this.Title = $"{Variables.NomEds} ({Variables.Eds})";

        //this.Title = $"Agence :  ttttt";
    }





}