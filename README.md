# CurrencyTrackerAPI

REST API built with C# / ASP.NET Core to fetch real-time currency exchange rates and keep a history of past queries.

🔗 See more projects in my portfolio: [Contra](https://contra.com/lucas_aguilera_6fn7g69r)

## 🚀 Features

- **Current exchange rate:** gets the exchange rate between two currencies (e.g. USD → ARS) from an external rates provider.
- **Query history:** every query is automatically saved to the database, so you can retrieve the history of consulted rates along with the exact date and time.
- **Interactive documentation** with Swagger, to test the endpoints directly from the browser.
- **JWT authentication:** protected endpoints that require registration/login and a valid token.

## 🛠️ Tech Stack

- ASP.NET Core (C#)
- Entity Framework Core (migrations and persistence)
- Swagger / OpenAPI
- Relational database (SQL Server)
- JWT (JSON Web Tokens) for authentication

## 🔐 Authentication

- `POST /api/Auth/register`: registers a new user.
- `POST /api/Auth/login`: validates credentials and returns a JWT.

Example response:

```json
{ "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." }
```

The `/api/Currency/*` endpoints require this token (header `Authorization: Bearer {token}`).

## 📌 Main Endpoints

### `GET /api/Currency/latest`

Returns the current exchange rate between two currencies.

Query parameters:

| Name | Type | Description |
|------|------|-------------|
| `base_Currency` | string | Base currency (e.g. USD) |
| `target` | string | Target currency (e.g. ARS) |

Example response:

```json
{ "baseCurrency": "USD", "targetCurrency": "ARS", "exchangeRate": 1497.2898 }
```

### `GET /api/Currency/history`

Returns the history of consulted rates for a currency pair.

Query parameters:

| Name | Type | Description |
|------|------|-------------|
| `base_Currency` | string | Base currency (e.g. USD) |
| `target` | string | Target currency (e.g. ARS) |

Example response:

```json
[
  {
    "id": 1,
    "baseCurrency": "USD",
    "targetCurrency": "ARS",
    "exchangeRate": 1497.2898,
    "consultedAt": "2026-08-21T14:53:29.8224358"
  }
]
```

## 📷 Screenshots

- Overview (Swagger + Authorize): [Swagger](https://github.com/lucasaguilera006-ai/currency-tracker-api/blob/main/Screenshot-CurrencyTrackerAPI-Swagger.png)
- `/latest` endpoint in action: [GET latest](https://github.com/lucasaguilera006-ai/currency-tracker-api/blob/main/Screenshot-CurrencyTrackerAPI-GET.png)
- Authentication (401 without token): [401 Unauthorized](https://github.com/lucasaguilera006-ai/currency-tracker-api/blob/main/Screenshot-CurrencyTrackerAPI-401.png)

## ▶️ Running Locally

1. Clone the repository:

   ```bash
   git clone https://github.com/lucasaguilera006-ai/currency-tracker-api.git
   cd currency-tracker-api
   ```

2. Set your database connection string in `appsettings.json`.
3. Apply the migrations:

   ```bash
   dotnet ef database update
   ```

4. Run the project:

   ```bash
   dotnet run
   ```

5. Open Swagger in your browser (by default at `http://localhost:5243/swagger`) to test the endpoints.

## 📄 License

This project was developed as a portfolio showcase.
