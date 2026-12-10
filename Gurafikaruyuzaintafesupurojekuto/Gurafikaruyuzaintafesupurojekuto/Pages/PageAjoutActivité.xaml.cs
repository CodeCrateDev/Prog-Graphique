using System.Globalization;
using Gurafikaruyuzaintafesupurojekuto.Managers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;

namespace Gurafikaruyuzaintafesupurojekuto.Pages;

public sealed partial class PageAjoutActivité : Page
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("fr-CA");

    public PageAjoutActivité()
    {
        InitializeComponent();
        Loaded += ChargerCategories;
    }

    private async void ChargerCategories(object sender, RoutedEventArgs e)
    {
        Loaded -= ChargerCategories;
        MessageTextBlock.Text = "Chargement des catégories…";

        try
        {
            var categories = await ActiviteManager.Instance.GetCategories();
            CategorieComboBox.ItemsSource = categories;
            AjouterButton.IsEnabled = categories.Count > 0;
            MessageTextBlock.Text = categories.Count == 0 ? "Aucune catégorie n’est disponible." : string.Empty;
        }
        catch (Exception ex) when (ex is MySqlException or TimeoutException)
        {
            MessageTextBlock.Text = "Impossible de charger les catégories.";
        }
    }

    private async void AjouterActivite_Click(object sender, RoutedEventArgs e)
    {
        if (CategorieComboBox.SelectedItem is not CategorieActivite categorie)
        {
            MessageTextBlock.Text = "Veuillez sélectionner une catégorie.";
            return;
        }

        if (!TryParseMontant(CoutTextBox.Text, out var cout))
        {
            MessageTextBlock.Text = "Veuillez saisir un coût d’organisation valide.";
            return;
        }

        if (!TryParseMontant(PrixTextBox.Text, out var prix))
        {
            MessageTextBlock.Text = "Veuillez saisir un prix de vente valide.";
            return;
        }

        IsEnabled = false;
        MessageTextBlock.Text = "Enregistrement de l’activité…";
        try
        {
            if (!await ActiviteManager.Instance.CreateActivite(NomTextBox.Text, categorie.IdCategorie, cout, prix))
            {
                MessageTextBlock.Text = "Impossible d’ajouter l’activité.";
                return;
            }

            NomTextBox.Text = string.Empty;
            CategorieComboBox.SelectedIndex = -1;
            CoutTextBox.Text = string.Empty;
            PrixTextBox.Text = string.Empty;
            MessageTextBlock.Text = "Activité ajoutée.";
        }
        catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException)
        {
            MessageTextBlock.Text = ex.Message;
        }
        catch (Exception ex) when (ex is MySqlException or TimeoutException)
        {
            MessageTextBlock.Text = "Impossible d’enregistrer l’activité dans la base de données.";
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private static bool TryParseMontant(string texte, out decimal montant)
    {
        const NumberStyles format = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        texte = texte.Trim();
        return decimal.TryParse(texte, format, Culture, out montant) ||
            decimal.TryParse(texte, format, CultureInfo.InvariantCulture, out montant);
    }
}
