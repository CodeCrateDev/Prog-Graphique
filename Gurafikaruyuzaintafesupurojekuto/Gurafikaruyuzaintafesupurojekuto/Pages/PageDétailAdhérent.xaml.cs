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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageDétailAdhérent : Page
    {
        private Adherant? _adherant;

        public PageDétailAdhérent()
        {
            InitializeComponent();

            // Le bouton n'est visible que pour un administrateur.
            ModifierButton.Visibility = AuthService.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Adherant adherant)
            {
                NomCompletTextBlock.Text = "Aucun adhérent sélectionné";
                return;
            }

            _adherant = adherant;

            NomCompletTextBlock.Text = $"{adherant.Prenom} {adherant.Nom}";
            NumeroTextBlock.Text = $"Numéro : {adherant.Numero}";
            AdresseTextBlock.Text = adherant.Adresse;
            DateNaissanceTextBlock.Text =
                adherant.DateNaissance.ToString("dd/MM/yyyy");
            AgeTextBlock.Text = $"{adherant.Age} ans";
        }

        private void ModifierButton_Click(object sender, RoutedEventArgs e)
        {
            if (!AuthService.IsAdmin || _adherant == null)
                return;

            // La navigation vers la page de modification sera ajoutée
            // lorsque PageModifierAdhérent sera créée.
        }
    }
}