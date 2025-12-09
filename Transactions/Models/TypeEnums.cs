namespace Transactions.Models;

public enum TypeCompte
{
    EPARGNE,
    COURANT,
    PROFESSIONNEL
}

public enum StatutCompte
{
    ACTIF,
    BLOQUE,
    FERME
}

public enum TypeTransaction
{
    DEPOT,
    RETRAIT
}
