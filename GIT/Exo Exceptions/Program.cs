using System;
class Program
{
    static void Main()
    {


        try
        {
            Console.WriteLine("Entrer un entier :");
            int entry = int.Parse(Console.ReadLine());

            Console.WriteLine("La valeur entré est : " + entry);
            return;

        }


        catch (FormatException ex)
        {
            Console.WriteLine("La valeur entrée à un format incorrect");
        }

    }
}