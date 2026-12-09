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
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAjoutAdhérent : Page
    {
        public PageAjoutAdhérent()
        {
            InitializeComponent();
        }

        private void AjouterAdherent_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomTextBox.Text))
                
            {
                MessageTextBlock.Text = "Veuillez entrer le nom.";
                return;
            }
            else if (string.IsNullOrWhiteSpace(PrenomTextBox.Text))
            {
                MessageTextBlock.Text = "Veuillez entrer le prénom.";
                return;
            }
            else if (string.IsNullOrWhiteSpace(AdresseTextBox.Text))
            {
                MessageTextBlock.Text = "Veuillez entrer l’adresse.";
                return;
            }
            else if (DateNaissancePicker.SelectedDate is null)
            {
                MessageTextBlock.Text = "Veuillez sélectionner une date de naissance.";
                return;
            }

            DateTime naissance = DateNaissancePicker.SelectedDate.Value.Date;
            DateTime dateLimite = DateTime.Today.AddYears(-18);

            if (naissance > dateLimite)
            {
                MessageTextBlock.Text = "L’adhérent doit avoir au moins 18 ans.";
                return;
            }

            MessageTextBlock.Text =
                $"Adhérent prêt à être ajouté : {PrenomTextBox.Text} {NomTextBox.Text}";
        }
    }
}
