
using System;

enum Difficulte
{
    Facile = 1,
    Normal = 2,
    Difficile = 3
}

class Program
{
    static void Main()
    {
        // --- Consigne 1 : choix de la difficulté ---
        Console.WriteLine("=== Choix du mode de difficulté ===");
        Console.WriteLine("1 - Facile");
        Console.WriteLine("2 - Normal");
        Console.WriteLine("3 - Difficile");

        Console.Write("Votre choix : ");
        int choix = int.Parse(Console.ReadLine());

        Difficulte difficulteChoisie = (Difficulte)choix;

        Console.WriteLine($"Vous avez choisi : {difficulteChoisie}");
        Console.WriteLine();

        // --- Consigne 2 : génération d'un nombre aléatoire ---
        Random random = new Random();
        int nombreSecret = random.Next(0, 101); // 0 à 100 inclus

        Console.WriteLine("Un nombre aléatoire a été généré entre 0 et 100.");
        Console.WriteLine("(Pour vérification : " + nombreSecret + ")");



        // --- Consigne 3 : nombre de vies selon la difficultés ---
        int vies = 0;

        switch (difficulteChoisie)
        {
            case Difficulte.Facile:
                vies = 10;
                break;

            case Difficulte.Normal:
                vies = 7;
                break;

            case Difficulte.Difficile:
                vies = 5;
                break;
        }
        Console.WriteLine($"Nombre de vies disponibles : {vies}");

        Console.WriteLine();

        // --- Consigne 4 : comparaison + perte de vies ---
        while (vies > 0)
        {
            Console.WriteLine("Entrez un nombre : ");
            int proposition = int.Parse(Console.ReadLine());

            if (proposition < nombreSecret)
            {
                vies--;
                Console.WriteLine("Le nombre a trouvé est plus GRAND.");
            }
            else if (proposition > nombreSecret)
            {
                vies--;
                Console.WriteLine("Le nombre a trouvé est plus PETIT.");
            }
            else
            {
                Console.WriteLine("🎉 Bravo ! Vous avez gagné !");
                break;
            }
            Console.WriteLine($"Vies restantes : {vies}");
            Console.WriteLine();

            if (vies == 0)
            {
                Console.WriteLine("😓 Vous avez perdu !");
                Console.WriteLine("Le nombre était : " + nombreSecret);

            }
            Console.ReadLine();
        }
    }
}