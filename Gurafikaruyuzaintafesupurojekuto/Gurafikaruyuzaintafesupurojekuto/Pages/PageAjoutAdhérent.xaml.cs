using Authentification;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using System;

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageAjoutAdhérent : Page
    {
        public PageAjoutAdhérent()
        {
            InitializeComponent();
        }

        private async void AjouterAdherent_Click(object sender, RoutedEventArgs e)
        {
            DateTimeOffset? dateNaissance = DateNaissancePicker.SelectedDate;
            if (dateNaissance == null)
            {
                MessageTextBlock.Text = "Veuillez sélectionner une date de naissance.";
                return;
            }

            IsEnabled = false;
            MessageTextBlock.Text = string.Empty;
            try
            {
                bool ajoute = await AuthService.CreateAdherant(
                    NomTextBox.Text, PrenomTextBox.Text, AdresseTextBox.Text, DateOnly.FromDateTime(dateNaissance.Value.Date));
                if (!ajoute)
                {
                    MessageTextBlock.Text = "Impossible d’ajouter l’adhérent.";
                    return;
                }

                NomTextBox.Text = string.Empty;
                PrenomTextBox.Text = string.Empty;
                AdresseTextBox.Text = string.Empty;
                DateNaissancePicker.SelectedDate = null;
                MessageTextBlock.Text = "Adhérent ajouté.";
            }
            catch (Exception ex) when ((ex as ArgumentException) != null || (ex as UnauthorizedAccessException) != null)
            {
                MessageTextBlock.Text = ex.Message;
            }
            catch (Exception ex) when ((ex as MySqlException) != null || (ex as TimeoutException) != null)
            {
                MessageTextBlock.Text = "Impossible d’enregistrer l’adhérent dans la base de données.";
            }
            finally
            {
                IsEnabled = true;
            }
        }
    }
}
