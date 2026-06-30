# Films Blazor — web client

Blazor WebAssembly app for a film catalog: browse films, user profiles, admin panel, film chat and private messages via SignalR.

Backend API: [films_api](https://github.com/Development-Bulat/dotnet-api-apps/tree/main/films_api).

## Features

- Login / registration
- Film catalog with search and filters
- Film detail page with group chat
- Private messages between users
- Admin: users CRUD, all messages moderation, add films

## Stack

- .NET 8, Blazor WebAssembly
- SignalR client
- Bootstrap UI

## Configuration

API URL is in `Api_Blazor/wwwroot/appsettings.json` (safe to commit — localhost only):

```json
{
  "ApiBaseUrl": "http://localhost:5293/"
}
```

Change `ApiBaseUrl` if your API runs on another host/port.

## Run locally

1. Start the API first (`films_api`, port **5293**)
2. Then run Blazor:

```bash
cd Api_Blazor
dotnet restore
dotnet run
```

Open: `http://localhost:5157`

## Project structure

```
Api_Blazor/
├── Pages/           # Films, FilmDetail, Login, AdminPanel, chat
├── ApiRequest/      # HTTP client, SignalR ChatService, models
├── Layout/
└── wwwroot/
    └── appsettings.json   # ApiBaseUrl
```

## Author

GitHub: [Development-Bulat](https://github.com/Development-Bulat)
