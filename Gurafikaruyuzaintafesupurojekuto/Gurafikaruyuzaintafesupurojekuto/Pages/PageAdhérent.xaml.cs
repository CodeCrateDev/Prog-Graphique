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
using Authentification;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Gurafikaruyuzaintafesupurojekuto.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAdhérent : Page
    {
        public PageAdhérent()
        {
            InitializeComponent();
        }

        private async void OnLoginClick(object sender, RoutedEventArgs e)
        {
            LoginResult result = await AuthService.Login();
            switch (result.As)
            {
                case LoginResult.ConnectedAs.Admin:
                    txtLoginStatus.Text = $"Session administrateur ouverte ({AuthService.Admin!.NomUtilisateur}).";
                    break;
                case LoginResult.ConnectedAs.Adherant:
                    txtLoginStatus.Text = $"Session adhérent ouverte ({AuthService.Adherant!.Numero}).";
                    break;
            }
        }
    }
}
