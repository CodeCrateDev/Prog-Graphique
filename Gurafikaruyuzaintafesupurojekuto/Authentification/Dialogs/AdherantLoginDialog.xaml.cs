using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SharedUtils;
using System;
using System.Text.RegularExpressions;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Authentification.Dialogs
{
    public sealed partial class AdherantLoginDialog : ContentDialog
    {
        public string Identification => txtIdentification.Text.Trim().ToUpperInvariant();

        public AdherantLoginDialog()
        {
            InitializeComponent();

            XamlRoot = WindowHelper.WinHandle.Content.XamlRoot;
        }

        private async void OnLoginClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            //var deferral = args.GetDeferral();

            //args.Cancel = true;

            //try
            //{
            //    if (string.IsNullOrWhiteSpace(Identification))
            //    {
            //        ShowError("Veuillez saisir votre numéro d'identification.");
            //        return;
            //    }

            //    if (!Regex.IsMatch(
            //        Identification, @"^[A-Z]{2}-[0-9]{4}-[0-9]{3}$"))
            //    {
            //        ShowError("Le format attendu est AA-0000-000.");
            //        return;
            //    }

            //    if (!await _authenticate(Identification))
            //    {
            //        ShowError("Aucun adhérent ne possède ce numéro.");
            //        return;
            //    }

            //    args.Cancel = false;
            //}
            //catch (Exception)
            //{
            //    ShowError("Impossible de se connecter à la base de données.");
            //}
            //finally
            //{
            //    deferral.Complete();
            //}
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

        private void OnIdentificationChanged(object sender, TextChangedEventArgs e)
        {
            ClearError();
        }
    }
}
