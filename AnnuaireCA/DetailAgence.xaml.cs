//using Microsoft.Maui.Controls;
//using static Android.Webkit.ConsoleMessage;

using AnnuaireCA.ViewModels;
//using AnnuaireCA.Services;
//using Microsoft.Maui.Controls;

//using Microsoft.Maui.ApplicationModel.Communication;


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

    //private DetailViewModel vm = new DetailViewModel();
    //private DetailViewModel vm;

    public DetailAgence()
	{
		InitializeComponent();

        this.Title = $"{Variables.NomEds} ({Variables.Eds})";

        //this.Title = $"Agence :  ttttt";

        //vm = (DetailViewModel)BindingContext; // Récupération du BindingContext
    }

    

//private void OnCallClicked(object sender, EventArgs e)
//{


    
//    var tel = vm.SelectedContact?.TelPortable;

    

//    if (string.IsNullOrWhiteSpace(tel) || tel == "0")
//        return;

//    try
//    {
//        PhoneDialer.Open(tel);
//    }
//    catch (Exception)
//    {
//        // Optionnel : afficher un message
//    }
//}





}