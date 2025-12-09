using System;
namespace Transactions.Models;

public class Transaction
{
    public string Id { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TypeTransaction Type { get; set; }
    public double Montant { get; set; }
    public double SoldeApres { get; set; }
    public string Description { get; set; } = string.Empty;

    public string GetTypeName() => Type.ToString();
    public double GetMontant() => Montant;
}
