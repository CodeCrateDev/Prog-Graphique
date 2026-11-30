using Gurafikaruyuzaintafesupurojekuto.Pages;
using Microsoft.UI.Xaml;
using System.Windows;

namespace Gurafikaruyuzaintafesupurojekuto
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(typeof(PageAdhérent)); // Page affichée au démarrage
        }

        // ----- Administrateurs -----
        private void BtnPageAjoutAdmin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageAjoutAdmin));
        }
            

        // ----- Adhérents -----
        private void BtnPageAdherents_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageAdhérent));
        }

        private void BtnPageAjoutAdherent_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageAjoutAdhérent));
        }

        // ----- Activités -----
        private void BtnPageActivites_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageActivités));
        }

        private void BtnPageAjoutActivite_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageAjoutActivité));
        }

        // ----- Séances -----
        private void BtnPageAjoutSeance_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageAjoutSéance));
        }

        // ----- Statistiques -----
        private void BtnPageStatistiques_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(PageStats));
        }
    }
}