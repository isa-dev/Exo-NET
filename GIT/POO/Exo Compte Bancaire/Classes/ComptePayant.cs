using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Compte_Bancaire.Classes
{
    internal class ComptePayant: CompteBancaire
    {
        public CompteEpargne(string client, double solde) : base(client, solde)
        {
        }

    }
}
