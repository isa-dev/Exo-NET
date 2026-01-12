using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Classes;

public class Chaise
{
    /*private int _nbPieds;
    private string _materieux;
    private string _couleur;*/

    public int NbPieds { get; set; }
    public string? Materieux { get; set; }
    public string? Couleur { get; set; }



   
    public Chaise() { }


    public Chaise(int nbPieds, string materieux, string couleur)
    {
        NbPieds = nbPieds;
        Materieux = materieux;
        Couleur = couleur;
    }

    

    public void AfficherInformationsChaise()
    {
        Console.WriteLine($"Je suis une Chaise, avec {NbPieds} pieds en {Materieux} et de couleur {Couleur}");
    }
}
