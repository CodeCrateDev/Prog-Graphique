using Authentification;
using Gurafikaruyuzaintafesupurojekuto.Managers;
using Gurafikaruyuzaintafesupurojekuto.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;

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
                "C",
                CultureInfo.CurrentCulture);
            PrixTextBlock.Text = activite.PrixVente.ToString(
                "C",
                CultureInfo.CurrentCulture);

            _ = ChargerSeancesAsync(activite.IdActivite);
        }

        private async Task ChargerSeancesAsync(uint idActivite)
        {
            _seances.Clear();
            SeancesMessageTextBlock.Text = "Chargement des séances…";

            try
            {
                var seances =
                    await SeanceManager.Instance.GetSeances(idActivite);

                foreach (Seance seance in seances)
                {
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
                Frame?.Navigate(
                    typeof(PageDétailSéance),
                    seance);
            }
        }

        private void ModifierButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (AuthService.IsAdmin && _activite is not null)
            {
                Frame?.Navigate(
                    typeof(PageModifActivité),
                    _activite);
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