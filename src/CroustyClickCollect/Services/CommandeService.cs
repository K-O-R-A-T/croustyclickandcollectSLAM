using CroustyClickCollect.Data;
using CroustyClickCollect.Models;

namespace CroustyClickCollect.Services;

/// <summary>
/// Validation d'une commande (sprint 4). Ce service a besoin de la base :
/// il reçoit donc les repositories dans son constructeur.
/// </summary>
public class CommandeService
{
    private readonly ProduitRepository _produits;
    private readonly CommandeRepository _commandes;

    public CommandeService(ProduitRepository produits, CommandeRepository commandes)
    {
        _produits = produits;
        _commandes = commandes;
    }

    public static string GenererCodeRetrait()
    {
        int nombre = Random.Shared.Next(0, 10000);
        return nombre.ToString("D4");
    }

    /// <summary>
    /// Valide le panier : prix recalculés, total, enregistrement en base.
    /// Renvoie la commande enregistrée, ou null si un produit n'est plus disponible.
    /// </summary>
    public Commande Valider(List<LignePanier> panier, int restaurantId, DateTime creneau,
                            string prenom, string telephone)
    {
        foreach (var ligne in panier)
        {
            var produit = _produits.GetParId(ligne.ProduitId);
            if (produit == null || !produit.Actif)
            {
                return null;
            }
            ligne.PrixUnitaire = produit.Prix;
        }

        var commande = new Commande
        {
            RestaurantId = restaurantId,
            DateCreation = DateTime.Now,
            CreneauRetrait = creneau,
            Etat = EtatCommande.Recue,
            CodeRetrait = GenererCodeRetrait(),
            PrenomClient = prenom,
            TelephoneClient = telephone,
            Total = PanierService.CalculerTotal(panier)
        };
        commande.Id = _commandes.Enregistrer(commande, panier);
        return commande;
    }
}