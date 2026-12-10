using Gurafikaruyuzaintafesupurojekuto.Model;
using Authentification;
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
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageActivités : Page
    {
        private readonly ObservableCollection<Activite> _activites = new();

        public PageActivités()
        {
            InitializeComponent();
            ActualiserVisibiliteExport();

            ActivitesListView.ItemsSource = _activites;
            Loaded += PageActivites_Loaded;
        }

        private async void PageActivites_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            Loaded -= PageActivites_Loaded;
            await ChargerActivitesAsync();
        }
        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: Activite activite })
            {
                Frame?.Navigate(typeof(PageDétailsActivité), activite);
            }
        }

        internal void ActualiserVisibiliteExport()
        {
            ExporterButton.Visibility = AuthService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void ExporterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!AuthService.IsAdmin)
                return;

            ExporterButton.IsEnabled = false;
            try
            {
                var lignes = _activites.Select(activite => new[]
                {
                    activite.Nom,
                    activite.IdCategorie.ToString(CultureInfo.InvariantCulture),
                    activite.CoutOrganisation.ToString("0.00", CultureInfo.InvariantCulture),
                    activite.PrixVente.ToString("0.00", CultureInfo.InvariantCulture)
                }).ToArray();
                if (await CsvExport.EnregistrerAsync("activites",
                    ["Nom", "Catégorie", "Coût d’organisation", "Prix de vente"], lignes))
                {
                    MessageTextBlock.Text = "Liste des activités exportée.";
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or COMException)
            {
                MessageTextBlock.Text = "Impossible d’enregistrer le fichier CSV.";
            }
            finally
            {
                ExporterButton.IsEnabled = true;
            }
        }

        private async Task ChargerActivitesAsync()
        {
            MessageTextBlock.Text = "Chargement des activités…";

            try
            {
                using var connexion =
                    new MySqlConnection(DBConnection.DB_INFO);

                using var commande = new MySqlCommand(
                    """
                    SELECT id_activite, nom, id_categorie,
                           cout_organisation, prix_vente
                    FROM activites
                    ORDER BY nom
                    """,
                    connexion);

                await connexion.OpenAsync();

                using var lecteur = await commande.ExecuteReaderAsync();

                _activites.Clear();

                while (await lecteur.ReadAsync())
                {
                    _activites.Add(new Activite
                    {
                        IdActivite = Convert.ToUInt32(
                            lecteur["id_activite"]),

                        Nom = lecteur["nom"].ToString() ?? string.Empty,

                        IdCategorie = Convert.ToUInt32(
                            lecteur["id_categorie"]),

                        CoutOrganisation = Convert.ToDecimal(
                            lecteur["cout_organisation"]),

                        PrixVente = Convert.ToDecimal(
                            lecteur["prix_vente"])
                    });
                }

                MessageTextBlock.Text = _activites.Count == 0
                    ? "Aucune activité n’a été trouvée."
                    : $"{_activites.Count} activité(s)";
                ExporterButton.IsEnabled = true;
            }
            catch (Exception)
            {
                MessageTextBlock.Text =
                    "Impossible de charger les activités. Vérifie la connexion à la base de données et les noms des colonnes.";
            }

        }
    }
}
