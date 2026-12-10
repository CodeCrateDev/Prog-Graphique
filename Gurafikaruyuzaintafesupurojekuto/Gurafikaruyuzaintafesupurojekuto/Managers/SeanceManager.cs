using System.Data;
using System.Data.Common;
using Gurafikaruyuzaintafesupurojekuto.Model;
using MySql.Data.MySqlClient;
using SharedUtils;

namespace Gurafikaruyuzaintafesupurojekuto.Managers;

internal sealed class SeanceManager
{
    public static SeanceManager Instance { get; } = new();

    private SeanceManager()
    {
    }

    public async Task<List<Seance>> GetSeances(uint idActivite)
    {
        using var con = new MySqlConnection(DBConnection.DB_INFO);
        using var commande = new MySqlCommand(
            """
            SELECT id_seance, id_activite, date_debut, date_fin,
                   places_max, places_occupees, places_disponibles
            FROM seances
            WHERE id_activite = @idActivite
            ORDER BY date_debut
            """, con);
        commande.Parameters.AddWithValue("@idActivite", idActivite);

        await con.OpenAsync();
        using DbDataReader lecteur = await commande.ExecuteReaderAsync();
        var seances = new List<Seance>();
        while (await lecteur.ReadAsync())
            seances.Add(LireSeance(lecteur));

        return seances;
    }

    public async Task<DetailSeance?> GetDetailSeance(uint idSeance)
    {
        using var con = new MySqlConnection(DBConnection.DB_INFO);
        using var commande = new MySqlCommand(
            """
            SELECT s.id_seance, s.id_activite, s.date_debut, s.date_fin,
                   s.places_max, s.places_occupees, s.places_disponibles,
                   a.nom AS activite, m.prenom, m.nom
            FROM seances s
            INNER JOIN activites a ON a.id_activite = s.id_activite
            LEFT JOIN participations p ON p.id_seance = s.id_seance
            LEFT JOIN adherants m ON m.num_adherant = p.num_adherant
            WHERE s.id_seance = @idSeance
            ORDER BY m.nom, m.prenom, p.num_adherant
            """, con);
        commande.Parameters.AddWithValue("@idSeance", idSeance);

        await con.OpenAsync();
        using DbDataReader lecteur = await commande.ExecuteReaderAsync();
        if (!await lecteur.ReadAsync())
            return null;

        var seance = LireSeance(lecteur);
        var activite = lecteur.GetString("activite");
        var participants = new List<string>();
        do
        {
            if (!lecteur.IsDBNull(lecteur.GetOrdinal("prenom")))
                participants.Add($"{lecteur.GetString("prenom")} {lecteur.GetString("nom")}");
        }
        while (await lecteur.ReadAsync());

        return new DetailSeance(seance, activite, participants);
    }

    private static Seance LireSeance(DbDataReader lecteur) => new()
    {
        IdSeance = Convert.ToUInt32(lecteur["id_seance"]),
        IdActivite = Convert.ToUInt32(lecteur["id_activite"]),
        DateDebut = lecteur.GetDateTime("date_debut"),
        DateFin = lecteur.GetDateTime("date_fin"),
        PlacesMax = Convert.ToUInt32(lecteur["places_max"]),
        PlacesOccupees = Convert.ToUInt32(lecteur["places_occupees"]),
        PlacesDisponibles = Convert.ToInt64(lecteur["places_disponibles"])
    };
}

internal sealed record DetailSeance(Seance Seance, string Activite, IReadOnlyList<string> Participants);
