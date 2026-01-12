using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    internal class CompteEpargne : CompteBancaire
    {
        public CompteEpargne(string client, double solde) : base(client, solde)
        {
        }
        public override string NomTypeCompte => "Compte Epargne";

        public override void Depot(double montant)
        {
            solde += montant;
            AjouterOperation(montant, TypeOperation.Depot);
        }
        public override void Retrait(double montant)
        {
            {
                if (montant <= solde)
                {
                    solde -= montant;
                    AjouterOperation(montant, TypeOperation.Retrait);
                }
                else
                {
                    Console.WriteLine("Retrait refusé : solde insuffisant (compte épargne).");
                }



            }

    }
}
