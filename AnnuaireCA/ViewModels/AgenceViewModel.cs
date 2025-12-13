using AnnuaireCA.Models;
using AnnuaireCA.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace AnnuaireCA.ViewModels
{

 
    public partial class AgenceViewModel : BindableObject
    {

        private readonly DatabaseServicesCa _database;     

        public ObservableCollection<Annuaire> Annuaire { get; } = new();        

        public AsyncRelayCommand Agence00240Command { get; }
        public AsyncRelayCommand Agence00280Command { get; }

        //public IAsyncRelayCommand<string> Agence00000Command { get; }
        public IAsyncRelayCommand<Annuaire> Agence00000Command { get; }

        public AsyncRelayCommand LoadEdsAgenceCommand { get; }

        public IAsyncRelayCommand<string> SayHelloCommand { get; }

        //[RelayCommand]
        //private void SayHello(string name)
        //{
        //    Console.WriteLine($"Bonjour {name} !");
        //}

        //[RelayCommand]
        //private async Task SayHelloAsync(string name)
        //{
        //    await Task.Delay(500); // Simulation d’un traitement
        //    Console.WriteLine($"Bonjour {name} !");
        //}





        public AgenceViewModel()
        {

            _database = new DatabaseServicesCa();            

            Agence00240Command = new AsyncRelayCommand(Execute00240Agence);
            Agence00280Command = new AsyncRelayCommand(Execute00280Agence);


            //Agence00000Command = new AsyncRelayCommand<string>(Execute00000Agence);

            Agence00000Command = new AsyncRelayCommand<Annuaire>(Execute00000Agence);


            LoadEdsAgenceCommand = new AsyncRelayCommand(ExecuteEdsAgence);

            SayHelloCommand = new AsyncRelayCommand<string>(SayHelloAsync);

            ExecuteEdsAgence();

        }

        public void Initialize()
        {
            //Execute00240Agence();
        }

        private async Task ExecuteEdsAgence()
        {
            Annuaire.Clear();
            var personne = await _database.GetEdsAgence();
            foreach (var f in personne)
                Annuaire.Add(f);
        }

        private async Task Execute00240Agence()
        {
            Annuaire.Clear();           

            string eds = "00240";
            string nomeds = "Saint François";

            Variables.Eds = "00240";

            // Encodage recommandé pour les espaces ou caractères spéciaux
            string paramEds = Uri.EscapeDataString(eds);
            string paramNomEds = Uri.EscapeDataString(nomeds);

            await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");
                      

        }

        private async Task Execute00280Agence()
        {
            Annuaire.Clear();

            string eds = "00280";
            string nomeds = "Pointe Noire";

            Variables.Eds = "00280";

            // Encodage recommandé pour les espaces ou caractères spéciaux
            string paramEds = Uri.EscapeDataString(eds);
            string paramNomEds = Uri.EscapeDataString(nomeds);

            await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");


        }

        //private async Task Execute00000Agence(string EdsNomEds)
        //{
        //    await Task.Delay(500);
        //    Console.WriteLine(EdsNomEds);
        //    char separateur = ',';
        //    string[] parametres = EdsNomEds.Split(separateur);

        //    string test = "";
        //    string test1 = "";
        //    test = parametres[0];
        //    test1 = parametres[1];
        //    Console.WriteLine(test);

        //    Console.WriteLine($"EdsNomEds {parametres[0]} {parametres[1]}");

        //    //Console.WriteLine($"Eds : {p.Eds}, NomEds : {p.NomEds}");

        //    Variables.Eds = test;

        //    string paramEds = Uri.EscapeDataString(test);
        //    string paramNomEds = Uri.EscapeDataString(test1);

        //    await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");
        //}

        private async Task Execute00000Agence(Annuaire p)
        {
            //await Task.Delay(500);
            //Console.WriteLine($"Eds : {p.Eds}, NomEds : {p.NomEds}");

            Variables.Eds = p.Eds;
            Variables.NomEds = p.NomEds;

            string paramEds = Uri.EscapeDataString(p.Eds);
            string paramNomEds = Uri.EscapeDataString(p.NomEds);

            await Shell.Current.GoToAsync($"{nameof(DetailAgence)}?eds={paramEds}&nomeds={paramNomEds}");

        }

        private async Task SayHelloAsync(string name)
        {
            await Task.Delay(500); // simulation
            Console.WriteLine($"Bonjour {name} !");
        }

    }
}
