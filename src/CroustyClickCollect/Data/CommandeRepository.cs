using CroustyClickCollect.Models;
using Dapper;

namespace CroustyClickCollect.Data;

/// <summary>
/// Toutes les requêtes SQL qui concernent les commandes.
/// </summary>
public class CommandeRepository
{
    private readonly BaseDeDonnees _bdd;

    public CommandeRepository(BaseDeDonnees bdd)
    {
        _bdd = bdd;
    }

    /// <summary>
    /// Enregistre la commande et ses lignes. Renvoie le numéro (id) de la commande créée.
    /// </summary>
    public int Enregistrer(Commande commande, List<LignePanier> lignes)
    {
        using var connexion = _bdd.CreerConnexion();

        string sqlCommande = @"
            INSERT INTO commande (restaurant_id, date_creation, creneau_retrait, etat, code_retrait, prenom_client, telephone_client, total)
            VALUES (@RestaurantId, @DateCreation, @CreneauRetrait, @Etat, @CodeRetrait, @PrenomClient, @TelephoneClient, @Total);
            SELECT LAST_INSERT_ID();";

        int commandeId = connexion.ExecuteScalar<int>(sqlCommande, commande);

        string sqlLigne = @"
            INSERT INTO ligne_commande (commande_id, produit_id, sauce_id, quantite, prix_unitaire)
            VALUES (@CommandeId, @ProduitId, @SauceId, @Quantite, @PrixUnitaire);";

        foreach (LignePanier ligne in lignes)
        {
            connexion.Execute(sqlLigne, new
            {
                CommandeId = commandeId,
                ligne.ProduitId,
                ligne.SauceId,
                ligne.Quantite,
                ligne.PrixUnitaire
            });
        }

        return commandeId;
    }

    // EXEMPLE COMPLET : lire une commande à partir de son numéro.
    public Commande GetParId(int id)
    {
        using var connexion = _bdd.CreerConnexion();
        string sql = "SELECT * FROM commande WHERE id = @id";
        return connexion.QuerySingleOrDefault<Commande>(sql, new { id = id });
    }

    // EXEMPLE COMPLET : lire les articles d'une commande, avec une JOINTURE.
    // LEFT JOIN sur la sauce : la ligne est gardée même s'il n'y a pas de sauce.
    // « AS produit » renomme la colonne pour qu'elle remplisse la propriété Produit.
    public List<LigneCommande> GetLignes(int commandeId)
    {
        using var connexion = _bdd.CreerConnexion();
        string sql = @"SELECT p.libelle AS produit, s.libelle AS sauce,
                              l.quantite, l.prix_unitaire
                       FROM ligne_commande l
                       JOIN produit p ON p.id = l.produit_id
                       LEFT JOIN sauce s ON s.id = l.sauce_id
                       WHERE l.commande_id = @commandeId
                       ORDER BY l.id";
        return connexion.Query<LigneCommande>(sql, new { commandeId = commandeId }).ToList();
    }

    /// <summary>
    /// Annule la commande (C8) uniquement si le code est bon et qu'elle est encore à l'état « Reçue ».
    /// </summary>
    public bool AnnulerSiRecue(int id, string codeRetrait)
    {
        using var connexion = _bdd.CreerConnexion();
        string sql = @"UPDATE commande
                       SET etat = @nouvelEtat
                       WHERE id = @id
                         AND code_retrait = @codeRetrait
                         AND etat = @etatRecue";
        int lignesModifiees = connexion.Execute(sql, new
        {
            nouvelEtat = EtatCommande.Annulee,
            id = id,
            codeRetrait = codeRetrait,
            etatRecue = EtatCommande.Recue
        });
        return lignesModifiees > 0;
    }

    public List<Commande> GetDuJour(int restaurantId)
    {
        // TODO S5-03 (sprint 5) : lire les commandes du jour d'un restaurant (écran cuisine).
        //   Consigne : commandes du restaurant reçu, dont le créneau de retrait est
        //              aujourd'hui, triées par créneau (la plus proche en premier).
        //   Indice   : en SQL, DATE(creneau_retrait) = CURDATE() garde « aujourd'hui ».
        return new List<Commande>();
    }

    public void ChangerEtat(int commandeId, string nouvelEtat)
    {
        // TODO S5-06 (sprint 5) : enregistrer le nouvel état d'une commande.
        //   Consigne : modifier la colonne « etat » de la commande reçue.
        //   Indice   : une requête UPDATE paramétrée, exécutée avec connexion.Execute(sql, ...).
    }

    /// <summary>
    /// Renvoie l'état de la commande, ou null si le numéro ou le code de retrait est faux.
    /// </summary>
    public string GetEtat(int commandeId, string codeRetrait)
    {
        using var connexion = _bdd.CreerConnexion();
        string sql = "SELECT etat FROM commande WHERE id = @commandeId AND code_retrait = @codeRetrait";
        return connexion.QuerySingleOrDefault<string>(sql, new { commandeId = commandeId, codeRetrait = codeRetrait });
    }
}