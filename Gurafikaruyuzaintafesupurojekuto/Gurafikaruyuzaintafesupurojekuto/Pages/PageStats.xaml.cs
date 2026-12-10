using System.Globalization;
using Gurafikaruyuzaintafesupurojekuto.Managers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;

namespace Gurafikaruyuzaintafesupurojekuto.Pages;

public sealed partial class PageStats : Page
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("fr-CA");

    public PageStats()
    {
        InitializeComponent();
    }

    private async void ChargerStatistiques(object sender, RoutedEventArgs e)
    {
        if (Actualiser.IsEnabled == false)
            return;

        Actualiser.IsEnabled = false;
        ContenuStatistiques.Visibility = Visibility.Collapsed;
        EtatChargement.Text = "Chargement des statistiques…";
        EtatChargement.Visibility = Visibility.Visible;

        try
        {
            var statistiques = await StatManager.Instance.FetchAllStats();
            AfficherStatistiques(statistiques);
            EtatChargement.Visibility = Visibility.Collapsed;
            ContenuStatistiques.Visibility = Visibility.Visible;
        }
        catch (MySqlException)
        {
            EtatChargement.Text = "Impossible de charger les statistiques. Réessayez avec le bouton Actualiser.";
        }
        catch (TimeoutException)
        {
            EtatChargement.Text = "Le chargement a pris trop de temps. Réessayez avec le bouton Actualiser.";
        }
        finally
        {
            Actualiser.IsEnabled = true;
        }
    }

    private void AfficherStatistiques(Statistiques statistiques)
    {
        MaximumSeances.Text = (statistiques.ParticipantsActifs.FirstOrDefault()?.NombreSeances ?? 0).ToString("N0", Culture);
        ParticipantsActifs.Text = statistiques.ParticipantsActifs.Count == 0
            ? "Aucune participation"
            : string.Join(", ", statistiques.ParticipantsActifs.Select(participant => participant.Nom));

        MoyenneGlobale.Text = statistiques.MoyenneGlobale.Moyenne == null
            ? "Aucune note"
            : $"{statistiques.MoyenneGlobale.Moyenne.Value.ToString("N2", Culture)} / 10";
        NombreNotes.Text = statistiques.MoyenneGlobale.NombreNotes == 1
            ? "1 note"
            : $"{statistiques.MoyenneGlobale.NombreNotes.ToString("N0", Culture)} notes";

        PrixMoyens.ItemsSource = AvecMessageVide(statistiques.PrixMoyens.Select(prix => new LigneStatistique(
            $"{prix.Nom} ({prix.NumeroAdherent}) · {prix.Activite}",
            $"Prix moyen {prix.Prix.ToString("C", Culture)} · {Quantite(prix.NombreSeances, "séance", "séances")}")),
            "Aucun prix moyen disponible.");

        NotesActivites.ItemsSource = AvecMessageVide(statistiques.Notes.Select(note => new LigneStatistique(
            $"{note.Activite} · {note.Note.ToString("N2", Culture)} / 10",
            $"{note.Nom} ({note.NumeroAdherent}) · Séance {note.IdSeance} du {note.Date.ToString("d MMMM yyyy", Culture)}")),
            "Aucune note d’appréciation enregistrée.");

        ParticipantsActivites.ItemsSource = AvecMessageVide(statistiques.ParticipantsParActivite.Select(
            activite => new LigneStatistique(activite.Activite,
                $"{Quantite(activite.Participants, "participant distinct", "participants distincts")} · " +
                $"{Quantite(activite.Inscriptions, "inscription", "inscriptions")} · " +
                Quantite(activite.NombreSeances, "séance", "séances"))), "Aucune activité enregistrée.");

        ParticipantsMois.ItemsSource = AvecMessageVide(statistiques.ParticipantsParMois.Select(mois => new LigneStatistique(
            new DateTime(mois.Annee, mois.Mois, 1).ToString("MMMM yyyy", Culture),
            $"Moyenne de {mois.MoyenneParticipants.ToString("N2", Culture)} participants par séance · " +
            Quantite(mois.NombreSeances, "séance", "séances"))), "Aucune séance enregistrée.");
    }

    private static LigneStatistique[] AvecMessageVide(IEnumerable<LigneStatistique> lignes, string message)
        => lignes.DefaultIfEmpty(new LigneStatistique(message, string.Empty)).ToArray();

    private static string Quantite(long nombre, string singulier, string pluriel)
        => $"{nombre.ToString("N0", Culture)} {(nombre == 1 ? singulier : pluriel)}";
}

internal sealed record LigneStatistique(string Titre, string Detail);
