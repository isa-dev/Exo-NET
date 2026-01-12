
using Exo_Gestion_Paiement.Classes;

List<IPaiement> MoyenDePaiement = new List<IPaiement>();

MoyenDePaiement.Add(new CarteDeCredit("123456", "Toto", DateTime.Now, "123"));
MoyenDePaiement.Add(new Paypal("456789", "Titi",));



