using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Transactions.Models;
using Transactions.ViewModels;

namespace Transactions.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static List<Compte>? _seedAccounts;

    private static void EnsureSeedData()
    {
        if (_seedAccounts != null) return;

        var a1 = new Compte
        {
            NumeroCompte = "C00123456",
            Titulaire = "Amadou Diallo",
            Type = TypeCompte.EPARGNE,
            SoldeActuel = 1250000,
            DateCreation = new DateTime(2023,3,15),
            Statut = StatutCompte.BLOQUE,
            DateDeblocage = new DateTime(2023,4,15)
        };

        a1.Transactions.AddRange(new[] {
            new Transaction{ Id="T00123", Date=new DateTime(2023,4,10), Type=TypeTransaction.DEPOT, Montant=250000, SoldeApres=1250000, Description="Dépôt mensuel"},
            new Transaction{ Id="T00122", Date=new DateTime(2023,4,5), Type=TypeTransaction.DEPOT, Montant=500000, SoldeApres=1000000, Description="Virement salaire"},
            new Transaction{ Id="T00121", Date=new DateTime(2023,3,28), Type=TypeTransaction.RETRAIT, Montant=100000, SoldeApres=500000, Description="Retrait guichet"},
            new Transaction{ Id="T00120", Date=new DateTime(2023,3,20), Type=TypeTransaction.RETRAIT, Montant=150000, SoldeApres=600000, Description="Paiement loyer"},
            new Transaction{ Id="T00119", Date=new DateTime(2023,3,15), Type=TypeTransaction.DEPOT, Montant=750000, SoldeApres=750000, Description="Dépôt initial"},
            new Transaction{ Id="T00118", Date=new DateTime(2023,2,10), Type=TypeTransaction.RETRAIT, Montant=50000, SoldeApres=700000, Description="Achat"},
            new Transaction{ Id="T00117", Date=new DateTime(2023,1,5), Type=TypeTransaction.DEPOT, Montant=100000, SoldeApres=750000, Description="Petit dépôt"},
            new Transaction{ Id="T00116", Date=new DateTime(2022,12,20), Type=TypeTransaction.RETRAIT, Montant=25000, SoldeApres=650000, Description="Retrait carte"}
        });

        var a2 = new Compte
        {
            NumeroCompte = "C00200001",
            Titulaire = "Awa Ndiaye",
            Type = TypeCompte.COURANT,
            SoldeActuel = 500000,
            DateCreation = new DateTime(2022,6,1),
            Statut = StatutCompte.ACTIF
        };
        a2.Transactions.AddRange(new[] {
            new Transaction{ Id="T00213", Date=DateTime.Now.AddDays(-1), Type=TypeTransaction.DEPOT, Montant=150000, SoldeApres=500000, Description="Salaire"},
            new Transaction{ Id="T00212", Date=DateTime.Now.AddDays(-3), Type=TypeTransaction.RETRAIT, Montant=25000, SoldeApres=350000, Description="Achat"},
            new Transaction{ Id="T00211", Date=DateTime.Now.AddDays(-7), Type=TypeTransaction.DEPOT, Montant=100000, SoldeApres=375000, Description="Virement"},
            new Transaction{ Id="T00210", Date=DateTime.Now.AddDays(-10), Type=TypeTransaction.RETRAIT, Montant=50000, SoldeApres=275000, Description="Paiement"},
            new Transaction{ Id="T00209", Date=DateTime.Now.AddDays(-14), Type=TypeTransaction.DEPOT, Montant=200000, SoldeApres=325000, Description="Remboursement"},
            new Transaction{ Id="T00208", Date=DateTime.Now.AddDays(-20), Type=TypeTransaction.RETRAIT, Montant=30000, SoldeApres=125000, Description="Retrait guichet"},
            new Transaction{ Id="T00207", Date=DateTime.Now.AddDays(-30), Type=TypeTransaction.DEPOT, Montant=50000, SoldeApres=155000, Description="Petit dépôt"},
            new Transaction{ Id="T00206", Date=DateTime.Now.AddDays(-40), Type=TypeTransaction.RETRAIT, Montant=10000, SoldeApres=105000, Description="Petit retrait"},
            new Transaction{ Id="T00205", Date=DateTime.Now.AddDays(-50), Type=TypeTransaction.DEPOT, Montant=25000, SoldeApres=115000, Description="Dépôt"},
            new Transaction{ Id="T00204", Date=DateTime.Now.AddDays(-60), Type=TypeTransaction.RETRAIT, Montant=45000, SoldeApres=90000, Description="Paiement"},
            new Transaction{ Id="T00203", Date=DateTime.Now.AddDays(-75), Type=TypeTransaction.DEPOT, Montant=30000, SoldeApres=135000, Description="Virement"},
            new Transaction{ Id="T00202", Date=DateTime.Now.AddDays(-90), Type=TypeTransaction.RETRAIT, Montant=15000, SoldeApres=105000, Description="Retrait"},
            new Transaction{ Id="T00201", Date=DateTime.Now.AddDays(-120), Type=TypeTransaction.DEPOT, Montant=200000, SoldeApres=120000, Description="Virement initial"}
        });

        var a3 = new Compte
        {
            NumeroCompte = "C00300002",
            Titulaire = "Mamadou Cisse",
            Type = TypeCompte.PROFESSIONNEL,
            SoldeActuel = 750000,
            DateCreation = new DateTime(2021,11,10),
            Statut = StatutCompte.ACTIF
        };
        a3.Transactions.AddRange(new[] {
            new Transaction{ Id="T00312", Date=DateTime.Now.AddDays(-2), Type=TypeTransaction.DEPOT, Montant=300000, SoldeApres=750000, Description="Facture client"},
            new Transaction{ Id="T00311", Date=DateTime.Now.AddDays(-5), Type=TypeTransaction.RETRAIT, Montant=80000, SoldeApres=450000, Description="Salaire"},
            new Transaction{ Id="T00310", Date=DateTime.Now.AddDays(-9), Type=TypeTransaction.DEPOT, Montant=150000, SoldeApres=530000, Description="Virement"},
            new Transaction{ Id="T00309", Date=DateTime.Now.AddDays(-15), Type=TypeTransaction.RETRAIT, Montant=25000, SoldeApres=380000, Description="Frais"},
            new Transaction{ Id="T00308", Date=DateTime.Now.AddDays(-20), Type=TypeTransaction.DEPOT, Montant=50000, SoldeApres=405000, Description="Paiement"},
            new Transaction{ Id="T00307", Date=DateTime.Now.AddDays(-30), Type=TypeTransaction.RETRAIT, Montant=100000, SoldeApres=355000, Description="Achat matériel"},
            new Transaction{ Id="T00306", Date=DateTime.Now.AddDays(-40), Type=TypeTransaction.DEPOT, Montant=120000, SoldeApres=455000, Description="Encaissement"},
            new Transaction{ Id="T00305", Date=DateTime.Now.AddDays(-50), Type=TypeTransaction.RETRAIT, Montant=30000, SoldeApres=335000, Description="Remboursement"},
            new Transaction{ Id="T00304", Date=DateTime.Now.AddDays(-60), Type=TypeTransaction.DEPOT, Montant=70000, SoldeApres=365000, Description="Virement"},
            new Transaction{ Id="T00303", Date=DateTime.Now.AddDays(-80), Type=TypeTransaction.RETRAIT, Montant=20000, SoldeApres=295000, Description="Frais bancaires"},
            new Transaction{ Id="T00302", Date=DateTime.Now.AddDays(-100), Type=TypeTransaction.DEPOT, Montant=25000, SoldeApres=315000, Description="Petit dépôt"},
            new Transaction{ Id="T00301", Date=DateTime.Now.AddDays(-130), Type=TypeTransaction.RETRAIT, Montant=15000, SoldeApres=290000, Description="Retrait"}
        });

        var a4 = new Compte
        {
            NumeroCompte = "C00400003",
            Titulaire = "Fatou Ndiaye",
            Type = TypeCompte.COURANT,
            SoldeActuel = 300000,
            DateCreation = new DateTime(2020,5,20),
            Statut = StatutCompte.ACTIF
        };
        a4.Transactions.AddRange(new[] {
            new Transaction{ Id="T00415", Date=DateTime.Now.AddDays(-1), Type=TypeTransaction.RETRAIT, Montant=40000, SoldeApres=300000, Description="Retrait ATM"},
            new Transaction{ Id="T00414", Date=DateTime.Now.AddDays(-4), Type=TypeTransaction.DEPOT, Montant=60000, SoldeApres=340000, Description="Virement"},
            new Transaction{ Id="T00413", Date=DateTime.Now.AddDays(-8), Type=TypeTransaction.RETRAIT, Montant=20000, SoldeApres=280000, Description="Paiement"},
            new Transaction{ Id="T00412", Date=DateTime.Now.AddDays(-12), Type=TypeTransaction.RETRAIT, Montant=15000, SoldeApres=300000, Description="Retrait"},
            new Transaction{ Id="T00411", Date=DateTime.Now.AddDays(-18), Type=TypeTransaction.DEPOT, Montant=50000, SoldeApres=315000, Description="Dépôt"},
            new Transaction{ Id="T00410", Date=DateTime.Now.AddDays(-25), Type=TypeTransaction.DEPOT, Montant=25000, SoldeApres=265000, Description="Virement"},
            new Transaction{ Id="T00409", Date=DateTime.Now.AddDays(-35), Type=TypeTransaction.RETRAIT, Montant=5000, SoldeApres=240000, Description="Petit retrait"},
            new Transaction{ Id="T00408", Date=DateTime.Now.AddDays(-45), Type=TypeTransaction.DEPOT, Montant=30000, SoldeApres=245000, Description="Encaissement"},
            new Transaction{ Id="T00407", Date=DateTime.Now.AddDays(-60), Type=TypeTransaction.RETRAIT, Montant=10000, SoldeApres=215000, Description="Paiement"},
            new Transaction{ Id="T00406", Date=DateTime.Now.AddDays(-75), Type=TypeTransaction.DEPOT, Montant=20000, SoldeApres=225000, Description="Dépôt"},
            new Transaction{ Id="T00405", Date=DateTime.Now.AddDays(-90), Type=TypeTransaction.RETRAIT, Montant=15000, SoldeApres=205000, Description="Retrait"},
            new Transaction{ Id="T00404", Date=DateTime.Now.AddDays(-120), Type=TypeTransaction.DEPOT, Montant=50000, SoldeApres=220000, Description="Virement"},
            new Transaction{ Id="T00403", Date=DateTime.Now.AddDays(-150), Type=TypeTransaction.RETRAIT, Montant=20000, SoldeApres=170000, Description="Paiement"},
            new Transaction{ Id="T00402", Date=DateTime.Now.AddDays(-180), Type=TypeTransaction.DEPOT, Montant=30000, SoldeApres=190000, Description="Dépôt"},
            new Transaction{ Id="T00401", Date=DateTime.Now.AddDays(-200), Type=TypeTransaction.RETRAIT, Montant=10000, SoldeApres=160000, Description="Retrait"}
        });

        var a5 = new Compte
        {
            NumeroCompte = "C00500004",
            Titulaire = "Koumba Sarr",
            Type = TypeCompte.EPARGNE,
            SoldeActuel = 1200000,
            DateCreation = new DateTime(2019,8,2),
            Statut = StatutCompte.ACTIF
        };
        a5.Transactions.AddRange(new[] {
            new Transaction{ Id="T00512", Date=DateTime.Now.AddDays(-3), Type=TypeTransaction.DEPOT, Montant=100000, SoldeApres=1200000, Description="Virement salaire"},
            new Transaction{ Id="T00511", Date=DateTime.Now.AddDays(-10), Type=TypeTransaction.DEPOT, Montant=50000, SoldeApres=1100000, Description="Dépôt"},
            new Transaction{ Id="T00510", Date=DateTime.Now.AddDays(-20), Type=TypeTransaction.DEPOT, Montant=20000, SoldeApres=1050000, Description="Epargne mensuelle"},
            new Transaction{ Id="T00509", Date=DateTime.Now.AddDays(-40), Type=TypeTransaction.RETRAIT, Montant=30000, SoldeApres=1030000, Description="Retrait"},
            new Transaction{ Id="T00508", Date=DateTime.Now.AddDays(-60), Type=TypeTransaction.DEPOT, Montant=15000, SoldeApres=1060000, Description="Dépôt"},
            new Transaction{ Id="T00507", Date=DateTime.Now.AddDays(-80), Type=TypeTransaction.RETRAIT, Montant=25000, SoldeApres=1045000, Description="Paiement"},
            new Transaction{ Id="T00506", Date=DateTime.Now.AddDays(-100), Type=TypeTransaction.DEPOT, Montant=30000, SoldeApres=1070000, Description="Epargne"},
            new Transaction{ Id="T00505", Date=DateTime.Now.AddDays(-130), Type=TypeTransaction.DEPOT, Montant=20000, SoldeApres=1040000, Description="Virement"},
            new Transaction{ Id="T00504", Date=DateTime.Now.AddDays(-160), Type=TypeTransaction.RETRAIT, Montant=50000, SoldeApres=1020000, Description="Retrait"},
            new Transaction{ Id="T00503", Date=DateTime.Now.AddDays(-190), Type=TypeTransaction.DEPOT, Montant=40000, SoldeApres=1070000, Description="Dépôt"},
            new Transaction{ Id="T00502", Date=DateTime.Now.AddDays(-220), Type=TypeTransaction.RETRAIT, Montant=10000, SoldeApres=1030000, Description="Retrait"},
            new Transaction{ Id="T00501", Date=DateTime.Now.AddMonths(-2), Type=TypeTransaction.DEPOT, Montant=200000, SoldeApres=1200000, Description="Epargne"}
        });

        _seedAccounts = new List<Compte> { a1, a2, a3, a4, a5 };
    }

    public IActionResult Details(string numeroCompte, int page=1, string? filter=null)
    {
        EnsureSeedData();
        if (string.IsNullOrWhiteSpace(numeroCompte)) return RedirectToAction("Index");

        var compte = _seedAccounts!.FirstOrDefault(c => c.NumeroCompte.Equals(numeroCompte, StringComparison.OrdinalIgnoreCase));
        if (compte == null) return NotFound($"Compte {numeroCompte} introuvable.");

        // apply filter
        var transactions = compte.GetTransactions().AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter))
        {
            if (Enum.TryParse<TypeTransaction>(filter, out var ft))
            {
                transactions = transactions.Where(t => t.Type == ft).AsQueryable();
            }
        }

        const int pageSize = 5;
        var total = transactions.Count();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        var items = transactions.Skip((page-1)*pageSize).Take(pageSize).ToList();

        var model = new CompteDetailsViewModel
        {
            Compte = compte,
            Transactions = items,
            Filter = filter ?? string.Empty,
            Page = page,
            TotalPages = totalPages
        };

        ViewData["ShowBackButton"] = true;
        ViewData["PageLeftText"] = "Details du compte";

        return View(model);
    }
}
