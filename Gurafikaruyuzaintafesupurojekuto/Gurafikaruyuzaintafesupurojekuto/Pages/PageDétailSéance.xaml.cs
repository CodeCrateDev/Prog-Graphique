using System.Globalization;
using Gurafikaruyuzaintafesupurojekuto.Managers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Gurafikaruyuzaintafesupurojekuto.Pages;

public sealed partial class PageDétailSéance : Page
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("fr-CA");

    public PageDétailSéance()
    {
        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DetailsPanel.Visibility = Visibility.Collapsed;
        ParticipantsListView.ItemsSource = null;

        if (e.Parameter is not uint idSeance)
        {
            AfficherMessage("Aucune séance sélectionnée.");
            return;
        }

        AfficherMessage("Chargement de la séance…");

        DetailSeance? detail;
        try
        {
            detail = await SeanceManager.Instance.GetDetailSeance(idSeance);
        }
        catch (Exception)
        {
            AfficherMessage("Impossible de charger la séance et ses participants.");
            return;
        }

        if (detail is null)
        {
            AfficherMessage("Cette séance est introuvable.");
            return;
        }

        var seance = detail.Seance;
        ActiviteTextBlock.Text = detail.Activite;
        IdentifiantsTextBlock.Text = $"Séance n° {seance.IdSeance} · Activité n° {seance.IdActivite}";
        DebutTextBlock.Text = $"Début · {seance.DateDebut.ToString("f", Culture)}";
        FinTextBlock.Text = $"Fin · {seance.DateFin.ToString("f", Culture)}";
        PlacesMaxTextBlock.Text = $"Nombre maximal de places · {seance.PlacesMax}";
        PlacesOccupeesTextBlock.Text = $"Places occupées · {seance.PlacesOccupees}";
        PlacesDisponiblesTextBlock.Text = $"Places disponibles · {seance.PlacesDisponibles}";
        ParticipantsListView.ItemsSource = detail.Participants;
        DetailsPanel.Visibility = Visibility.Visible;
        AfficherMessage(detail.Participants.Count == 0 ? "Aucun adhérent ne participe à cette séance." : string.Empty);
    }

    private void AfficherMessage(string message)
    {
        MessageTextBlock.Text = message;
        MessageTextBlock.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void RetourButton_Click(object sender, RoutedEventArgs e)
    {
        if (Frame?.CanGoBack == true)
            Frame.GoBack();
    }
}
