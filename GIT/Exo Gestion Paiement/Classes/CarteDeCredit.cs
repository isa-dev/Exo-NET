using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Exo_Gestion_Paiement.Classes
{
    internal class CarteDeCredit : IPaiement
    {
        public string NumeroCarte { get; set; }
        public string TitulaireCarte { get; set; }
        public string DateExpiration { get; set; }
        public string CodeCvv { get; set; }
        public double Montant { get; set; }

        


        public CarteDeCredit(string numeroCarte, string titulaireCarte, string dateExpiration, string codeCvv)
        {
            NumeroCarte = numeroCarte;
            TitulaireCarte = titulaireCarte;
            DateExpiration = dateExpiration;
            CodeCvv = codeCvv;
            
  


        }

        public  CarteDeCredit(string numeroCarte, string titulaireCarte, string dateExpiration, string codeCvv, double solde) : this(numeroCarte, titulaireCarte, dateExpiration, codeCvv)
        {
        }

        public string EffectuerPaiement(double montant)
        {


            Console.WriteLine($"Entrez les numéro de la carte : {NumeroCarte}");
            Console.WriteLine($"Nom du titulaire de la carte : {TitulaireCarte}");
            Console.WriteLine($"Date d'expiration : {DateExpiration}");
            Console.WriteLine($"Code CVV : {CodeCvv}");

            {
                if (Montant > montant)
                {
                    
                    return "Paiement validé";
                }
                else
                {
                    return "Paiement refusé : solde insuffisant";
                }
            }
        }
    }
}

