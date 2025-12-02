using UnityEngine;
using TMPro;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
public class TeacherRequest : MonoBehaviour
{
    // Liste der Lehrer-Seiten
    [SerializeField]
    private string[] teacherPages = new string[]
    {
       "https://www.htl-salzburg.ac.at/lehrerinnen-details/schweiberer-franz-prof-dipl-ing-c-205.html",
       "https://www.htl-salzburg.ac.at/lehrerinnen-details/meerwald-stadler-susanne-prof-dipl-ing-g-009.html"
    };
    // Textfelder für die Ausgaben
    [SerializeField] private TMP_Text outputField1;
    [SerializeField] private TMP_Text outputField2;
    private void Start()
    {
        LadeAlleLehrer();
    }
    // Alle Lehrer nacheinander abrufen
    private async void LadeAlleLehrer()
    {
        for (int i = 0; i < teacherPages.Length; i++)
        {
            string html = await LadeHTML(teacherPages[i]);
            TMP_Text ziel = null;
            if (i == 0) ziel = outputField1;
            if (i == 1) ziel = outputField2;
            SetzeLehrerInfo(ziel, html);
        }
    }
    // HTTP-GET für eine URL
    private async Task<string> LadeHTML(string url)
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Fehler bei '{url}': {ex.Message}");
                return "LADEFEHLER: Seite nicht erreichbar.";
            }
        }
    }
    // HTML parsen und Textfeld aktualisieren
    private void SetzeLehrerInfo(TMP_Text feld, string html)
    {
        // Regex für Raum
        string raumPattern =
            @"<div class=""field Raum"">.*?<span class=""text"">(.*?)<\/span>";
        // Regex für Sprechstunde
        string sprechPattern =
            @"<div class=""field SprStunde"">.*?<span class=""text"">(.*?)<\/span>";
        // Regex für Namen
        string namePattern =
            @"<h1 class=""value"">\s*<span class=""text"">(.*?)<\/span>";
        string raum = Regex.Match(html, raumPattern, RegexOptions.Singleline).Groups[1].Value.Trim();
        string sprechstunde = Regex.Match(html, sprechPattern, RegexOptions.Singleline).Groups[1].Value.Trim();
        string name = Regex.Match(html, namePattern, RegexOptions.Singleline).Groups[1].Value.Trim();
        feld.text =
            $"{name}\n\n" +
            $"Raum: {raum}\n" +
            $"Sprechstunde: {sprechstunde}";
    }
}