using Authentification;
using Authentification.Comptes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
using System;

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageModifAdhérent : Page
    {
        private string? _numero;

        public PageModifAdhérent()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Adherant adherant)
            {
                MessageTextBlock.Text = "Aucun adhérent sélectionné.";
                return;
            }

            _numero = adherant.Numero;
            NumeroTextBox.Text = adherant.Numero;
            NomTextBox.Text = adherant.Nom;
            PrenomTextBox.Text = adherant.Prenom;
            AdresseTextBox.Text = adherant.Adresse;
            var dateNaissance = new DateTimeOffset(adherant.DateNaissance.ToDateTime(TimeOnly.MinValue));
            if (dateNaissance < DateNaissancePicker.MinYear)
                DateNaissancePicker.MinYear = dateNaissance;
            DateNaissancePicker.SelectedDate = dateNaissance;
            AgeTextBlock.Text = $"Âge enregistré : {adherant.Age} ans";
            EnregistrerButton.IsEnabled = true;
        }

        private async void EnregistrerButton_Click(object sender, RoutedEventArgs e)
        {
            if (_numero == null)
                return;
            if (DateNaissancePicker.SelectedDate is not DateTimeOffset dateNaissance)
            {
                MessageTextBlock.Text = "Veuillez sélectionner une date de naissance.";
                return;
            }

            IsEnabled = false;
            MessageTextBlock.Text = string.Empty;
            try
            {
                if (await AuthService.UpdateAdherant(_numero, NomTextBox.Text, PrenomTextBox.Text,
                    AdresseTextBox.Text, DateOnly.FromDateTime(dateNaissance.Date)))
                {
                    RetournerALaListe();
                }
                else
                {
                    MessageTextBlock.Text = "Impossible de modifier l’adhérent.";
                }
            }
            catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException)
            {
                MessageTextBlock.Text = ex.Message;
            }
            catch (Exception ex) when (ex is MySqlException or TimeoutException)
            {
                MessageTextBlock.Text = "Impossible d’enregistrer les modifications dans la base de données.";
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private void AnnulerButton_Click(object sender, RoutedEventArgs e)
        {
            RetournerALaListe();
        }

        private void RetournerALaListe()
        {
            var frame = Frame;
            if (frame == null || !ReferenceEquals(frame.Content, this))
                return;

            if (frame.CanGoBack && frame.BackStack[frame.BackStack.Count - 1].SourcePageType == typeof(PageAdhérent))
            {
                frame.GoBack();
                frame.ForwardStack.Clear();
            }
            else
            {
                frame.Navigate(typeof(PageAdhérent));
            }
        }
    }
}
