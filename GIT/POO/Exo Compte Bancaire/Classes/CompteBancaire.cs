using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    internal abstract class CompteBancaire
    {
        // Attributs
        protected double solde { get; set; }
        protected string client { get; set; }
        protected List<Operation> operations = new List<Operation>();
        protected int prochainNumeroOperation = 1;

        //Constructeurs

        public CompteBancaire(string client, double solde)
        {
            this.client = client;
            solde = solde;
           
        }
        //Méthode pour afficher Solde
        public double Solde => solde; 
        public abstract string NomTypeCompte { get; }
        public void AfficherSolde()
        {
            Console.WriteLine($"Solde du compte {client} : {solde} euros ");

        }

        //Méthode commune
        public void AfficherOperations()
        {

            if (operations.Count == 0)
            {
                Console.WriteLine("Aucune opération.");
                return;
            }

            foreach (var op in operations)
                Console.WriteLine(op);
        }
            

    protected void AjouterOperation(double montant, TypeOperation type)
        {
            operations.Add(new Operation(prochainNumeroOperation, montant, type));
            prochainNumeroOperation++;
        }

        public abstract void Depot(double montant);
        public abstract void Retrait(double montant);
    }
}
