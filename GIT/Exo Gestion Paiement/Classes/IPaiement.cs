using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Gestion_Paiement.Classes
{

   
    internal interface IPaiement
    {
        string EffectuerPaiement(double montant);

    }
}
