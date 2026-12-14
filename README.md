# AgriConnect

AgriConnect is a service-oriented platform that connects farmers, suppliers, agriculture officers and administrators. It was built for CSE5203 Service Oriented Computing (PRAC1).

The system is split into independent .NET Web API services. Each service has its own database, its own login and its own port.

## Repository structure

```
AgriConnect/
├── OfficerService/          Agriculture Officer service (.NET 10 Web API)
├── AdminService/            Administrator service (.NET 10 Web API)
├── SupplierService/         Supplier service (.NET 10 Web API)
├── Backend/FarmerService/   Farmer service (.NET Web API)
├── Frontend/                Farmer web app (React and Vite)
├── ClientApp/               Client app for the Officer and Admin services
└── AgriConnect.slnx         Solution file for the .NET projects
```

## Services, ports and databases

| Service | URL | Database | Role in the platform |
|---|---|---|---|
| Officer Service | http://localhost:5190 | AgriConnectDb | Verify supply requests, compliance reports, advice to farmers |
| Admin Service | http://localhost:5290 | AdminDb | User accounts, activity and transaction monitoring, analytics |
| Supplier Service | http://localhost:5390 | SupplierDb | Inventory, quotations, delivery status |
| Farmer Service | http://localhost:5058 | AgriConnectFarmerDB | Farmer requests and orders |
| Client App | http://localhost:5300 | none | Screens for the Officer and Admin services |
| Farmer web app | usually http://localhost:5173 | none | Screens for the Farmer service |

Every API shows interactive documentation at `/scalar` (for example http://localhost:5190/scalar) and a landing page at its root URL where one exists.

## Requirements

- .NET 10 SDK
- SQL Server Express (the default connection strings use `Server=.\SQLEXPRESS`)
- Node.js (only for the Farmer web app)
- Entity Framework tool: `dotnet tool install --global dotnet-ef`

If your SQL Server instance has a different name, change `ConnectionStrings` in each service's `appsettings.json` on your own machine. Do not commit that change.

## How to run

Build everything once from the repository root:

```
dotnet build
```

If the restore fails with "Cannot create a file when that file already exists", run `dotnet restore --disable-parallel` and build again.

Start each service in its own terminal.

### Officer Service and Admin Service

```
cd OfficerService
dotnet run
```

```
cd AdminService
dotnet run
```

On the first run in the Development environment both services apply their migrations and load demo data.

### Supplier Service

```
cd SupplierService
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Create a supplier account with `POST /api/auth/register` in the Scalar page. No demo data is loaded for this service.

### Farmer Service and Farmer web app

```
cd Backend\FarmerService
dotnet run
```

```
cd Frontend
npm install
npm run dev
```

If a `Migrations` folder exists in the Farmer service, run `dotnet ef database update` first.

### Client App (Officer and Admin screens)

```
cd ClientApp
dotnet run
```

Open http://localhost:5300, choose Officer or Admin, and check that the Service address box matches the service URL in the table above.

## Demo accounts

| Service | Email | Password |
|---|---|---|
| Officer | officer@agriconnect.lk | Demo@123 |
| Admin | admin@agriconnect.lk | Demo@123 |

These accounts and the sample data (supply requests, compliance reports, users, transactions, activity) are created automatically for demonstration. To reset a service to its demo data, run `dotnet ef database drop` inside the service folder and start it again.

## How the services work together

- Each service owns its data. Services refer to each other only by ID (for example `FarmerId`, `SupplyRequestId`), never through a shared database.
- Each service issues and checks its own JWT tokens. The role in the token (Officer, Admin, Supplier) controls access.
- Planned service-to-service calls use HTTP:
  - Farmer to Supplier: `POST /api/requests`, `PUT /api/quotations/{id}/accept`
  - Farmer to Officer: `POST /api/verification`
  - Farmer and Supplier to Admin: `POST /api/monitoring/activity`, `POST /api/monitoring/transactions`
- These receiving endpoints are open for now so that the services can be tested. They should be protected with a service key before any real use.

## Team and contributions

| Part | Contributor |
|---|---|
| Officer Service, Admin Service, Client App, repository setup | Team leader |
| Farmer Service and Farmer web app | Farmer member |
| Supplier Service | Added by the team leader because the Supplier member could not access GitHub before the submission deadline (device problem). The Supplier member will review, test and extend it before the presentation. |

## Known limitations

- The Farmer service calls to the Officer, Supplier and Admin services are not connected yet, so each service is demonstrated on its own.
- The JWT keys in `appsettings.json` are sample values for the assignment and must be replaced for any real deployment.
- The Client App covers the Officer and Admin services only.
