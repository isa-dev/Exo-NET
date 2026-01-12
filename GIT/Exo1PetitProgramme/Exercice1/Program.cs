// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;

Console.WriteLine("Hello, World!");

string prenom = "";
string nomDeFamille = "";

Console.Write("Quel est ton prénom?");
prenom = Console.ReadLine();

Console.Write("\n Quel est ton nom?");
nomDeFamille =Console.ReadLine();

Console.WriteLine($"\n Bienvenue {prenom} {nomDeFamille}");

int age = 18;
Console.Write("\n Quel est ton âge?");
string ageSaisi = Console.ReadLine();
int ageConvertiNombre = Convert.ToInt32(ageSaisi);
age = ageConvertiNombre;

if (age > 18)

Console.WriteLine("Accès autorisé");
else
    Console.WriteLine("Accès refusé");


Console.WriteLine("\n Que souhaitez-vous faire? Commander ou payer?");
bool commander = true;
Console.WriteLine("\n Votre choix:");
string choixClient = Console.ReadLine();

Console.WriteLine("\n === SODAS ===");
Console.WriteLine("1. Coca Cola = 3 euros");
Console.WriteLine("2. Ice Tea = 2.5 euros");
Console.WriteLine("3. Schweppes = 2 euros");
Console.WriteLine("4. Ginger Beer = 3 euros");
Console.WriteLine("5. Vin Chaud = 4 euros");
Console.WriteLine("6. Eau = 1.5 euros");

Console.Write("\n Votre choix:");
string choixBoisson = Console.ReadLine();

switch (choixBoisson)
{
    case "1":
        Console.WriteLine("Le coca est à 3 euros");
        break;
    case "2":
        Console.WriteLine("L'Ice tea est à 2.5 euros");
        break;
    case "3":
        Console.WriteLine("Le schweppes est à 2 euros");
        break;
    case "4":
        Console.WriteLine("Le Ginger beer est à 3 euros");
        break;
    case "5":
        Console.WriteLine("Le vin chaud est à 4 euros");
        break;
    case "6":
        Console.WriteLine("L'eau est à 1.5 euros");
        break;
        default:
        Console.WriteLine("Je n'ai pas compris votre demande");
        break;


}


