using System.Data.Common;
using MySql.Data.MySqlClient;
using SharedUtils;

namespace Gurafikaruyuzaintafesupurojekuto.Managers;

internal sealed class StatManager
{
    public static StatManager Instance { get; } = new();

    private StatManager()
    {
    }

    public async Task<Statistiques> FetchAllStats()
    {
        using var connection = new MySqlConnection(DBConnection.DB_INFO);
        await connection.OpenAsync();

        var participantsActifs = await LireAsync(connection, """
            SELECT prenom, nom, nombre_seances
            FROM v_participant_plus_actif
            ORDER BY nom, prenom, num_adherant
            """, row => new ParticipantActif(LireNom(row), row.GetInt64(2)));

        var prixMoyens = await LireAsync(connection, """
            SELECT prenom, nom, num_adherant, activite, nombre_seances, prix_moyen
            FROM v_prix_moyen_par_participant_activite
            ORDER BY nom, prenom, num_adherant, activite, id_activite
            """, row => new PrixMoyen(LireNom(row), row.GetString(2), row.GetString(3),
                row.GetInt64(4), row.GetDecimal(5)));

        var notes = await LireAsync(connection, """
            SELECT prenom, nom, num_adherant, activite, id_seance, date_debut, note_appreciation
            FROM v_notes_par_activite
            ORDER BY activite, id_activite, date_debut DESC, id_seance, nom, prenom, num_adherant
            """, row => new NoteActivite(LireNom(row), row.GetString(2), row.GetString(3),
                row.GetInt64(4), row.GetDateTime(5), row.GetDecimal(6)));

        var moyenneGlobale = await LireAsync(connection, """
            SELECT nombre_notes, moyenne_globale
            FROM v_moyenne_notes_toutes_activites
            """, row => new MoyenneNotes(row.GetInt64(0), row.IsDBNull(1) ? null : row.GetDecimal(1)));

        var participantsParActivite = await LireAsync(connection, """
            SELECT activite, nombre_participants, nombre_inscriptions, nombre_seances
            FROM v_nombre_participants_par_activite
            ORDER BY activite, id_activite
            """, row => new ParticipationActivite(row.GetString(0), row.GetInt64(1),
                row.GetInt64(2), row.GetInt64(3)));

        var participantsParMois = await LireAsync(connection, """
            SELECT annee, mois, nombre_seances, moyenne_participants
            FROM v_nombre_participants_moyen_par_mois
            ORDER BY annee DESC, mois DESC
            """, row => new ParticipationMois(row.GetInt32(0), row.GetInt32(1),
                row.GetInt64(2), row.GetDecimal(3)));

        return new Statistiques(participantsActifs, prixMoyens, notes, moyenneGlobale.Single(),
            participantsParActivite, participantsParMois);
    }

    private static async Task<List<T>> LireAsync<T>(
        MySqlConnection connection, string sql, Func<DbDataReader, T> lire)
    {
        using var command = new MySqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();
        var resultats = new List<T>();
        while (await reader.ReadAsync())
            resultats.Add(lire(reader));

        return resultats;
    }

    private static string LireNom(DbDataReader row) => $"{row.GetString(0)} {row.GetString(1)}";
}

internal sealed record Statistiques(
    IReadOnlyList<ParticipantActif> ParticipantsActifs,
    IReadOnlyList<PrixMoyen> PrixMoyens,
    IReadOnlyList<NoteActivite> Notes,
    MoyenneNotes MoyenneGlobale,
    IReadOnlyList<ParticipationActivite> ParticipantsParActivite,
    IReadOnlyList<ParticipationMois> ParticipantsParMois);

internal sealed record ParticipantActif(string Nom, long NombreSeances);
internal sealed record PrixMoyen(string Nom, string NumeroAdherent, string Activite, long NombreSeances, decimal Prix);
internal sealed record NoteActivite(string Nom, string NumeroAdherent, string Activite, long IdSeance, DateTime Date, decimal Note);
internal sealed record MoyenneNotes(long NombreNotes, decimal? Moyenne);
internal sealed record ParticipationActivite(string Activite, long Participants, long Inscriptions, long NombreSeances);
internal sealed record ParticipationMois(int Annee, int Mois, long NombreSeances, decimal MoyenneParticipants);
