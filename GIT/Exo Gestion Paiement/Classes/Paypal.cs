using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Gestion_Paiement.Classes
{
    internal class Paypal : IPaiement
    {
        public string AdresseMail { get; set; }
        public string MotDePasse { get; set; }
        public double Montant { get; set; }
        


        public Paypal(string adresseMail, string motDePasse)
        {
            AdresseMail = adresseMail;
            MotDePasse = motDePasse;
            Montant = Montant;
        }
        public string EffectuerPaiement(double montant)
        {

            Console.WriteLine($"Entrez votre adresse mail : {AdresseMail}");
            Console.WriteLine($"Entrez votre mot de passe : ");
            if (montant < Montant)
            {
                return "Paiement PayPal accepté";
            }
            else
            {
                return "Paiement PayPal refusé";
            }
        }
        
    }
}
