using Exo_Gestion_Paiement.Classes;
using System;

double solde = 500;

Console.WriteLine("Quel est le montant à régler ?");
double montant = double.Parse(Console.ReadLine());

Console.WriteLine("Entrez le nom du titulaire de la carte :");
string titulaire = Console.ReadLine();

Console.WriteLine("Entrez la date d'expiration :");
string dateExpiration = Console.ReadLine();

Console.WriteLine("Entrez le code CVV :");
string codeCvv = Console.ReadLine();

int numeroCarte = 0;

CarteDeCredit carteDeCredit = new(numeroCarte, titulaire, dateExpiration, dateExpiration, solde);

string resultat = CarteDeCredit.EffectuerPaiement(montant);

Console.WriteLine(resultat);
Console.WriteLine("Solde restant : " + CarteDeCredit.Solde);






