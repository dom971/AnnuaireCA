using AnnuaireCA.Models;
using SQLite;

namespace AnnuaireCA.Services
{
    public class DatabaseServicesCa
    {
        //private readonly SQLiteConnection _database;
        private readonly SQLiteAsyncConnection _database;


        public DatabaseServicesCa()
        {
            string dbName = "annuaireca.db3";
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, dbName);

            // Copie la base la première fois SANS bloquer le thread (pas de .Result)
            if (!File.Exists(dbPath))
            {
                CopyDatabaseFromPackage(dbName, dbPath);
            }

            //_database = new SQLiteConnection(dbPath);
            _database = new SQLiteAsyncConnection(dbPath);

        }

        private void CopyDatabaseFromPackage(string dbName, string dbPath)
        {
            // Important : pas de "async/await" ici
            // MAUI autorise OpenAppPackageFileAsync en mode synchrone via .GetAwaiter().GetResult()
            // car cela NE bloque PAS comme .Result

            using var stream = FileSystem.OpenAppPackageFileAsync(dbName)
                                         .GetAwaiter()
                                         .GetResult();

            using var newFile = File.Create(dbPath);
            stream.CopyTo(newFile);
        }

        //public List<Annuaire> GetRandomAnnuaire(int count = 10)
        //{
        //    return _database.Query<Annuaire>(
        //        $"SELECT * FROM Base ORDER BY RANDOM() LIMIT {count}"
        //    );
        //}

        public Task<List<Annuaire>> GetRandomAnnuaire(int count = 10)
        {
            return _database.QueryAsync<Annuaire>($"SELECT * FROM Base ORDER BY RANDOM() LIMIT {count}");
        }


        //public List<Annuaire> SearchDvds(string search, int limit = 50)
        //{
        //    return _database.Query<Annuaire>(
        //        "SELECT * FROM Base " +
        //        "WHERE Actif = 'vrai' AND (NomEds LIKE ? OR Identifiant LIKE ? OR Prenom LIKE ? OR Nom LIKE ?) " +
        //        "LIMIT ?",
        //        $"%{search}%", $"%{search}%", $"%{search}%", $"%{search}%", limit
        //    );
        //}

        public Task<List<Annuaire>> SearchDvds(string search, int limit = 50)
        {
            return _database.QueryAsync<Annuaire>(
                "SELECT * FROM Base " +
                "WHERE Actif = 'vrai' and (NomEds LIKE ? OR Identifiant LIKE ? OR Prenom LIKE ? OR Nom LIKE ? or Eds like ?) " +
                "LIMIT ?",
                $"%{search}%", $"%{search}%", $"%{search}%", $"%{search}%", $"%{search}%",limit
            );
        }

        public Task<List<Annuaire>> GetDetailsByEds(string eds)
        {
            string sql = "SELECT * FROM Base WHERE Actif = 'vrai'and Eds = ?";
            return _database.QueryAsync<Annuaire>(sql, eds);



        }

        public Task<List<Annuaire>> GetEdsAgence()
        {
            string sql = "SELECT distinct(eds),NomEds FROM Base WHERE Eds in ('00180','00200','00210','00220','00240','00250','00270','00280','00300','00320','00340','00350','00400','00450','00460','00480','00500','00520','00540','00560','00580','00600','00620','00651') group by Eds order by NomEds";
            return _database.QueryAsync<Annuaire>(sql);



        }


        //public void DeleteAnnuaire(Annuaire annuaire)
        //{
        //    _database.Delete(annuaire);
        //}
    }
}
