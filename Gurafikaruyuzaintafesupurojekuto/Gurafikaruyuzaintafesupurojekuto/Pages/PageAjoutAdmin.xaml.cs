using Authentification;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using System;

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    public sealed partial class PageAjoutAdmin : Page
    {
        public PageAjoutAdmin()
        {
            InitializeComponent();
        }

        private async void AdminClick(object sender, RoutedEventArgs e)
        {
            if (MotDePassePasswordBox.Password != ConfirmationPasswordBox.Password)
            {
                MessageTextBlock.Text = "Les mots de passe doivent correspondre.";
                return;
            }

            IsEnabled = false;
            MessageTextBlock.Text = string.Empty;
            try
            {
                bool ajoute = await AuthService.CreateAdmin(NomUtilisateurTextBox.Text, MotDePassePasswordBox.Password);
                if (!ajoute)
                {
                    MessageTextBlock.Text = "Impossible de créer l’administrateur.";
                    return;
                }

                NomUtilisateurTextBox.Text = string.Empty;
                MotDePassePasswordBox.Password = string.Empty;
                ConfirmationPasswordBox.Password = string.Empty;
                MessageTextBlock.Text = "Administrateur créé.";
            }
            catch (Exception ex) when ((ex as ArgumentException) != null || (ex as UnauthorizedAccessException) != null)
            {
                MessageTextBlock.Text = ex.Message;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageTextBlock.Text = "Ce nom d’utilisateur existe déjà.";
            }
            catch (Exception ex) when ((ex as MySqlException) != null || (ex as TimeoutException) != null)
            {
                MessageTextBlock.Text = "Impossible d’enregistrer l’administrateur dans la base de données.";
            }
            finally
            {
                IsEnabled = true;
            }
        }
    }
}
