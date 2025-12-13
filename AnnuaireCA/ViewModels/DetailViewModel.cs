using System.Collections.ObjectModel;
using System.Windows.Input;
using AnnuaireCA.Models;
using AnnuaireCA.Services;
using CommunityToolkit.Mvvm.Input;

namespace AnnuaireCA.ViewModels

{ 

    public class DetailViewModel : BindableObject
    {

        private readonly DatabaseServicesCa _database;

        public ObservableCollection<Annuaire> Annuaire { get; } = new();

        public AsyncRelayCommand Agence00000Command { get; }      


        public DetailViewModel()
        {
            _database = new DatabaseServicesCa();

            Agence00000Command = new AsyncRelayCommand(Execute00000Agence);
           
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
    }
}
