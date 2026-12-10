#nullable enable

using Authentification.Comptes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using SharedUtils;
using System.Text.RegularExpressions;

namespace Authentification.Dialogs
{
    public sealed partial class AdherantLoginDialog : ContentDialog
    {
        private bool _adminMode;

        public string Identification => txtIdentification.Text.Trim().ToUpperInvariant();
        internal IEntite? AuthenticatedAccount { get; private set; }

        public AdherantLoginDialog()
        {
            InitializeComponent();
            XamlRoot = WindowHelper.WinHandle.Content.XamlRoot;
        }

        private void OnSwitchLoginMode(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            args.Cancel = true;
            _adminMode = !_adminMode;
            Title = _adminMode ? "Connexion administrateur" : "Connexion adhérent";
            SecondaryButtonText = _adminMode ? "Connexion adhérent" : "Connexion admin";
            adherantFields.Visibility = _adminMode ? Visibility.Collapsed : Visibility.Visible;
            adminFields.Visibility = _adminMode ? Visibility.Visible : Visibility.Collapsed;
            txtPassword.Password = string.Empty;
            ClearError();

            if (_adminMode)
                txtUsername.Focus(FocusState.Programmatic);
            else
                txtIdentification.Focus(FocusState.Programmatic);
        }

        private async void OnLoginClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (_adminMode)
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Password))
                {
                    args.Cancel = true;
                    ShowError("Veuillez saisir votre nom d’utilisateur et votre mot de passe.");
                    return;
                }
            }
            else if (!Regex.IsMatch(Identification, @"^[A-Z]{2}-[0-9]{4}-[0-9]{3}$"))
            {
                args.Cancel = true;
                ShowError(string.IsNullOrEmpty(Identification)
                    ? "Veuillez saisir votre numéro d’identification."
                    : "Le format attendu est AA-0000-000.");
                return;
            }

            args.Cancel = true;
            ContentDialogButtonClickDeferral deferral = args.GetDeferral();
            IsPrimaryButtonEnabled = false;
            IsSecondaryButtonEnabled = false;
            txtIdentification.IsEnabled = false;
            txtUsername.IsEnabled = false;
            txtPassword.IsEnabled = false;
            ClearError();

            try
            {
                AuthenticatedAccount = _adminMode
                    ? await AuthService.AttemptAdminLogin(txtUsername.Text.Trim(), txtPassword.Password)
                    : await AuthService.AttemptAdherantLogin(Identification);

                if (AuthenticatedAccount == null)
                {
                    ShowError(_adminMode ? "Nom d’utilisateur ou mot de passe incorrect."
                                         : "Aucun adhérent ne possède ce numéro.");
                    return;
                }

                args.Cancel = false;
            }
            catch (Exception ex) when ((ex as MySqlException) != null || (ex as TimeoutException) != null)
            {
                ShowError("Impossible de se connecter à la base de données.");
            }
            catch (Exception)
            {
                ShowError("Impossible de vérifier les identifiants.");
            }
            finally
            {
                IsPrimaryButtonEnabled = true;
                IsSecondaryButtonEnabled = true;
                txtIdentification.IsEnabled = true;
                txtUsername.IsEnabled = true;
                txtPassword.IsEnabled = true;
                deferral.Complete();
            }
        }

        public void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }

        public void ClearError()
        {
            txtError.Text = string.Empty;
            txtError.Visibility = Visibility.Collapsed;
        }

        private void OnCredentialsChanged(object sender, RoutedEventArgs e)
        {
            ClearError();
        }

        private void OnClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
        {
            txtPassword.Password = string.Empty;
        }
    }
}
