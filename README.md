# ☕ Cafebee

[![CI](https://github.com/Juulren/Cafebee/actions/workflows/ci.yml/badge.svg)](https://github.com/Juulren/Cafebee/actions/workflows/ci.yml)

**🌐 Live site: https://cafebee-ovqj.onrender.com** · [Menu](https://cafebee-ovqj.onrender.com/menu.html) · [Book a table](https://cafebee-ovqj.onrender.com/reservations.html) · [Staff dashboard](https://cafebee-ovqj.onrender.com/admin.html) · [API reference](https://cafebee-ovqj.onrender.com/docs)

> Free hosting: if nobody has visited for 15 minutes, the first page takes about a minute to wake up.

Cafebee is a full-stack website for a neighbourhood café. Customers browse an interactive menu, order ahead, track their order, book a table and leave reviews. Staff manage everything from an admin dashboard.

- **Backend:** C# / ASP.NET Core 10 REST API, MVC + SOLID, Entity Framework Core
- **Frontend:** HTML, CSS and plain JavaScript (ES modules), Material-style design with pastel colours and animations
- **Database:** SQLite on your PC (nothing to install); PostgreSQL on [Neon](https://neon.tech) online
- **Hosting:** [Render](https://render.com) runs the website and API from one Docker container, so it works with your PC off
- **Languages:** English, Español, Português and Français, plus light and dark mode

## Screenshots

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/home.jpg" alt="Home page"><br><sub><b>Home</b>: opening status, live weather, favourites</sub></td>
    <td width="50%"><img src="docs/screenshots/home-dark.jpg" alt="Home page in dark mode"><br><sub><b>Dark mode</b>: one click in the header</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/menu.jpg" alt="Menu with live stock"><br><sub><b>Menu</b>: categories, search, live stock on every item</sub></td>
    <td><img src="docs/screenshots/item-dialog.jpg" alt="Item details"><br><sub><b>Item details</b>: quantity limited to what's in stock</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/cart.jpg" alt="Order panel"><br><sub><b>Your order</b>: check out as take away or dine in</sub></td>
    <td><img src="docs/screenshots/track.jpg" alt="Order tracking"><br><sub><b>Track order</b>: live status with your code</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/reservations.jpg" alt="Book a table"><br><sub><b>Book a table</b>: half-hour slots, booking code</sub></td>
    <td><img src="docs/screenshots/menu-es.jpg" alt="Menu in Spanish"><br><sub><b>Español</b> (also Português and Français)</sub></td>
  </tr>
</table>

<p align="center">
  <img src="docs/screenshots/mobile-menu.jpg" alt="Menu on a phone" width="240">
  &nbsp;&nbsp;
  <img src="docs/screenshots/mobile-menu-dark.jpg" alt="Menu on a phone in dark mode" width="240">
  <br><sub>On a phone, light and dark</sub>
</p>

The staff dashboard has its own screenshots in [Staff dashboard](#staff-dashboard).

---

## Contents

1. [Screenshots](#screenshots)
2. [Features](#features)
3. [Staff dashboard](#staff-dashboard)
4. [Requirements](#requirements)
5. [Run it](#run-it)
6. [Deploy online (Render + Neon)](#deploy-online-render--neon)
7. [Project structure](#project-structure)
8. [Architecture](#architecture)
9. [Database](#database)
10. [API reference](#api-reference)
11. [Tests](#tests)
12. [Languages](#languages)
13. [Configuration](#configuration)
14. [How we work on GitHub](#how-we-work-on-github)
15. [Credits](#credits)

---

## Features

### For customers
| Page | What you can do |
|---|---|
| **Home** (`index.html`) | See today's opening status, customer favourites, our story, reviews, opening hours, the live weather with a drink suggestion, and a map |
| **Menu** (`menu.html`) | Filter by category, search, show vegan items only, open an item's details, add items to your order. **Live stock:** see how many are left, updated the moment anyone buys |
| **Order** (on every page) | Review your order, change quantities, check out as take away or dine in, get a tracking code |
| **Track order** (`track.html`) | Follow your order: Received → Preparing → Ready → Picked up (updates every 15 s) |
| **Book a table** (`reservations.html`) | Pick a day, time and party size; get a booking code; look up or cancel a booking |
| **Contact** (`contact.html`) | Send a message, leave a star review, read the FAQ |

### For staff
**Staff dashboard** (`admin.html`): today's numbers, an order board, bookings, the menu with live stock and restocking, categories, review moderation, the contact inbox, and translations for the menu. See [Staff dashboard](#staff-dashboard).

### APIs used
- **Cafebee REST API** (this project): 7 resources with full CRUD
- **[Open-Meteo](https://open-meteo.com)**: current weather, no API key needed
- **[OpenStreetMap](https://www.openstreetmap.org)**: embedded map

---

## Staff dashboard

The dashboard is where the café team runs the day: orders, bookings, the menu, stock, reviews and messages. It works in all four languages, in light and dark mode, and on phones (the menu moves to a bar at the bottom).

| Where | Address |
|---|---|
| Live site | https://cafebee-ovqj.onrender.com/admin.html |
| On your PC | http://localhost:5080/admin.html |

### Signing in

Staff sign in with the **admin key**. It's never shown on the website, and the dashboard forgets it when the browser tab closes.

- **Live site:** the key is created by Render and isn't in this repository. Whoever manages the Render account finds it in **Render → cafebee → Environment → `Admin__ApiKey`** (click the eye icon), and can change it there at any time. Share it only with the café team.
- **On your PC:** the development key in `backend/src/Cafebee.Api/appsettings.Development.json` (see [Run it](#3-open-it)). It doesn't work on the live site.

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/admin-login.jpg" alt="Staff sign-in"><br><sub><b>Sign in</b> with the admin key</sub></td>
    <td width="50%"><img src="docs/screenshots/admin-overview.jpg" alt="Dashboard overview"><br><sub><b>Overview</b>: today's numbers, best sellers, running low</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/admin-orders.jpg" alt="Order board"><br><sub><b>Orders</b>: move each order along, refreshes every 20 s</sub></td>
    <td><img src="docs/screenshots/admin-menu.jpg" alt="Menu and stock"><br><sub><b>Menu</b>: live stock, restock, sold-out and bestseller switches</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/admin-bookings.jpg" alt="Bookings"><br><sub><b>Bookings</b>: confirm, cancel, edit, add phone bookings</sub></td>
    <td><img src="docs/screenshots/admin-overview-dark.jpg" alt="Dashboard in dark mode"><br><sub><b>Dark mode</b> (and four languages) from the rail</sub></td>
  </tr>
</table>

### Sections

| Section | What it's for |
|---|---|
| **Overview** | Orders and revenue today, orders in progress, bookings to confirm, reviews to approve, unread messages, best sellers, and items **running low** with a Restock button. Tap a number to jump to its section |
| **Orders** | Every order as a card. Move it along with one button: **Start preparing → Mark ready → Picked up**. Pending orders can be edited or cancelled; cancelling puts the items back into stock |
| **Bookings** | Upcoming bookings first. **Confirm**, cancel, edit or delete them, and add bookings taken by phone with **New booking** |
| **Menu** | Every item with its photo, price and **live stock**. Restock with the box icon (anything above 0 puts a sold-out item back on sale right away), switch an item to sold out or bestseller, or edit it |
| **Categories** | Add, rename, reorder (Position) or delete categories. A category with items can't be deleted |
| **Reviews** | New reviews wait here. **Approve** to show them on the home page, hide or delete them |
| **Messages** | The contact form inbox. Reply by email, mark as read, delete |

The badges on the rail count what needs attention: orders in progress, bookings to confirm, reviews to approve, unread messages.

### Everyday tasks

| I want to… | Do this |
|---|---|
| Tell a customer their order is ready | **Orders** → the order's card → **Mark ready**. Their tracking page updates within 15 seconds |
| Restock something that sold out | **Overview → Running low → Restock**, or **Menu** → box icon. Every open menu updates instantly |
| Take an item off the menu for today | **Menu** → turn off **Available** |
| Add a new item | **Menu → New item**: photo link, English name and description, category, price, stock. Add the Spanish, Portuguese and French name further down, or leave them empty to show English |
| Confirm a booking | **Bookings → Confirm** |
| Publish a review | **Reviews → Approve** |
| Change the language or theme | The **translate** and **theme** buttons at the bottom of the rail |

---

## Requirements

| Tool | Version | Check with |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | **10.0** or newer | `dotnet --version` |
| [Git](https://git-scm.com/downloads) | any recent version | `git --version` |
| A modern browser | Chrome, Edge, Firefox or Safari | |

You **don't** need to install a database server or Node.js. SQLite is included with the project's NuGet packages.

---

## Run it

### 1. Clone the repository

```bash
git clone https://github.com/Juulren/Cafebee.git
cd Cafebee
```

### 2. Start the app

```bash
dotnet run --project backend/src/Cafebee.Api
```

The first run downloads the NuGet packages, builds the project, creates the database (`backend/src/Cafebee.Api/cafebee.db`) and fills it with the menu and sample data. When you see `Now listening on: http://localhost:5080`, it's ready.

> This command is the same on Windows (PowerShell or CMD), macOS and Linux.

### 3. Open it

| What | URL |
|---|---|
| Website | http://localhost:5080 |
| Admin dashboard | http://localhost:5080/admin.html |
| API reference (try every endpoint) | http://localhost:5080/docs |
| OpenAPI document | http://localhost:5080/openapi/v1.json |

**Admin key (development):** `cafebee-admin-2026`
It's set in `backend/src/Cafebee.Api/appsettings.Development.json`. See [Configuration](#configuration) to change it.

To stop the app, press `Ctrl + C` in the terminal.

### Optional: run the frontend separately

The API serves the website, so you don't need anything else. If you prefer to edit the frontend with **VS Code Live Server**, keep the API running and open `frontend/index.html` with Live Server (port 5500). The frontend detects it and calls the API on port 5080. CORS for ports 5500 is already allowed in development.

### Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet` is not recognized | Install the .NET 10 SDK and open a new terminal |
| `The framework 'Microsoft.NETCore.App', version '10.0.0' was not found` | You have an older SDK. Install .NET 10 |
| `Address already in use` / port 5080 busy | Stop the other process, or run `dotnet run --project backend/src/Cafebee.Api --urls http://localhost:5090` |
| The menu doesn't load | Make sure you opened `http://localhost:5080`, not the HTML file directly (`file://…`) |
| You want fresh sample data | See [Reset the database](#reset-the-database) |

---

## Deploy online (Render + Neon)

Running `dotnet run` only works while your PC is on. Online, Cafebee uses:

| Part | Service | Free plan |
|---|---|---|
| Website + C# API | [Render](https://render.com) web service (Docker) | Sleeps after 15 minutes without visitors; the next visit takes about a minute to wake it up |
| Database | [Neon](https://neon.tech) PostgreSQL | 0.5 GB, doesn't expire |

The app picks the database from its connection string: a SQLite file on your PC, PostgreSQL when it gets a `postgresql://…` address. Tables are created and the menu is loaded on the first start.

### 1. Create the database on Neon
1. Go to [neon.tech](https://neon.tech) and sign up with **Continue with GitHub**.
2. Create a project: name `cafebee`, Postgres 17, region **AWS US East 2 (Ohio)**.
3. On the project dashboard click **Connect** and copy the connection string. It looks like
   `postgresql://neondb_owner:…@ep-….us-east-2.aws.neon.tech/neondb?sslmode=require&channel_binding=require`.
   It contains the password: don't commit it or share it.

### 2. Create the web service on Render
1. Go to [render.com](https://render.com) and sign up with **GitHub**.
2. Click **New → Blueprint**, connect your GitHub account and choose the **Cafebee** repository.
3. Render reads [`render.yaml`](render.yaml) and shows one service, `cafebee`. When it asks for **`ConnectionStrings__Cafebee`**, paste the Neon connection string.
4. Click **Deploy Blueprint**. The first build takes about 5 minutes.
5. Your site's address is at the top of the service page. Ours is https://cafebee-ovqj.onrender.com.

### 3. Sign in as staff
Render creates a random staff key. In Render open **cafebee → Environment**, reveal **`Admin__ApiKey`**, and use it on `/admin.html`. You can replace it with your own value there.

### Updating the live site
Every merge to `main` deploys automatically once CI passes (`autoDeployTrigger: checksPass`). CI builds the same Docker image and tests it against SQLite and a real PostgreSQL first.

### Try the production container on your PC (optional)
With [Docker Desktop](https://www.docker.com/products/docker-desktop/) running:

```bash
docker build -t cafebee .
docker run -p 8080:10000 cafebee
```

Open http://localhost:8080. Without a connection string it uses SQLite inside the container, so the data is lost when the container stops.

---

## Project structure

```
Cafebee/
├── backend/
│   ├── Cafebee.sln
│   ├── dotnet-tools.json            # dotnet-ef as a local tool
│   ├── src/Cafebee.Api/
│   │   ├── Controllers/             # C of MVC: HTTP only, no business logic
│   │   ├── Models/                  # M of MVC: entities with their own rules (Order, Reservation…)
│   │   ├── DTOs/                    # V of MVC: what the API returns and accepts (JSON)
│   │   ├── Services/                # Business logic, behind interfaces
│   │   ├── Repositories/            # Data access, behind interfaces
│   │   ├── Data/                    # DbContext (SQLite + PostgreSQL), configurations, migrations, seed
│   │   ├── Mappings/                # Entity ↔ DTO conversion
│   │   ├── Filters/                 # [AdminOnly] (X-Admin-Key header)
│   │   ├── Middleware/              # Exceptions → Problem Details responses
│   │   ├── Options/                 # Typed settings (opening hours, admin key)
│   │   ├── Extensions/              # Dependency injection setup, database, static frontend
│   │   └── Program.cs
│   └── tests/Cafebee.Tests/         # xUnit: domain, services and API tests
├── frontend/
│   ├── index.html, menu.html, track.html, reservations.html, contact.html, admin.html
│   ├── css/                         # tokens · base · components · layout · pages · admin
│   └── js/
│       ├── config.js                # Café details (address, hours, location), API address
│       ├── core/                    # HTTP client, API modules, cart, formatting
│       ├── ui/                      # Layout, cart, dialogs, snackbar, animations…
│       ├── services/                # Open-Meteo weather
│       ├── admin/                   # Admin API client, form builder, dashboard sections
│       ├── i18n/                    # Translations (es, pt, fr) and the t() helper
│       └── pages/                   # One script per page
├── docs/screenshots/                # Pictures used in this README
├── tools/
│   ├── screenshots.mjs              # Retakes the README screenshots (headless Edge/Chrome)
│   └── i18n-check.mjs               # Checks every interface string is translated
├── Dockerfile                       # One image with the API and the website (used by Render)
├── render.yaml                      # Render Blueprint: web service, health check, env vars
└── .github/                         # CI workflow + smoke test script, issue and PR templates
```

---

## Architecture

```mermaid
flowchart LR
    Browser["Browser<br/>HTML · CSS · JS"] -- "fetch (JSON)" --> Controllers
    subgraph API["Cafebee.Api (ASP.NET Core)"]
        Controllers --> Services
        Services --> Repositories
        Repositories --> DbContext["CafebeeDbContext<br/>(EF Core)"]
    end
    DbContext -- "on your PC" --> SQLite[("cafebee.db<br/>SQLite")]
    DbContext -- "online" --> Neon[("Neon<br/>PostgreSQL")]
    Browser -- "weather" --> OpenMeteo["Open-Meteo API"]
    Browser -- "map" --> OSM["OpenStreetMap"]
```

A request goes **Controller → Service → Repository → DbContext → database**, and each layer only knows the interface of the next one.

### MVC
| Part | Where | Example |
|---|---|---|
| **Model** | `Models/` | `Order` calculates its own total and only lets the status move forward |
| **View** | `DTOs/` (JSON) | `OrderTrackingDto` shows a customer their order without the phone number |
| **Controller** | `Controllers/` | `OrdersController` maps HTTP to `IOrderService` and returns status codes |

### SOLID
| Principle | How Cafebee applies it |
|---|---|
| **S**ingle responsibility | Controllers only handle HTTP, services hold business logic, repositories only access data. `ReservationPolicy` only decides whether a booking is allowed. `GlobalExceptionHandler` only turns errors into responses. |
| **O**pen/closed | `Repository<T>` is extended by `MenuItemRepository`, `OrderRepository`… without being changed. In the dashboard, a new section is a new view module; the shell doesn't change. |
| **L**iskov substitution | Every entity inherits `BaseEntity` and works anywhere a `Repository<T>` is used. |
| **I**nterface segregation | `IRepository<T>` is split into `IReadRepository<T>` and `IWriteRepository<T>`. |
| **D**ependency inversion | Controllers depend on `I…Service`, services on `I…Repository`, `IReservationPolicy` and `ICafeClock`. The database (SQLite or PostgreSQL) is chosen from configuration without touching any repository. The concrete classes are chosen in one place: `Extensions/ServiceCollectionExtensions.cs`. |

### OOP
- **Encapsulation:** `Order.Status` and `Order.Total` have private setters; they only change through `AddItem()` and `ChangeStatus()`.
- **Inheritance:** all entities inherit `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`); specific repositories inherit `Repository<T>`.
- **Polymorphism:** services are used through interfaces; `GlobalExceptionHandler` picks the status code from the exception type.
- **Abstraction:** `BaseEntity` is abstract; the frontend uses classes such as `HttpClient`, `Cart` and `ApiError`.

### Business rules
- Order prices always come from the menu, never from the browser.
- Every item has a stock count. An order takes stock with one atomic database update inside a transaction, so the last unit can't be sold twice. At 0 the item becomes unavailable for everyone, instantly, until staff restock it. Cancelling an order puts its stock back.
- Sold-out items can't be ordered. Dine-in orders need a table number.
- Orders move Pending → Preparing → Ready → Completed (or Cancelled), never backwards; only pending orders can be edited.
- Bookings: not in the past, between 08:00 and 19:00, up to 60 days ahead, 1–12 guests, at most 30 guests per hour.
- Categories that still have items, and items that appear in past orders, can't be deleted.
- New reviews are hidden until staff approve them.
- Customers use random 8-character codes (e.g. `K7M2Q9TX`) to track orders and manage bookings, so public URLs never expose database ids.

---

## Database

**Entity Framework Core 10** with two providers:

| Where | Database | Migrations |
|---|---|---|
| Your PC | SQLite file `backend/src/Cafebee.Api/cafebee.db` | `Data/Migrations/` (`CafebeeDbContext`) |
| Online | PostgreSQL on Neon | `Data/Migrations/Postgres/` (`PostgresCafebeeDbContext`) |

The database is created on startup, migrations are applied automatically, and an empty database is filled with:

- 6 categories and 48 menu items (with stock photos)
- 6 reviews, 3 orders, 3 bookings and 2 contact messages, so the dashboard has something to show

### Tables
| Table | Main columns |
|---|---|
| `Categories` | Name (unique), Description, Icon, SortOrder |
| `MenuItems` | Name, Description, Price, ImageUrl, Calories, IsAvailable, IsFeatured, IsVegan, CategoryId → Categories |
| `Orders` | TrackingCode (unique), CustomerName, CustomerPhone, Type, TableNumber, Notes, Status, Total |
| `OrderItems` | OrderId → Orders, MenuItemId → MenuItems, MenuItemName, UnitPrice, Quantity |
| `Reservations` | Code (unique), CustomerName, Email, Phone, Date, Time, PartySize, Notes, Status |
| `Reviews` | AuthorName, Rating (1–5, check constraint), Comment, IsApproved |
| `ContactMessages` | Name, Email, Subject, Message, IsRead |

Every table also has `Id`, `CreatedAt` and `UpdatedAt`.

To browse the data, open `cafebee.db` with [DB Browser for SQLite](https://sqlitebrowser.org/) or the SQLite extension for VS Code.

### Reset the database
Stop the app, delete the database files and start it again:

```bash
# macOS / Linux / Git Bash
rm backend/src/Cafebee.Api/cafebee.db*
```

```powershell
# Windows PowerShell
Remove-Item backend/src/Cafebee.Api/cafebee.db*
```

### Change the model (migrations)
After editing an entity:

```bash
cd backend
dotnet tool restore
# SQLite (your PC)
dotnet ef migrations add <MigrationName> --project src/Cafebee.Api --context Cafebee.Api.Data.CafebeeDbContext --output-dir Data/Migrations
# PostgreSQL (online)
dotnet ef migrations add <MigrationName> --project src/Cafebee.Api --context Cafebee.Api.Data.PostgresCafebeeDbContext --output-dir Data/Migrations/Postgres
```

Add both, so your PC and the live site stay in sync. Use the full context names: the short name `CafebeeDbContext` also matches the PostgreSQL context. Migration names must be unique, so give the PostgreSQL one a `Postgres` suffix. The next start applies them.

---

## API reference

Base URL: `http://localhost:5080`. Open **http://localhost:5080/docs** to try everything from the browser.
🔒 = staff only: send the header `X-Admin-Key: <your key>`.
Every endpoint answers in the language of the `Accept-Language` header (or `?lang=es`): English, Spanish, Portuguese or French.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/categories` | List categories with item counts |
| GET | `/api/categories/{id}` | One category |
| POST · PUT · DELETE 🔒 | `/api/categories[/{id}]` | Create, update, delete |
| GET | `/api/menuitems?categoryId=&search=&featured=&available=` | List and filter menu items |
| GET | `/api/menuitems/{id}` | One menu item |
| GET | `/api/menuitems/stock` | Stock of every item `[{ id, stock, isAvailable }]` |
| GET | `/api/menuitems/stock/stream` | **Live stock** (Server-Sent Events): a `snapshot`, then a `stock` event after every sale or restock |
| PATCH 🔒 | `/api/menuitems/{id}/stock` | Restock `{ "stock": 20 }` (above 0 puts the item back on sale) |
| POST · PUT · DELETE 🔒 | `/api/menuitems[/{id}]` | Create, update, delete |
| POST | `/api/orders` | Place an order |
| GET | `/api/orders/track/{code}` | Track an order by its code |
| GET 🔒 | `/api/orders?status=` | List orders |
| GET · PUT · DELETE 🔒 | `/api/orders/{id}` | Read, edit (pending only), delete |
| PATCH 🔒 | `/api/orders/{id}/status` | Change status `{ "status": "Preparing" }` |
| POST | `/api/reservations` | Book a table |
| GET | `/api/reservations/code/{code}` | Look up a booking |
| PATCH | `/api/reservations/code/{code}/cancel` | Cancel a booking |
| GET 🔒 | `/api/reservations?date=&status=` | List bookings |
| GET · PUT · DELETE 🔒 | `/api/reservations/{id}` | Read, edit, delete |
| PATCH 🔒 | `/api/reservations/{id}/status` | Confirm or cancel |
| GET | `/api/reviews` | Approved reviews |
| GET | `/api/reviews/summary` | Average rating and count |
| POST | `/api/reviews` | Leave a review (waits for approval) |
| GET 🔒 | `/api/reviews/all` | All reviews |
| GET · PUT · DELETE 🔒 | `/api/reviews/{id}` | Read, edit/approve, delete |
| POST | `/api/contactmessages` | Send a message |
| GET · PUT · DELETE 🔒 | `/api/contactmessages[/{id}]` | Read, mark read, delete |
| GET 🔒 | `/api/stats` | Dashboard numbers |
| GET | `/api/health` | Health check |

### Example

```bash
curl -X POST http://localhost:5080/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName":"Ana Torres","customerPhone":"555-0101","type":"TakeAway","items":[{"menuItemId":6,"quantity":2}]}'
```

Errors use the standard [Problem Details](https://www.rfc-editor.org/rfc/rfc9457) format:

```json
{
  "status": 400,
  "title": "Request not allowed",
  "detail": "'Seeded Rye Loaf' is sold out right now."
}
```

| Status | When |
|---|---|
| 200 / 201 / 204 | OK / created / deleted |
| 400 | Invalid data or a business rule was broken |
| 401 | Missing or wrong `X-Admin-Key` |
| 404 | Not found |
| 409 | Conflict (duplicate name, item still in use) |

---

## Tests

```bash
cd backend
dotnet test
```

50 xUnit tests:
- **Domain:** order totals, status workflow, reservation rules, reference codes
- **Services:** prices from the menu, sold-out items, booking rules with a fake clock, café time zone, Neon connection URLs, duplicate categories, review moderation (in-memory SQLite)
- **API:** real HTTP calls with `WebApplicationFactory` (401 without the key, 404 Problem Details, place and track an order)

The tests use their own temporary database and never touch `cafebee.db`.

GitHub Actions runs them on every push and pull request, then builds the Docker image and runs [`.github/scripts/smoke-test.sh`](.github/scripts/smoke-test.sh) against it twice: once with SQLite and once with a real PostgreSQL.

---

## Languages

The website and the staff dashboard work in **English, Español, Português and Français**. Pick one with the language button in the header (or in the menu on phones, or in the dashboard rail). The first visit uses the browser's language, and the choice is remembered.

| What | How it's translated |
|---|---|
| Interface text | `frontend/js/i18n/es.js`, `pt.js`, `fr.js`. The English text is the key, so `t("Book a table")` returns `"Reservar mesa"` in Spanish |
| Menu items and categories | Stored in the database (`Translations` column, JSON) and returned by the API in the language the browser asks for (`Accept-Language` header or `?lang=es`). Staff can edit them in the item and category forms |
| Error messages from the API | `backend/src/Cafebee.Api/Localization/Messages.cs` |
| Dates, times, prices, weekdays | Formatted by the browser for the language (`Intl`) |

Check that every string is translated (CI runs this too):

```bash
node tools/i18n-check.mjs
```

**Add a language:** copy `frontend/js/i18n/es.js` to e.g. `de.js` and translate the values, add it to `LANGUAGES` in `frontend/js/i18n/i18n.js`, add the code to `Language.Supported` in `backend/src/Cafebee.Api/Localization/Language.cs`, and add translations in `Messages.cs` and in the menu (dashboard or `Data/Seed/MenuTranslations.cs`).

---

## Configuration

Backend settings live in `backend/src/Cafebee.Api/appsettings.json` (and `appsettings.Development.json` for local overrides).

| Setting | Default | Meaning |
|---|---|---|
| `ConnectionStrings:Cafebee` | `Data Source=cafebee.db` | SQLite file (relative to the API project folder), or a `postgresql://…` URL for PostgreSQL |
| `Admin:ApiKey` | `cafebee-admin-2026` in Development, empty otherwise | Staff key. If empty, staff endpoints are locked |
| `Cafe:TimeZone` | `America/Mexico_City` | The café's time zone. Servers run on UTC, so "today" and "already past" use this |
| `Cafe:OpensAt` / `ClosesAt` / `LastReservationAt` | `08:00` / `20:00` / `19:00` | Opening hours used for bookings |
| `Cafe:MaxGuestsPerHour` | `30` | Booking capacity per hour |
| `Cafe:MaxDaysAhead` | `60` | How far ahead people can book |
| `Cors:AllowedOrigins` | Live Server ports in Development | Other origins allowed to call the API |
| `Frontend:Path` | `../../../frontend` | Folder the API serves the website from |

**Change the admin key** without editing files by setting an environment variable before `dotnet run`:

```powershell
# Windows PowerShell
$env:Admin__ApiKey = "my-secret-key"
```

```bash
# macOS / Linux
export Admin__ApiKey="my-secret-key"
```

> The development key is in the repository on purpose so the project runs out of the box. Always use your own key outside your computer.

Frontend settings (café name, address, phone, map location, opening hours shown on the site) are in `frontend/js/config.js`. Keep the hours in sync with the `Cafe` section above.

---

## How we work on GitHub

Every change goes through an **issue → branch → pull request → review → merge** cycle.

1. **Issue:** describe the task with the *Feature request* or *Bug report* template and add a label (`backend`, `frontend`, `testing`, `devops`, `documentation`).
2. **Branch** from `main`, named after the type of work:
   `feature/<name>`, `fix/<name>`, `test/<name>`, `docs/<name>`, `chore/<name>`.
3. **Commits** follow [Conventional Commits](https://www.conventionalcommits.org): `feat(backend): …`, `fix(frontend): …`, `test: …`, `docs: …`, `chore: …`.
4. **Pull request** into `main` using the PR template. Write `Closes #<issue>` so the issue closes on merge.
5. **CI** (`.github/workflows/ci.yml`) builds the backend and runs the tests. Merge only when it's green.

See [CONTRIBUTING.md](CONTRIBUTING.md) for the details.

---

## Credits

- Food and café photos: free stock photos from [Unsplash](https://unsplash.com) ([Unsplash License](https://unsplash.com/license)).
- Icons: [Material Symbols](https://fonts.google.com/icons) (Apache 2.0).
- Fonts: [Fraunces](https://fonts.google.com/specimen/Fraunces) and [Nunito](https://fonts.google.com/specimen/Nunito) (SIL Open Font License).
- Weather: [Open-Meteo](https://open-meteo.com) (CC BY 4.0). Map: © [OpenStreetMap](https://www.openstreetmap.org/copyright) contributors.

Cafebee, its address and phone number are fictional.
