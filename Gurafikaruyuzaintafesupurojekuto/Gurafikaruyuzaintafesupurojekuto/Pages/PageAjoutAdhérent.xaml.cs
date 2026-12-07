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
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) ||
                string.IsNullOrWhiteSpace(PrenomTextBox.Text) ||
                string.IsNullOrWhiteSpace(AdresseTextBox.Text))
            {
                MessageTextBlock.Text = "Remplis le nom, le prénom et l’adresse.";
                return;
            }

            MessageTextBlock.Text =
                $"Adhérent prêt à être ajouté : {PrenomTextBox.Text} {NomTextBox.Text}";
        }
    }
}
