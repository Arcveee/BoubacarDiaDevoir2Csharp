using System.Collections.Generic;
using Transactions.Models;

namespace Transactions.ViewModels
{
    public class CompteDetailsViewModel
    {
        public Compte Compte { get; set; } = null!;
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public string Filter { get; set; } = string.Empty;
        public int Page { get; set; }
        public int TotalPages { get; set; }
    }
}
