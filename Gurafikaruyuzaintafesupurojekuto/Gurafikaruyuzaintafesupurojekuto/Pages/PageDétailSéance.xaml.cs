using Authentification;
using Gurafikaruyuzaintafesupurojekuto.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
using SharedUtils;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageDétailSéance : Page
    {
        private Seance? _seance;
        private readonly ObservableCollection<string> _participants = new();

        public PageDétailSéance()
        {
            InitializeComponent();
            ParticipantsListView.ItemsSource = _participants;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Seance seance)
            {
                _seance = null;
                DetailsPanel.Visibility = Visibility.Collapsed;
                ParticiperButton.Visibility = Visibility.Collapsed;

                MessageTextBlock.Text =
                    "Les détails de cette séance ne sont pas disponibles.";
                MessageTextBlock.Visibility = Visibility.Visible;
                return;
            }

            _seance = seance;
            MessageTextBlock.Visibility = Visibility.Collapsed;
            DetailsPanel.Visibility = Visibility.Visible;

            AfficherDetails();

            ParticiperButton.Visibility = AuthService.Adherant is null
                ? Visibility.Collapsed
                : Visibility.Visible;

            _ = ChargerParticipantsAsync(seance.IdSeance);
        }

        private void AfficherDetails()
        {
            if (_seance is null)
                return;

            ActiviteTextBlock.Text = $"Séance #{_seance.IdSeance}";
            IdentifiantsTextBlock.Text =
                $"Activité #{_seance.IdActivite} — Séance #{_seance.IdSeance}";
            DebutTextBlock.Text =
                $"Début : {_seance.DateDebut:dd/MM/yyyy HH:mm}";
            FinTextBlock.Text =
                $"Fin : {_seance.DateFin:dd/MM/yyyy HH:mm}";
            PlacesMaxTextBlock.Text =
                $"Places maximum : {_seance.PlacesMax}";
            PlacesOccupeesTextBlock.Text =
                $"Places occupées : {_seance.PlacesOccupees}";

            long placesDisponibles =
                (long)_seance.PlacesMax - _seance.PlacesOccupees;

            if (placesDisponibles < 0)
                placesDisponibles = 0;

            _seance.PlacesDisponibles = placesDisponibles;

            PlacesDisponiblesTextBlock.Text =
                $"Places disponibles : {placesDisponibles}";
            ParticiperButton.IsEnabled = placesDisponibles > 0;
        }

        private async Task ChargerParticipantsAsync(uint idSeance)
        {
            _participants.Clear();

            const string sql = """
                SELECT a.nom, a.prenom
                FROM participations p
                INNER JOIN adherants a
                    ON a.num_adherant = p.num_adherant
                WHERE p.id_seance = @idSeance
                ORDER BY a.nom, a.prenom;
                """;

            try
            {
                using var connexion =
                    new MySqlConnection(DBConnection.DB_INFO);

                await connexion.OpenAsync();

                using var commande = new MySqlCommand(sql, connexion);
                commande.Parameters.AddWithValue("@idSeance", idSeance);

                using var lecteur = await commande.ExecuteReaderAsync();

                while (await lecteur.ReadAsync())
                {
                    string nom = lecteur["nom"]?.ToString() ?? "";
                    string prenom = lecteur["prenom"]?.ToString() ?? "";
                    _participants.Add($"{prenom} {nom}".Trim());
                }

                if (_participants.Count == 0)
                {
                    _participants.Add(
                        "Aucun adhérent n’est inscrit pour le moment.");
                }
            }
            catch (Exception)
            {
                _participants.Clear();
                _participants.Add(
                    "Impossible de charger les participants.");
            }
        }

        private async void ParticiperButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_seance is null)
                return;

            var adherant = AuthService.Adherant;

            if (adherant is null)
            {
                AfficherMessageParticipation(
                    "Connecte-toi avec un compte adhérent pour participer.");
                return;
            }

            ParticiperButton.IsEnabled = false;

            try
            {
                using var connexion =
                    new MySqlConnection(DBConnection.DB_INFO);

                await connexion.OpenAsync();

                using var transaction =
                    await connexion.BeginTransactionAsync();

                const string sqlVerifierInscription = """
                    SELECT COUNT(*)
                    FROM participations p
                    INNER JOIN seances s
                        ON s.id_seance = p.id_seance
                    WHERE p.num_adherant = @numero
                      AND s.id_activite = @idActivite;
                    """;

                using (var verifier = new MySqlCommand(
                    sqlVerifierInscription, connexion, transaction))
                {
                    verifier.Parameters.AddWithValue(
                        "@numero", adherant.Numero);
                    verifier.Parameters.AddWithValue(
                        "@idActivite", _seance.IdActivite);

                    object? resultat = await verifier.ExecuteScalarAsync();

                    if (Convert.ToInt64(resultat) > 0)
                    {
                        await transaction.RollbackAsync();
                        AfficherMessageParticipation(
                            "Tu es déjà inscrit à une séance de cette activité.");
                        return;
                    }
                }

                const string sqlReserverPlace = """
                    UPDATE seances
                    SET places_occupees = places_occupees + 1
                    WHERE id_seance = @idSeance
                      AND places_occupees < places_max;
                    """;

                using (var reserver = new MySqlCommand(
                    sqlReserverPlace, connexion, transaction))
                {
                    reserver.Parameters.AddWithValue(
                        "@idSeance", _seance.IdSeance);

                    int lignesModifiees =
                        await reserver.ExecuteNonQueryAsync();

                    if (lignesModifiees == 0)
                    {
                        await transaction.RollbackAsync();
                        AfficherMessageParticipation(
                            "Désolé, il ne reste plus de places.");
                        return;
                    }
                }

                const string sqlInscription = """
                    INSERT INTO participations
                        (num_adherant, id_seance)
                    VALUES
                        (@numero, @idSeance);
                    """;

                using (var inscription = new MySqlCommand(
                    sqlInscription, connexion, transaction))
                {
                    inscription.Parameters.AddWithValue(
                        "@numero", adherant.Numero);
                    inscription.Parameters.AddWithValue(
                        "@idSeance", _seance.IdSeance);

                    await inscription.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                _seance.PlacesOccupees++;
                AfficherDetails();

                AfficherMessageParticipation(
                    "Ton inscription à cette séance est confirmée.");

                await ChargerParticipantsAsync(_seance.IdSeance);
            }
            catch (Exception)
            {
                AfficherMessageParticipation(
                    "L’inscription a échoué. Vérifie la connexion à la base de données.");
            }
            finally
            {
                if (_seance is not null)
                {
                    ParticiperButton.IsEnabled =
                        _seance.PlacesDisponibles > 0;
                }
            }
        }

        private void AfficherMessageParticipation(string message)
        {
            ParticipationMessageTextBlock.Text = message;
            ParticipationMessageTextBlock.Visibility = Visibility.Visible;
        }

        private void RetourButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (Frame?.CanGoBack == true)
                Frame.GoBack();
        }
    }
}