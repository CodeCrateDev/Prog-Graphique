using Gurafikaruyuzaintafesupurojekuto.Pages;
using Microsoft.UI.Xaml;
using SharedUtils;
using System.Windows;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System.Collections.Generic;
using System;


namespace Gurafikaruyuzaintafesupurojekuto
{
    public partial class MainWindow : Window
    {
        private readonly List<Storyboard> _petalAnimations = new();
        public MainWindow()
        {
            WindowHelper.Init(this);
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
        private void PetalsSlider_ValueChanged(
    object sender,
    Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (PetalsCountText != null)
                PetalsCountText.Text = $"Nombre de pétales : {(int)e.NewValue}";

            if (PetalsCanvas?.IsLoaded == true && PetalsCanvas.Visibility == Visibility.Visible)
                CreatePetals((int)e.NewValue);
        }

        private void PetalsToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleSwitch toggle)
                return;

            // Le XAML peut déclencher Toggled avant que ces contrôles soient créés.
            if (PetalsCanvas is null || PetalsSettingsPanel is null)
                return;

            var visibility = toggle.IsOn ? Visibility.Visible : Visibility.Collapsed;

            PetalsCanvas.Visibility = visibility;
            PetalsSettingsPanel.Visibility = visibility;

            if (!toggle.IsOn)
            {
                foreach (var animation in _petalAnimations)
                    animation.Stop();

                _petalAnimations.Clear();
                PetalsCanvas.Children.Clear();
            }
            else if (PetalsCanvas.IsLoaded && PetalsSlider is not null)
            {
                CreatePetals((int)PetalsSlider.Value);
            }
        }
        private void PetalsCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            CreatePetals((int)PetalsSlider.Value);
        }

        private void CreatePetals(int count)
        {
            // Arrête les animations précédentes avant de recréer les pétales.
            foreach (var animation in _petalAnimations)
                animation.Stop();

            _petalAnimations.Clear();
            PetalsCanvas.Children.Clear();

            var random = new Random();

            for (int i = 0; i < count; i++)
            {
                var petale = new TextBlock
                {
                    Text = "🌸",
                    FontSize = random.Next(14, 25),
                    Opacity = random.NextDouble() * 0.4 + 0.5
                };

                int departAuDessus = random.Next(20, 1000);

                Canvas.SetLeft(
                    petale,
                    random.Next(0, Math.Max(1, (int)PetalsCanvas.ActualWidth)));

                Canvas.SetTop(petale, -departAuDessus);

                var mouvement = new TranslateTransform();
                petale.RenderTransform = mouvement;
                PetalsCanvas.Children.Add(petale);

                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = PetalsCanvas.ActualHeight + departAuDessus + petale.FontSize,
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

                _petalAnimations.Add(storyboard);
            }
        }
    }
}