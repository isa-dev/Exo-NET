using Demo.Classes;

Chaise chaise1 = new Chaise();
Chaise chaise2 = new Chaise(2, "métal", "Noire");
Chaise chaise3 = new Chaise(6, "Plastique", "Bleue");


chaise1.AfficherInformationsChaise();
chaise2.AfficherInformationsChaise();
chaise3.AfficherInformationsChaise();


/*void Start()
{
    while(true)
    {
        Console.WriteLine(" === Menu ===");

    }
}*/

Salarie.RemettreAZero();

Salarie s1 = new Salarie(1, "Compta", "A", "Chloé", 24000);
Salarie s2 = new Salarie(2, "RH", "B", "Emma", 30000);
Salarie s3 = new Salarie(3, "IT", "A", "Georges", 26000);
Salarie s4 = new Salarie(4, "IT", "A", "Paul", 45000);

s1.AfficherSalaire();
s2.AfficherSalaire();
s3.AfficherSalaire();

