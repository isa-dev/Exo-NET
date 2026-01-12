using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    enum TypeOperation { Depot, Retrait }

    class Operation
    {
        public int Numero;
        public double Montant;
        public TypeOperation Statut;

        public Operation(int numero, double montant, TypeOperation statut)
        {
            Numero = numero;
            Montant = montant;
            Statut = statut;
        }

        public override string ToString()
            => $"#{Numero} - {Statut} : {Montant} euros";
    }
}
