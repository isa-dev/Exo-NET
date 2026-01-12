using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Salarie_heritage.Classe
{
    internal class Commercial : Salarie
    {
        public double ChiffreAffaires {  get; set; }
        public int Commission { get; set; }
        public Commercial(string matricule, string service, string categorie, string nom, double salaire,double chiffreAffaires, int commission ): base(matricule, service, categorie, nom, salaire )
       
        {
            ChiffreAffaires = chiffreAffaires;
            Commission = commission;
        }
        public double CalculerCommission()
        { 
            return ChiffreAffaires * Commission / 100; }
        public override void AfficherSalaire()
        {
            double commission = CalculerCommission();
            double salaireTotal = Salaire + commission;
        }
    }
}
