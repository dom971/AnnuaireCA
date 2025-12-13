using System.Collections.ObjectModel;
using System.Windows.Input;
using AnnuaireCA.Models;
using AnnuaireCA.Services;
using CommunityToolkit.Mvvm.Input;

namespace AnnuaireCA.ViewModels
{
    public class AnnuaireViewModel : BindableObject
    {
        private readonly DatabaseServicesCa _database;
        private string _searchText;

        public ObservableCollection<Annuaire> Annuaire { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }

   

        public AsyncRelayCommand SearchCommand { get; }
        public AsyncRelayCommand LoadRandomCommand { get; }


        public AnnuaireViewModel()
        {
            _database = new DatabaseServicesCa();
         

            SearchCommand = new AsyncRelayCommand(ExecuteSearch);
            LoadRandomCommand = new AsyncRelayCommand(ExecuteLoadRandom);
 

            ExecuteLoadRandom();


            // ⚠️ PAS DE CHARGEMENT SQL ICI
        }

        // Appelé depuis la Page après InitializeComponent()
        public void Initialize()
        {
            //ExecuteLoadRandom();
        }

      

        private async Task ExecuteLoadRandom()
        {
            Annuaire.Clear();
            var personne = await _database.GetRandomAnnuaire();
            foreach (var f in personne)
                Annuaire.Add(f);
        }
        

        private async Task ExecuteSearch()
        {
            Annuaire.Clear();

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                ExecuteLoadRandom();
                return;
            }

            var personnes = await _database.SearchDvds(SearchText);
            foreach (var f in personnes)
                Annuaire.Add(f);
        }

    }
}
