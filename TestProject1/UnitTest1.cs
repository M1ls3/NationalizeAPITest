using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.IO;

namespace TestProject1
{

    [TestFixture]
    public class Tests
    {
        private NationalizeApiClient _apiClient = null!;

        [SetUp]
        public void Setup()
        {
            string ApiKeyPath = "C:\\.Milse\\api-private-key\\nationalize-key.json";
            string json = File.ReadAllText(ApiKeyPath);

            JsonDocument document = JsonDocument.Parse(json);

            string? apiKey = document.RootElement.GetProperty("apiKey").GetString();

            Assert.That(apiKey, Is.Not.Null.And.Not.Empty);

            _apiClient = new NationalizeApiClient(apiKey!);
        }

        [TearDown]
        public void TearDown()
        {
            _apiClient.Dispose();
        }


        [TestCase("",TestName = "GetNationality_EmptyName")]
        [TestCase("Jean-Pierre", TestName = "GetNationality_HyphenatedName")]
        [TestCase("O'Connor", TestName = "GetNationality_ApostropheInName")]
        [TestCase("Mary Jane", TestName = "GetNationality_NameWithSpace")]
        [TestCase("José", TestName = "GetNationality_AccentedCharacters")]
        [TestCase("Михаил", TestName = "GetNationality_CyrillicName")]
        [TestCase("田中", TestName = "GetNationality_JapaneseCharacters")]
        [TestCase("123456", TestName = "GetNationality_NumericName")]
        [TestCase("@#$%^&*", TestName = "GetNationality_SpecialCharacters")]
        [TestCase("A", TestName = "GetNationality_SingleCharacter")]
        [TestCase("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyz", TestName = "GetNationality_LongName")]
        public async Task GetNationality_UnusualInput_ReturnsValidResponse(string name)
        {
            // Arrange

            // Act
            using HttpResponseMessage response =
                await _apiClient.GetNationalityAsync(name);

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            NationalityResponse? result =
                await response.Content.ReadFromJsonAsync<NationalityResponse>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo(name));
            Assert.That(result.Count, Is.GreaterThanOrEqualTo(0));
            Assert.That(result.Country, Is.Not.Null);
            Assert.That(result.Country.Count, Is.LessThanOrEqualTo(5));

            foreach (var country in result.Country)
            {
                Assert.That(country.CountryId, Has.Length.EqualTo(2));
                Assert.That(country.Probability, Is.InRange(0.0, 1.0));
            }
        }

    }
}
