# Golden Raspberry Awards Web API

This project is a API RESTful with indicators of the Golden Raspberry Awards.

## Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0)
- [VS Code](https://code.visualstudio.com/) or your preferred IDE.

### Get the code

Clone this repo:

```bash
git clone https://github.com/allisondsantos/golden-raspberry-awards.git
```

### Execute this project

To run the project using the .NET CLI:

1. Ensure you have the .NET 10.0 SDK installed.
2. Open a terminal in the project root directory.
3. Run the API:

```bash
dotnet run --project src/Golden.Raspberry.Awards.WebAPI/
```

4. The API will start and you can access Swagger documentation at `http://localhost:8080/swagger` (or the port shown in the terminal).

Alternatively, you can run the project from Visual Studio by pressing F5 or selecting 'Start Debugging'.

### Running Tests

To run all tests using the .NET CLI:

1. Open a terminal in the project root directory.
2. Run the following command:

```bash
dotnet test
```

This will build the solution and execute all tests in the test project. Test results will be displayed in the terminal.
