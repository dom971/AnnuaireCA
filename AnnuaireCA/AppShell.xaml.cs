using System.Text;

namespace AnnuaireCA
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Déclarer une route pour la page
            Routing.RegisterRoute(nameof(DetailAgence), typeof(DetailAgence));

        }
    }
}
