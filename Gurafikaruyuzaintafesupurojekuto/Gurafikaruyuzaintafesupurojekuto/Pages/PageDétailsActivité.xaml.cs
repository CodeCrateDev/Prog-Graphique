using Authentification;
using Gurafikaruyuzaintafesupurojekuto.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
using SharedUtils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.


namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageDétailsActivité : Page
    {
        private Activite? _activite;
        private readonly ObservableCollection<Seance> _seances = new();

        public PageDétailsActivité()
        {
            InitializeComponent();

            SeancesListView.ItemsSource = _seances;

            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Activite activite)
            {
                _activite = null;
                _seances.Clear();

                MessageTextBlock.Text =
                    "Les détails de cette activité ne sont pas disponibles.";

                SeancesMessageTextBlock.Text = string.Empty;
                ModifierButton.Visibility = Visibility.Collapsed;
                return;
            }

            _activite = activite;

            MessageTextBlock.Text = string.Empty;
            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            NomTextBlock.Text = activite.Nom;
            CategorieTextBlock.Text = activite.IdCategorie.ToString();
            CoutTextBlock.Text = activite.CoutOrganisation.ToString(
                "C", CultureInfo.CurrentCulture);
            PrixTextBlock.Text = activite.PrixVente.ToString(
                "C", CultureInfo.CurrentCulture);

            _ = ChargerSeancesAsync(activite.IdActivite);
        }

        private async Task ChargerSeancesAsync(uint idActivite)
        {
            _seances.Clear();
            SeancesMessageTextBlock.Text = "Chargement des séances…";

            const string sql = @"
                SELECT id_seance,
                       id_activite,
                       date_debut,
                       date_fin,
                       places_max,
                       places_occupees,
                       places_disponibles
                FROM seances
                WHERE id_activite = @idActivite
                ORDER BY date_debut;";

            try
            {
                using var connexion =
                    new MySqlConnection(DBConnection.DB_INFO);

                using var commande = new MySqlCommand(sql, connexion);
                commande.Parameters.AddWithValue("@idActivite", idActivite);

                await connexion.OpenAsync();

                using var lecteur = await commande.ExecuteReaderAsync();

                while (await lecteur.ReadAsync())
                {
                    var seance = new Seance
                    {
                        IdSeance = Convert.ToUInt32(lecteur["id_seance"]),
                        IdActivite = Convert.ToUInt32(lecteur["id_activite"]),
                        DateDebut = Convert.ToDateTime(lecteur["date_debut"]),
                        DateFin = Convert.ToDateTime(lecteur["date_fin"]),
                        PlacesMax = Convert.ToUInt32(lecteur["places_max"]),
                        PlacesOccupees = Convert.ToUInt32(
                            lecteur["places_occupees"]),
                        PlacesDisponibles = Convert.ToInt64(
                            lecteur["places_disponibles"])
                    };

                    _seances.Add(seance);
                }

                SeancesMessageTextBlock.Text = _seances.Count == 0
                    ? "Aucune séance n’est prévue pour cette activité."
                    : string.Empty;
            }
            catch (Exception)
            {
                SeancesMessageTextBlock.Text =
                    "Impossible de charger les séances. Vérifie la connexion " +
                    "à la base de données et les noms des colonnes.";
            }
        }

        private void DetailsSeanceButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button { Tag: Seance seance })
            {
                Frame?.Navigate(typeof(PageDétailSéance), seance);
            }
        }

        private void ModifierButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (AuthService.IsAdmin && _activite is not null)
            {
                Frame?.Navigate(typeof(PageModifActivité), _activite);
            }
        }

        private void RetourButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (Frame?.CanGoBack == true)
            {
                Frame.GoBack();
            }
        }
    }
}