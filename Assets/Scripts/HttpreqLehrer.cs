using UnityEngine;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Net;


public class HttpreqLehrer : MonoBehaviour
{
    [SerializeField] string urlString = "";

    async void Start()
    {
        await GetTeachersInfo();
    }

    async Task GetTeachersInfo()
    {
        try
        {
            HttpClient client = new HttpClient();
            string html = await client.GetStringAsync(urlString);

            string pattern = @"<span class=""text"">(.*?)</span>";
            var matches = Regex.Matches(html, pattern, RegexOptions.Singleline);

            for (int i = 0; i < 5; i++)
            {
                Debug.Log($"{i + 1}te  Lehrer: {WebUtility.HtmlDecode(matches[i].Groups[1].Value.Trim())}"); // WebUtility.HtmlDecode für klammern weil HTML kodiert dinge komisch bsp Dr. Ing. Name (FH)
            }

        }
        catch (HttpRequestException e)
        {
            Debug.LogError($"ALARM: {e.Message}");
        }
    }
}