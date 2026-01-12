using Exo_Compte_Bancaire.Classes;

class Program
{
    static void Main()
    {
        Client client = new Client("Durand", "Alice", 1, "0601020304");

        while (true)
        {
            AfficherMenuPrincipal();
            int choix = DemanderEntier("Votre choix : ", 0, 5);

            Console.WriteLine();
            switch (choix)
            {
                case 1:
                    ListerComptes(client);
                    break;

                case 2:
                    CreerCompte(client);
                    break;

                case 3:
                    FaireDepot(client);
                    break;

                case 4:
                    FaireRetrait(client);
                    break;

                case 5:
                    AfficherSoldeEtOperations(client);
                    break;

                case 0:
                    Console.WriteLine("Fin du programme.");
                    return;
            }
            Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
            Console.ReadLine();
            Console.Clear();
        }
    }
    static void AfficherMenuPrincipal()
    {
        Console.WriteLine("=== Menu Principal ===");
        Console.WriteLine("1. Lister les comptes bancaires");
        Console.WriteLine("2. Créer un compte bancaire");
        Console.WriteLine("3. Effectuer un dépôt");
        Console.WriteLine("4. Effectuer un retrait");
        Console.WriteLine("5. Afficher les opérations et le solde");
        Console.WriteLine("0. Quitter le programme");
    }
    static void AfficherMenuCreation()
    {
        Console.WriteLine("=== Création de compte ===\n");
        Console.WriteLine("1. Créer un compte courant");
        Console.WriteLine("2. Créer un compte épargne");
        Console.WriteLine("3. Créer un compte payant");
        Console.WriteLine("4. Annuler la création de compte");
    }
}
