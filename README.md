# StorySpoiler.Tests

NUnit and RestSharp API testing project for the StorySpoiler API.

## Technologies
- C#
- .NET 10
- NUnit
- RestSharp

## Tests
- Create Story
- Edit Story
- Get All Stories
- Delete Story
- Create Story Without Required Fields
- Edit Non-Existing Story
- Delete Non-Existing Story

## CI Workflow
GitHub Actions automatically restores dependencies, builds the project and runs all tests on every push to the main branch.

## How to Run
```bash
dotnet test
