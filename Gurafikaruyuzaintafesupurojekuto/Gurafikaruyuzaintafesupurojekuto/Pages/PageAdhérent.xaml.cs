using Authentification;
using Authentification.Comptes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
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

                MessageTextBlock.Text = _adherants.Count == 0
                    ? "Aucun adhérent n’a été trouvé."
                    : $" {_adherants.Count} adhérent(s)";
            }
            catch (Exception)
            {
                MessageTextBlock.Text =
                    "Impossible de charger les adhérents. Vérifie la connexion à la base de données.";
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