using System;
using System.Collections.Generic;
using System.Linq;

namespace Transactions.Models;

public class Compte
{
    public string NumeroCompte { get; set; } = string.Empty;
    public string Titulaire { get; set; } = string.Empty;
    public TypeCompte Type { get; set; }
    public double SoldeActuel { get; set; }
    public DateTime DateCreation { get; set; }
    public StatutCompte Statut { get; set; }
    public DateTime? DateDeblocage { get; set; }

    public List<Transaction> Transactions { get; set; } = new List<Transaction>();

    public double GetSolde() => SoldeActuel;
    public List<Transaction> GetTransactions() => Transactions.OrderByDescending(t => t.Date).ToList();
}
