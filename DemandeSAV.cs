using System;

public class Demande_SAV
{
    public enum Statut {
        Non_traitee,
        En_cours,
        Terminee,
        Annulé
    }
    public int Id { get; private set; }
    public Statut Status { get; private set; }
    public string NomProduit { get; set; }
    public DateTime DateProduit { get; set; }
    public string NumeroCommande { get; set; }
    public string NumeroReference { get; set; }
    public string Sujet { get; set; }

    public Demande_SAV(string name_product, DateTime product_date, string number_command, string number_reference, string subject)
    {
        this.NomProduit = name_product;
        this.DateProduit = product_date;
        this.NumeroCommande = number_command;
        this.NumeroReference = number_reference;
        this.Sujet = subject;
    }

    public void DisplayRequest()
    {
        Console.WriteLine("Nom du produit : " + NomProduit);
        Console.WriteLine("Date du produit : " + DateProduit);
        Console.WriteLine("Numéro de commande : " + NumeroCommande);
        Console.WriteLine("Numéro de référence : " + NumeroReference);
        Console.WriteLine("Sujet : " + Sujet);
    }

    public Demande_SAV(int id, string name_product, string product_date, string number_command, string number_reference, string subject)
    {
        this.Id = id;
        this.Status = Statut.Non_traitee;
        this.NomProduit = name_product;
        this.DateProduit = DateTime.Parse(product_date);
        this.NumeroCommande = number_command;
        this.NumeroReference = number_reference;
        this.Sujet = subject;
    }

}
