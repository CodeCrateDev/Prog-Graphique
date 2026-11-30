using Gurafikaruyuzaintafesupurojekuto.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System;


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
        private void PetalsCanvas_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var random = new Random();

            for (int i = 0; i < 30; i++)
            {
                var petale = new TextBlock
                {
                    Text = "🌸",
                    FontSize = random.Next(14, 25),
                    Opacity = random.NextDouble() * 0.4 + 0.5
                };

                Canvas.SetLeft(petale, random.Next(0, Math.Max(1, (int)PetalsCanvas.ActualWidth)));
                Canvas.SetTop(petale, -random.Next(20, 1000));

                var mouvement = new TranslateTransform();
                petale.RenderTransform = mouvement;
                PetalsCanvas.Children.Add(petale);

                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = PetalsCanvas.ActualHeight + 100,
                    Duration = TimeSpan.FromSeconds(random.Next(8, 16)),
                    RepeatBehavior = RepeatBehavior.Forever,
                    EnableDependentAnimation = true
                };

                Storyboard.SetTarget(animation, petale);
                Storyboard.SetTargetProperty(
                    animation,
                    "(UIElement.RenderTransform).(TranslateTransform.Y)");

                var storyboard = new Storyboard();
                storyboard.Children.Add(animation);
                storyboard.Begin();
            }
        }
    }
}