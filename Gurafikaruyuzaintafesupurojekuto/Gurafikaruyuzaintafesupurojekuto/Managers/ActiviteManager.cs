using System.Data;
using System.Data.Common;
using Authentification;
using Gurafikaruyuzaintafesupurojekuto.Model;
using MySql.Data.MySqlClient;
using SharedUtils;

namespace Gurafikaruyuzaintafesupurojekuto.Managers;

internal sealed class ActiviteManager
{
    public static ActiviteManager Instance { get; } = new();

    private ActiviteManager()
    {
    }

    public async Task<List<Activite>> GetActivites()
    {
        using var con = new MySqlConnection(DBConnection.DB_INFO);
        using var commande = new MySqlCommand(
            """
            SELECT id_activite, nom, id_categorie, cout_organisation, prix_vente
            FROM activites
            ORDER BY nom
            """, con);

        await con.OpenAsync();
        using DbDataReader lecteur = await commande.ExecuteReaderAsync();
        var activites = new List<Activite>();
        while (await lecteur.ReadAsync())
        {
            activites.Add(new Activite
            {
                IdActivite = Convert.ToUInt32(lecteur["id_activite"]),
                Nom = lecteur.GetString("nom"),
                IdCategorie = Convert.ToUInt32(lecteur["id_categorie"]),
                CoutOrganisation = lecteur.GetDecimal("cout_organisation"),
                PrixVente = lecteur.GetDecimal("prix_vente")
            });
        }

        return activites;
    }

    public async Task<List<CategorieActivite>> GetCategories()
    {
        using var con = new MySqlConnection(DBConnection.DB_INFO);
        using var commande = new MySqlCommand(
            "SELECT id_categorie, nom FROM categories ORDER BY nom", con);

        await con.OpenAsync();
        using DbDataReader lecteur = await commande.ExecuteReaderAsync();
        var categories = new List<CategorieActivite>();
        while (await lecteur.ReadAsync())
            categories.Add(new CategorieActivite(Convert.ToUInt32(lecteur["id_categorie"]), lecteur.GetString("nom")));

        return categories;
    }

    public async Task<bool> CreateActivite(string nom, uint idCategorie, decimal coutOrganisation, decimal prixVente)
    {
        const string messageAcces = "Connectez-vous comme administrateur pour ajouter une activité.";
        var admin = AuthService.Admin ?? throw new UnauthorizedAccessException(messageAcces);

        nom = nom.Trim();
        if (nom.Length == 0 || nom.EnumerateRunes().Count() > 150)
            throw new ArgumentException("Le nom doit contenir de 1 à 150 caractères.");

        ValiderMontant(coutOrganisation, "Le coût d’organisation");
        ValiderMontant(prixVente, "Le prix de vente");

        using var con = new MySqlConnection(DBConnection.DB_INFO);
        using var commande = new MySqlCommand(
            """
            INSERT INTO activites (nom, id_categorie, cout_organisation, prix_vente)
            VALUES (@nom, @idCategorie, @coutOrganisation, @prixVente)
            """, con);
        commande.Parameters.AddWithValue("@nom", nom);
        commande.Parameters.AddWithValue("@idCategorie", idCategorie);
        commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
        commande.Parameters.AddWithValue("@prixVente", prixVente);

        await con.OpenAsync();
        if (AuthService.Admin != admin)
            throw new UnauthorizedAccessException(messageAcces);

        try
        {
            return await commande.ExecuteNonQueryAsync() == 1;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new ArgumentException("Une activité porte déjà ce nom dans cette catégorie.", ex);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            throw new ArgumentException("La catégorie sélectionnée n’est plus disponible.", ex);
        }
    }

    private static void ValiderMontant(decimal montant, string libelle)
    {
        if (montant < 0 || montant > 99_999_999.99m || decimal.Round(montant, 2) != montant)
            throw new ArgumentException($"{libelle} doit être compris entre 0 et 99 999 999,99 avec au plus deux décimales.");
    }
}

internal sealed record CategorieActivite(uint IdCategorie, string Nom);
