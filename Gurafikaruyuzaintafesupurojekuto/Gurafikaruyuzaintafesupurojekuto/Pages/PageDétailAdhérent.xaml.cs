using Authentification;
using Authentification.Comptes;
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
    public sealed partial class PageDétailAdhérent : Page
    {
        private Adherant? _adherant;
        private readonly ObservableCollection<Activite> _activites = new();

        public PageDétailAdhérent()
        {
            InitializeComponent();

            ActivitesListView.ItemsSource = _activites;

            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Adherant adherant)
            {
                _adherant = null;
                _activites.Clear();

                NomCompletTextBlock.Text = "Aucun adhérent sélectionné";
                NumeroTextBlock.Text = string.Empty;
                AdresseTextBlock.Text = string.Empty;
                DateNaissanceTextBlock.Text = string.Empty;
                AgeTextBlock.Text = string.Empty;
                ActivitesMessageTextBlock.Text =
                    "Impossible de charger les activités sans adhérent sélectionné.";

                ModifierButton.Visibility = Visibility.Collapsed;
                return;
            }

            _adherant = adherant;

            NomCompletTextBlock.Text = $"{adherant.Prenom} {adherant.Nom}";
            NumeroTextBlock.Text = $"Numéro : {adherant.Numero}";
            AdresseTextBlock.Text = adherant.Adresse;
            DateNaissanceTextBlock.Text =
                adherant.DateNaissance.ToString("dd/MM/yyyy");
            AgeTextBlock.Text = $"{adherant.Age} ans";

            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            await ChargerActivitesAsync(adherant.Numero);
        }

        private async Task ChargerActivitesAsync(string numeroAdherant)
        {
            _activites.Clear();
            ActivitesMessageTextBlock.Text = "Chargement des activités…";

            try
            {
                using var connexion = new MySqlConnection(DBConnection.DB_INFO);

                using var commande = new MySqlCommand(
                    """
                    SELECT DISTINCT
                        a.id_activite,
                        a.nom,
                        a.id_categorie,
                        a.cout_organisation,
                        a.prix_vente
                    FROM participations p
                    INNER JOIN seances s
                        ON s.id_seance = p.id_seance
                    INNER JOIN activites a
                        ON a.id_activite = s.id_activite
                    WHERE p.num_adherant = @num_adherant
                    ORDER BY a.nom
                    """,
                    connexion);

                commande.Parameters.AddWithValue(
                    "@num_adherant",
                    numeroAdherant);

                await connexion.OpenAsync();

                using var lecteur = await commande.ExecuteReaderAsync();

                while (await lecteur.ReadAsync())
                {
                    _activites.Add(new Activite
                    {
                        IdActivite = Convert.ToUInt32(
                            lecteur["id_activite"]),

                        Nom = lecteur["nom"]?.ToString() ?? string.Empty,

                        IdCategorie = Convert.ToUInt32(
                            lecteur["id_categorie"]),

                        CoutOrganisation = Convert.ToDecimal(
                            lecteur["cout_organisation"]),

                        PrixVente = Convert.ToDecimal(
                            lecteur["prix_vente"])
                    });
                }

                ActivitesMessageTextBlock.Text = _activites.Count == 0
                    ? "Cet adhérent ne participe à aucune activité."
                    : string.Empty;
            }
            catch (MySqlException)
            {
                ActivitesMessageTextBlock.Text =
                    "Impossible de charger les activités. Vérifie la connexion " +
                    "à la base de données et les noms des colonnes.";
            }
            catch (Exception)
            {
                ActivitesMessageTextBlock.Text =
                    "Une erreur est survenue lors du chargement des activités.";
            }
        }

        private void ModifierButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAdmin && _adherant is not null)
            {
                Frame?.Navigate(
                    typeof(PageModifAdhérent),
                    _adherant);
            }
        }
    }
}