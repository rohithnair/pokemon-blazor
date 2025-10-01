# Pokemon Blazor App

A Blazor Server application that displays Pokemon data from Kontent.ai CMS with interactive image galleries using MudBlazor components.

## Features

- 🎮 Display Pokemon list with details (Name, Height, Weight, Abilities)
- 🖼️ Interactive image carousel showing Pokemon card images (Main, Front, Back)
- 🔄 Toggle image visibility with expandable rows
- 📱 Responsive design using MudBlazor components
- 🌐 Real-time updates with Blazor Server

## Screenshots

### Pokemon List View
![Pokemon List](main_app.png)
*Main Pokemon table showing basic information with toggle buttons*

### Interactive Image Carousel
![Image Carousel](carousel.png)
*MudBlazor carousel displaying Main Card, Front, and Back images*

### Kontent.ai Pokemon content type
![Image Carousel](kontent-pokemon.png)
*Kontent.ai Pokemon content type*

### Kontent.ai Pokemon list content type
![Image Carousel](kontent-pokemon-list.png)
*Kontent.ai Pokemon list linked content type*

### Kontent.ai Pokemon content. Example of Pikachu
![Image Carousel](kontent-pokemon-pikachu.png)
*Kontent.ai Pokemon list linked content type*

### Kontent.ai Pokemon list content. Example of published content
![Image Carousel](kontent-pokemon-list-content.png)
*Kontent.ai Pokemon list linked content type*

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- Kontent.ai account and project

## Project Structure

```
PokemonBlazorApp/
├── PokemonApp/
│   └── PokemonApp/
│       ├── Components/
│       │   ├── Pages/
│       │   │   ├── Pokemons.razor          # Main Pokemon display page
│       │   │   └── Pokemons.razor.cs       # Code-behind with data logic
│       │   └── _Imports.razor              # Global using statements
│       ├── Models/
│       │   ├── *.Generated.cs              # Kontent.ai generated models
│       │   └── Pokemon.cs                  # Custom models (if any)
│       ├── wwwroot/                        # Static files
│       ├── Program.cs                      # App configuration
│       └── PokemonApp.csproj              # Project file
├── .gitignore
└── README.md
```

## Kontent.ai Setup

### Content Structure

The application expects the following Kontent.ai content structure:

1. **Content Type: `pokemon_list`**
   - Field: `pokemons` (Linked items field)
   - Links to multiple Pokemon items

2. **Content Type: `pokemon` (codename: `a_list_of_pokemons`)**
   - `title` (Text field)
   - `height` (Text field)
   - `weight` (Text field)
   - `abilities` (Rich text field)
   - `main_card_image` (Asset field)
   - `front_image` (Asset field)
   - `back_image` (Asset field)

### Environment Variables

The application uses the following configuration:

| Variable | Description | Required | Example |
|----------|-------------|----------|---------|
| `Kontent:EnvironmentId` | Your Kontent.ai Environment ID | Yes | `93d8a9a6-3a24-008c-1f7f-3e5560336ad8` |
| `Kontent:ApiKey` | Kontent.ai Production API Key | Yes | `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...` |

## Installation & Setup

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd PokemonBlazorApp
```

### 2. Configure User Secrets (Recommended)

For development, use .NET User Secrets to store sensitive configuration:

```bash
cd PokemonApp/PokemonApp
dotnet user-secrets init
dotnet user-secrets set "Kontent:EnvironmentId" "your-environment-id"
dotnet user-secrets set "Kontent:ApiKey" "your-production-api-key"
```

### 3. Alternative: Configuration Files

You can also configure via `appsettings.json` (not recommended for production):

```json
{
  "Kontent": {
    "EnvironmentId": "your-environment-id",
    "ApiKey": "your-production-api-key"
  }
}
```

### 4. Install Dependencies

```bash
cd PokemonApp/PokemonApp
dotnet restore
```

## Getting Kontent.ai Credentials

### Environment ID
1. Go to your Kontent.ai project
2. Navigate to **Project settings** > **API keys**
3. Copy the **Environment ID**

### Production API Key
1. In **Project settings** > **API keys**
2. Create a new **Production API key**
3. Copy the generated key

## Running the Application

### Development Mode

```bash
cd PokemonApp/PokemonApp
dotnet run
```

The application will start on `http://localhost:5261`

### Production Build

```bash
dotnet publish -c Release -o ./publish
```

### Using Visual Studio

1. Open `PokemonApp.sln`
2. Set `PokemonApp` as startup project
3. Press `F5` or click **Start**

## Project Dependencies

### NuGet Packages

- **Kontent.Ai.Delivery** (18.3.0) - Kontent.ai SDK for content delivery
- **MudBlazor** (8.12.0) - Material Design component library

### Key Components

- **Blazor Server** - Server-side rendering with real-time updates
- **MudBlazor** - UI component library for Material Design
- **Kontent.ai Delivery SDK** - Content management integration

## Usage

1. **Navigate to the homepage** (`/`) to view the Pokemon list
2. **Click "Show Images"** to expand and view Pokemon image carousel
3. **Use carousel navigation** to browse through different Pokemon images
4. **Click "Hide Images"** to collapse the image view

## Code Generation

The project uses Kontent.ai Model Generator for strongly-typed models:

### Generating Models

```bash
# Install the generator tool
dotnet tool install -g Kontent.Ai.ModelGenerator

# Generate models (run from project root)
KontentModelGenerator --environmentid "your-env-id" --apikey "your-api-key" --namespace "KontentAiModels"
```

Generated files:
- `PokemonList.Generated.cs`
- `AListOfPokemons.Generated.cs`

## Development Notes

### Interactive Components

The application uses `@rendermode InteractiveServer` for:
- Button click handling
- Dynamic UI updates
- Real-time state management

### Asset Handling

Pokemon images are accessed via:
```csharp
// Access asset URL
pokemon.MainCardImage.First().Url
pokemon.FrontImage.First().Url  
pokemon.BackImage.First().Url
```

### Debugging

Console logging is available in the browser developer tools:
- `F12` > Console tab
- Look for Pokemon interaction logs

## Troubleshooting

### Common Issues

1. **"Items collection returns null"**
   - Check Kontent.ai content structure
   - Verify Environment ID and API key
   - Ensure content is published

2. **"Button clicks not working"**
   - Verify `@rendermode InteractiveServer` is set
   - Check method is `public`
   - Confirm `StateHasChanged()` is called

3. **"MudBlazor components not found"**
   - Verify `@using MudBlazor` in `_Imports.razor`
   - Check `AddMudServices()` in `Program.cs`

### Logs

Check console output for:
```
ShowDetails called for: [Pokemon Name]
Pokemon [Name] ShowDetails is now: [true/false]
```

## Deployment

### Azure App Service

1. Configure Application Settings in Azure portal:
   ```
   Kontent__EnvironmentId = your-environment-id
   Kontent__ApiKey = your-production-api-key
   ```

2. Deploy using Visual Studio or Azure CLI

### Docker (Optional)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PokemonApp/PokemonApp.csproj", "PokemonApp/"]
RUN dotnet restore "PokemonApp/PokemonApp.csproj"
COPY . .
WORKDIR "/src/PokemonApp"
RUN dotnet build "PokemonApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PokemonApp.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PokemonApp.dll"]
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues related to:
- **Kontent.ai**: [Kontent.ai Documentation](https://kontent.ai/learn)
- **MudBlazor**: [MudBlazor Documentation](https://mudblazor.com/)
- **Blazor**: [Microsoft Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)