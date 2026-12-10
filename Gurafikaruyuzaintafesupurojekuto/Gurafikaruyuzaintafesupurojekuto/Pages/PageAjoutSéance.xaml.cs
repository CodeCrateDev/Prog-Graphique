using System.Globalization;
using Gurafikaruyuzaintafesupurojekuto.Managers;
using Gurafikaruyuzaintafesupurojekuto.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;

namespace Gurafikaruyuzaintafesupurojekuto.Pages;

public sealed partial class PageAjoutSéance : Page
{
    public PageAjoutSéance()
    {
        InitializeComponent();
        Loaded += ChargerActivites;
    }

    private async void ChargerActivites(object sender, RoutedEventArgs e)
    {
        Loaded -= ChargerActivites;
        MessageTextBlock.Text = "Chargement des activités…";

        try
        {
            var activites = await ActiviteManager.Instance.GetActivites();
            ActiviteComboBox.ItemsSource = activites;
            AjouterButton.IsEnabled = activites.Count > 0;
            MessageTextBlock.Text = activites.Count == 0 ? "Aucune activité n’est disponible." : string.Empty;
        }
        catch (Exception ex) when (ex is MySqlException or TimeoutException)
        {
            MessageTextBlock.Text = "Impossible de charger les activités.";
        }
    }

    private async void AjouterSeance_Click(object sender, RoutedEventArgs e)
    {
        if (ActiviteComboBox.SelectedItem is not Activite activite)
        {
            MessageTextBlock.Text = "Veuillez sélectionner une activité.";
            return;
        }

        if (DebutDatePicker.SelectedDate is not DateTimeOffset dateDebut ||
            DebutTimePicker.SelectedTime is not TimeSpan heureDebut ||
            FinDatePicker.SelectedDate is not DateTimeOffset dateFin ||
            FinTimePicker.SelectedTime is not TimeSpan heureFin)
        {
            MessageTextBlock.Text = "Veuillez sélectionner les dates et les heures de début et de fin.";
            return;
        }

        if (!uint.TryParse(PlacesMaxTextBox.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var placesMax))
        {
            MessageTextBlock.Text = "Veuillez saisir un nombre entier de places valide.";
            return;
        }

        IsEnabled = false;
        MessageTextBlock.Text = "Enregistrement de la séance…";
        try
        {
            if (!await SeanceManager.Instance.CreateSeance(
                activite.IdActivite, dateDebut.Date + heureDebut, dateFin.Date + heureFin, placesMax))
            {
                MessageTextBlock.Text = "Impossible d’ajouter la séance.";
                return;
            }

            ActiviteComboBox.SelectedIndex = -1;
            DebutDatePicker.SelectedDate = null;
            DebutTimePicker.SelectedTime = null;
            FinDatePicker.SelectedDate = null;
            FinTimePicker.SelectedTime = null;
            PlacesMaxTextBox.Text = string.Empty;
            MessageTextBlock.Text = "Séance ajoutée.";
        }
        catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException)
        {
            MessageTextBlock.Text = ex.Message;
        }
        catch (Exception ex) when (ex is MySqlException or TimeoutException)
        {
            MessageTextBlock.Text = "Impossible d’enregistrer la séance dans la base de données.";
        }
        finally
        {
            IsEnabled = true;
        }
    }
}
