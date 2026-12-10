using Authentification;
using Gurafikaruyuzaintafesupurojekuto.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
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

        public PageDétailsActivité()
        {
            InitializeComponent();

            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Activite activite)
            {
                MessageTextBlock.Text =
                    "Les détails de cette activité ne sont pas disponibles.";
                ModifierButton.Visibility = Visibility.Collapsed;
                return;
            }

            _activite = activite;

            NomTextBlock.Text = activite.Nom;
            CategorieTextBlock.Text = activite.IdCategorie.ToString();
            CoutTextBlock.Text = activite.CoutOrganisation.ToString(
                "C", CultureInfo.CurrentCulture);
            PrixTextBlock.Text = activite.PrixVente.ToString(
                "C", CultureInfo.CurrentCulture);
        }

        private void ModifierButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.IsAdmin && _activite is not null)
            {
                Frame?.Navigate(typeof(PageModifActivité), _activite);
            }
        }

        private void RetourButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame?.CanGoBack == true)
            {
                Frame.GoBack();
            }
        }
    }
}