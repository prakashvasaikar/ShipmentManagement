# Shipment Management API

## Project Description

Shipment Management API is a RESTful API developed using ASP.NET Core Web API.

The system allows users to create shipments, search shipments, update shipment statuses, maintain status history, and view management summaries.

## Technologies

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger
- xUnit
- Layered Architecture

## Features

- Create shipments
- View all shipments
- View shipment by ID
- Search shipments using filters
- Pagination and sorting
- Estimated profit calculation
- Update shipment status
- Validate shipment status transitions
- Shipment status history
- Management summary
- Delayed shipment calculation
- Automated unit tests
- Global exception handling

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

- ShipmentManagement — Web API and Controllers
- ShipmentManagement.Domain — Entities, Enums and Business Rules
- ShipmentManagement.Appllication — Services, Interfaces and DTOs
- ShipmentManagement.Infrastructure — Database Context
- ShipmentManagement.Tests — Automated Unit Tests

## Database Setup

### Step 1 — Create Database

Create a database named `ShipmentManagementDb` in SQL Server.

### Step 2 — Create Shipments Table

```sql
CREATE TABLE dbo.Shipments
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentNumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerName NVARCHAR(MAX) NOT NULL,
    Origin NVARCHAR(MAX) NOT NULL,
    Destination NVARCHAR(MAX) NOT NULL,
    Mode NVARCHAR(20) NOT NULL,
    Status NVARCHAR(30) NOT NULL,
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

### Step 3 — Create Shipment Status History Table

```sql
CREATE TABLE dbo.ShipmentStatusHistory
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentId INT NOT NULL,
    PreviousStatus NVARCHAR(30) NOT NULL,
    NewStatus NVARCHAR(30) NOT NULL,
    ChangedAt DATETIME2 NOT NULL,
    ChangedByEmployeeId INT NOT NULL,

    CONSTRAINT FK_ShipmentStatusHistory_Shipments
        FOREIGN KEY (ShipmentId)
        REFERENCES dbo.Shipments(Id)
);
```

### Step 4 — Configure Connection String

Update the connection string in `appsettings.json`.

Example for SQL Server LocalDB

```json
{
  "ConnectionStrings": {
    "ShipmentManagementDbStr": "Server=(localdb)\\MSSQLLocalDB;Database=ShipmentManagementDb;Trusted_Connection=True;"
  }
}
```

Use your actual SQL Server instance and database name.

## API Endpoints

| Method | Endpoint                                    | Description            |
|--------|----------------------------------------------------------------------|
| POST   | /api/Shipments/saveShipmentDetail           | Create shipment        |
| GET    | /api/Shipments/getShipmentList              | Get all shipments      |
| GET    | /api/Shipments/getShipmentById{id}          | Get shipment by ID     |
| GET    | /api/Shipments/search                       | Search shipments       |
| PATCH  | /api/Shipments/updateShipmentStatusById{id} | Update shipment status |
| GET    | /api/Shipments/summary                      | Get management summary |

## Create Shipment Example

Endpoint

```http
POST /api/Shipments/saveShipmentDetail
```

Request Body

```json
{
  "shipmentNumber": "SHP-1001",
  "customerName": "Venus Logistics",
  "origin": "Mumbai",
  "destination": "Dubai",
  "mode": "Air",
  "estimatedRevenue": 5000,
  "estimatedCost": 3200,
  "branchId": 1,
  "assignedEmployeeId": 10,
  "expectedDepartureDate": "2027-01-10T09:00:00Z",
  "expectedArrivalDate": "2027-01-11T15:00:00Z"
}
```

Expected response

`201 Created`

## Search and Pagination

The search endpoint supports filters, sorting and pagination.

Example

```http
GET /api/Shipments/search?mode=Air&status=Draft&page=1&pageSize=10
```

Supported filters

- Shipment Number
- Customer Name
- Origin
- Destination
- Mode
- Status
- Branch ID
- Assigned Employee ID

## Update Shipment Status

Endpoint

```http
PATCH /api/Shipments/updateShipmentStatusById1
```

Request Body

```json
{
  "status": "Booked",
  "changedByEmployeeId": 101
}
```

A successful status change records the previous status, new status, change time and employee ID.

## Management Summary

Endpoint

```http
GET /api/Shipments/summary
```

The summary includes

- Total shipments
- Shipments by status
- Total estimated revenue
- Total estimated cost
- Total estimated profit
- Delayed shipment count

A shipment is delayed when its expected arrival date has passed and its status is not Delivered, Closed or Cancelled.

## Error Handling

| HTTP Status | Description                                    |
|-------------|------------------------------------------------|
| 200         | Successful request                             |
| 201         | Shipment created                               |
| 400         | Validation error                               |
| 404         | Shipment not found                             |
| 409         | Duplicate shipment or invalid status transition|
| 500         | Unexpected server error                        |

## Automated Tests

The project uses xUnit for automated unit testing.

### Test Scenarios

- Successful shipment creation
- Invalid departure and arrival dates
- Valid status transition
- Invalid status transition
- Delayed shipment calculation

### How to Run Tests

1. Open ShipmentManagement.slnx in Visual Studio.
2. Build the solution.
3. Open Test Explorer.
4. Click Run All.
5. Review the test results.

## How to Run

1. Open ShipmentManagement.slnx in Visual Studio.
2. Create the SQL Server database and tables.
3. Configure the connection string in appsettings.json.
4. Set ShipmentManagement as the startup project.
5. Press F5.
6. Open /swagger in the browser.

## Manual API Testing

Use Swagger to test the following scenarios.

- Create a valid shipment.
- Get all shipments.
- Get shipment by ID.
- Search shipments.
- Change Draft to Booked.
- Reject invalid status transitions.
- Reject duplicate shipment numbers.
- View management summary.