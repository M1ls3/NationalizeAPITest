# Nationalize API Automation Tests

A small educational API automation testing project built with **C#, .NET, NUnit and HttpClient**.

## What is tested

The project covers the following scenarios:

- **Successful API requests:** verifies HTTP 200 responses for valid names.
- **Input validation:** tests empty, missing, unusual and unsupported name values.
- **Edge cases:** checks names containing spaces, hyphens, apostrophes, special characters, numbers and Unicode characters.
- **Response validation:** verifies JSON structure, returned name, country list and response count.
- **Data validation:** checks that country codes contain two characters and probabilities are within the 0–1 range.
- **Authentication:** checks API behavior when an invalid API key is provided.

## Technologies

- C# / .NET
- NUnit
- HttpClient
- System.Text.Json

## API Key Configuration

The API key is stored locally in a private `nationalize-key.json` file on my machine and is loaded during test setup.

The file is **not included in the repository** and is excluded from Git to prevent exposing sensitive credentials.

Expected JSON structure:

```json
{
  "apiKey": "YOUR_API_KEY"
}
```

Update the local file path in the test setup if necessary.

## How to Run

1. Clone the repository.
2. Install the required NuGet packages.
3. Create your local `nationalize-key.json` file with your API key.
4. Update `ApiKeyPath` in the test setup.
5. Build the solution.
6. Run the tests using Visual Studio Test Explorer or:

```bash
dotnet test
```

**Note:** These are educational integration tests against the live Nationalize API. Results may depend on API availability, subscription status and request limits.
