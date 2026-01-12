using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Classes;

public class Salarie
{
    public int Matricule { get; set; }
    public string Service { get; set; }
    public string Categorie { get; set; }
    public string Nom { get; set; }
    public double Salaire { get; set; }
   
    private static double _salaireTotal = 0;
    private static int _nombreSalaries = 0;

    public Salarie() 
    {
        _nombreSalaries++;
    }
    public Salarie(int matricule, string service, string categorie, string nom, double salaire)
    {
        Matricule = matricule;
        Service = service;
        Categorie = categorie;
        Nom = nom;
        Salaire = salaire;
   
        
        _salaireTotal += salaire;
    }
    


public static void AffichageTotalSalarie()
    {
        Console.WriteLine($"Le montant total des salaires des " + { Salarie.nombreSalaries} + " employés est " + Salarie.SalaireTotal);
        Console.WriteLine($"Il y a {Salarie.nombreSalaries} salariés");

    }
    public static void RemettreAZero()
    {
        _salaireTotal = 0;
        _nombreSalaries = 0;
    }


public void AfficherSalaire()
    {
        Console.WriteLine($"Le salaire de {Nom} est de {Salaire} euros");
        
    }

}
