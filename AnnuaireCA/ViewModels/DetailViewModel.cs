using System.Collections.ObjectModel;
using System.Windows.Input;
using AnnuaireCA.Models;
using AnnuaireCA.Services;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.ApplicationModel.Communication;
//using Microsoft.Maui.Controls;

namespace AnnuaireCA.ViewModels

{ 

    public class DetailViewModel : BindableObject
    {

        private readonly DatabaseServicesCa _database;

        public ObservableCollection<Annuaire> Annuaire { get; } = new();

        public AsyncRelayCommand Agence00000Command { get; }

        //public IAsyncRelayCommand<Annuaire> CallTelephoneCommand { get; }
        public IAsyncRelayCommand<string> CallTelephoneCommand { get; }


        public DetailViewModel()
        {
            _database = new DatabaseServicesCa();

            Agence00000Command = new AsyncRelayCommand(Execute00000Agence);

            //CallTelephoneCommand = new AsyncRelayCommand<Annuaire>(ExecuteCall);

            CallTelephoneCommand = new AsyncRelayCommand<string>(ExecuteCall);

            Execute00000Agence();
        }

        public void Initialize()
        {
            //Execute00240Agence();
        }       

        private async Task Execute00000Agence()
        {
            Annuaire.Clear();


            //var personnes = await _database.GetDetailsByEds("00240");
            var personnes = await _database.GetDetailsByEds(Variables.Eds);
            foreach (var f in personnes)
                Annuaire.Add(f);

        }

        private async Task ExecuteCall(string tel)
        {
            await Task.Delay(500);
            //Console.WriteLine($"Eds : {p.TelPortable}");



            //bool answer = await DisplayAlert("Confirmer", "Voulez-vous appeler ce numéro ?", "Oui", "Non");

            //if (answer)
            //{
            //    // L’utilisateur a cliqué sur "Oui"
            //    PhoneDialer.Open(tel);
            //}
            //else
            //{
            //    // L’utilisateur a cliqué sur "Non"
            //}

            //Variables.Eds = p.Eds;
            //Variables.NomEds = p.NomEds;

            //string paramEds = Uri.EscapeDataString(p.Eds);
            //string paramNomEds = Uri.EscapeDataString(p.NomEds);

            //await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");


            try
            {
                PhoneDialer.Open(tel);
            }
            catch (Exception)
            {
                // Gestion d’erreur si nécessaire




            }
        }


        }
}
