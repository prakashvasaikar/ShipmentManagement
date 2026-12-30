# Shipment Management API

## Project Description
A REST API to create, view and manage shipments using ASP.NET Core.

## Technologies
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger
- Clean Architecture

## Features
- Create shipments
- View all shipments
- View shipment by ID
- Update shipment status
- Validate shipment status transitions

## Shipment Modes
- Air
- Sea
- Road
- Rail

## Shipment Workflow

Draft → Booked → InTransit → CustomsClearance → Delivered → Closed

Draft, Booked and InTransit shipments can also be Cancelled.

Closed and Cancelled shipments cannot return to active status.

## Project Structure

- ShipmentManagement — Web API
- ShipmentManagement.Domain — Entities and Enums
- ShipmentManagement.Appllication — Business Logic
- ShipmentManagement.Infrastructure — Database Context

## Database Setup

Create a database in SQL Server and run this script.

```sql
CREATE TABLE dbo.Shipments
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentNumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerName NVARCHAR(MAX) NOT NULL,
    Origin NVARCHAR(MAX) NOT NULL,
    Destination NVARCHAR(MAX) NOT NULL,
    Mode NVARCHAR(50) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    EstimatedRevenue DECIMAL(18,2) NOT NULL,
    EstimatedCost DECIMAL(18,2) NOT NULL,
    BranchId INT NOT NULL,
    AssignedEmployeeId INT NOT NULL,
    ExpectedDepartureDate DATETIME2 NOT NULL,
    ExpectedArrivalDate DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL
);
```

## API Endpoints

| Method | Endpoint                                 |
|--------|------------------------------------------|
| GET    | /api/Shipments/getShipmentList           |
| GET    | /api/Shipments/getShipmentById1          |
| POST   | /api/Shipments/saveShipment              |
| PATCH  | /api/Shipments/updateShipmentStatusById1 |

## How to Run

1. Open ShipmentManagement.slnx in Visual Studio.
2. Create the SQL Server database and table.
3. Configure the connection string in appsettings.json.
4. Set ShipmentManagement as the startup project.
5. Press F5.
6. Open /swagger in the browser.

## Testing

Use Swagger to test the following scenarios.

- Create a valid shipment.
- Get all shipments.
- Get shipment by ID.
- Change Draft to Booked.
- Reject invalid status transitions.
- Reject duplicate shipment numbers.