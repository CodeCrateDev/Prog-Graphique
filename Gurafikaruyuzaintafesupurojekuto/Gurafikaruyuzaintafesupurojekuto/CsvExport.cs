using Authentification;
using Microsoft.Windows.Storage.Pickers;
using SharedUtils;
using System.IO;
using System.Text;

namespace Gurafikaruyuzaintafesupurojekuto;

internal static class CsvExport
{
    public static async Task<bool> EnregistrerAsync(string nomFichier, string[] entetes, IEnumerable<string[]> lignes)
    {
        var administrateur = AuthService.Admin;
        if (administrateur == null)
            return false;

        var picker = new FileSavePicker(WindowHelper.WinHandle.AppWindow.Id)
        {
            SuggestedFileName = nomFichier
        };
        picker.FileTypeChoices.Add("Fichier CSV", [".csv"]);

        var fichier = await picker.PickSaveFileAsync();
        if (fichier == null || AuthService.Admin != administrateur)
            return false;

        await File.WriteAllTextAsync(fichier.Path, Formater(entetes, lignes), new UTF8Encoding(true));
        return true;
    }

    internal static string Formater(string[] entetes, IEnumerable<string[]> lignes)
    {
        var csv = new StringBuilder();
        foreach (var ligne in lignes.Prepend(entetes))
        {
            csv.AppendJoin(",", ligne.Select(Echapper));
            csv.Append("\r\n");
        }

        return csv.ToString();
    }

    private static string Echapper(string valeur)
    {
        var texte = valeur.AsSpan().TrimStart();
        // Les valeurs saisies par les utilisateurs doivent rester du texte dans un tableur.
        if ((!texte.IsEmpty && texte[0] is '=' or '+' or '-' or '@') ||
            (valeur.Length > 0 && valeur[0] is '\t' or '\r' or '\n'))
        {
            valeur = "'" + valeur;
        }

        return $"\"{valeur.Replace("\"", "\"\"")}\"";
    }
}
