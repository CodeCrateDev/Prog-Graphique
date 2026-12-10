using Authentification;
using Authentification.Comptes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public sealed partial class PageAdhérent : Page
    {
        private readonly ObservableCollection<Adherant> _adherants = new();

        public PageAdhérent()
        {
            InitializeComponent();
            ExporterButton.Visibility = AuthService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            AdherantsListView.ItemsSource = _adherants;

            Loaded += PageAdherent_Loaded;
        }

        private async void PageAdherent_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            Loaded -= PageAdherent_Loaded;
            MessageTextBlock.Text = "Chargement des adhérents…";

            try
            {
                var liste = await AuthService.GetAdherants();

                _adherants.Clear();

                foreach (var adherant in liste)
                    _adherants.Add(adherant);

                AfficherNombreAdherents();
                ExporterButton.IsEnabled = true;
            }
            catch (Exception)
            {
                MessageTextBlock.Text =
                    "Impossible de charger les adhérents. Vérifie la connexion à la base de données.";
            }
        }

        private void AfficherNombreAdherents()
        {
            MessageTextBlock.Text = _adherants.Count == 0
                ? "Aucun adhérent n’a été trouvé."
                : $"{_adherants.Count} adhérent(s)";
        }

        private async void ExporterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!AuthService.IsAdmin)
                return;

            ExporterButton.IsEnabled = false;
            try
            {
                var lignes = _adherants.Select(adherant => new[] { adherant.Numero, adherant.Nom, adherant.Prenom }).ToArray();
                if (await CsvExport.EnregistrerAsync("adherents", ["Numéro d’adhérent", "Nom", "Prénom"], lignes))
                    MessageTextBlock.Text = "Liste des adhérents exportée.";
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

        private void ActionsPanel_Loaded(object sender, RoutedEventArgs e)
        {
            ((StackPanel)sender).Visibility = AuthService.IsLoggedIn
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void ModifierButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsLoggedIn && sender is Button { Tag: Adherant adherant })
                Frame?.Navigate(typeof(PageModifAdhérent), adherant);
        }

        private async void SupprimerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!AuthService.IsLoggedIn || sender is not Button { Tag: Adherant adherant })
                return;

            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = "Supprimer l’adhérent ?",
                Content = $"Voulez-vous supprimer {adherant.Prenom} {adherant.Nom} ({adherant.Numero}) ? "
                    + "Ses participations aux séances seront également supprimées.",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            AdherantsListView.IsEnabled = false;
            try
            {
                if (await dialog.ShowAsync() != ContentDialogResult.Primary)
                    return;

                if (await AuthService.DeleteAdherant(adherant.Numero))
                {
                    _adherants.Remove(adherant);
                    AfficherNombreAdherents();
                }
                else
                {
                    MessageTextBlock.Text = "Impossible de supprimer l’adhérent.";
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageTextBlock.Text = ex.Message;
            }
            catch (TimeoutException)
            {
                MessageTextBlock.Text = "La base de données n’a pas répondu à temps.";
            }
            catch (MySqlException ex)
            {
                MessageTextBlock.Text = $"Impossible de supprimer l’adhérent (erreur MySQL {ex.Number}).";
            }
            finally
            {
                AdherantsListView.IsEnabled = true;
            }
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: Adherant adherant })
            {
                Frame?.Navigate(
                    typeof(PageDétailAdhérent),
                    adherant);
            }
        }
    }
}
