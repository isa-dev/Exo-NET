using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    internal class CompteCourant : CompteBancaire
    {
        public CompteCourant(string client, double solde) : base(client, solde)
        {
        }
        public override string NomTypeCompte => "Compte Courant";
        public override void Depot(double montant)
        {
            solde += montant;
            AjouterOperation(montant, TypeOperation.Depot);
        }
        public override void Retrait(double montant)
        {
            solde -= montant;
            AjouterOperation(montant, TypeOperation.Retrait);
        }
    }
}
