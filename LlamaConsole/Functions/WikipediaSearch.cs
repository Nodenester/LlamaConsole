using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;

namespace LlamaConsole.Functions
{
    public class WikipediaInfoFetcher
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<string> GetWikipediaInfoAsync(string query, bool detailed)
        {
            string searchUrl = $"https://en.wikipedia.org/w/api.php?action=query&list=search&srsearch={Uri.EscapeDataString(query)}&utf8=&format=json";

            try
            {
                // Step 1: Search Wikipedia
                var searchResponse = await _httpClient.GetStringAsync(searchUrl);
                var searchJson = JObject.Parse(searchResponse);

                // Extract page ID from search results
                var pageId = searchJson["query"]["search"][0]["pageid"].Value<int>();

                // Step 2: Fetch the specific Wikipedia page content
                string contentUrl = $"https://en.wikipedia.org/w/api.php?action=query&prop=extracts&pageids={pageId}&explaintext=true&format=json";
                var contentResponse = await _httpClient.GetStringAsync(contentUrl);
                var contentJson = JObject.Parse(contentResponse);

                // Extract the full text from the JSON response
                var extract = contentJson["query"]["pages"][pageId.ToString()]["extract"].ToString();

                // Step 3: Extract a concise answer
                string info = detailed ? extract : ExtractConciseAnswer(extract);

                return info;
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                Console.WriteLine($"Exception: {ex.Message}");
                return null;
            }
        }

        private string ExtractConciseAnswer(string extract)
        {
            // Assuming the concise answer is the subject of the first sentence
            // A more robust implementation would be needed for a production system
            var sentences = extract.Split(new[] { '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries);
            var firstSentence = sentences[0];
            var words = firstSentence.Split(' ');

            // Simple heuristic: assume the first noun phrase is the subject
            for (int i = 0; i < words.Length; i++)
            {
                if (Char.IsUpper(words[i][0]))
                {
                    return words[i]; // Return the first word that starts with a capital letter
                }
            }

            return "";
        }
    }
}
