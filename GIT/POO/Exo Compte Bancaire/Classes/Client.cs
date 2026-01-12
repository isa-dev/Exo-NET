using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    class Client
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int Identifiant { get; set; }

        public string Telephone {  get; set; }
        public List<CompteBancaire> Comptes {  get; set; }

        public Client(string nom, string prenom, int identifiant, string telephone)
        {
            Nom = nom;
            Prenom = prenom;
            Identifiant = identifiant;
            Telephone = telephone;
            Comptes = new List<CompteBancaire>();
        }
    }
}
