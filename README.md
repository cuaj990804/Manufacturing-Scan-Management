# QR Validation Management System

Web application developed with **ASP.NET Core MVC (.NET 8)** for managing, validating, and maintaining manufacturing QR validation data, production records, containers, and master catalogs used by the `Manufacturing-QR-Validation` ecosystem.

---

## Overview

This system acts as the administrative and operational platform for the QR validation workflow used in manufacturing environments.

The application provides authenticated access to production information, allows operators and administrators to review QR scan history, manage master data, export production records, and control user permissions through claims-based authorization.

The platform integrates directly with SQL Server databases used during production traceability operations.

---

## Technologies

- `.NET 8`
- `ASP.NET Core MVC`
- `Entity Framework Core`
- `SQL Server`
- `ClosedXML`
- `Bootstrap`
- `jQuery`
- `SweetAlert2`

---

## Main Features

### Authentication and Authorization

- Employee number login
- Cookie-based authentication
- Claims-based authorization
- Permission-controlled modules
- Session management

---

### Production Validation Management

- QR validation record lookup
- Juliana scan tracking
- Container lookup
- Electrical test validation
- Production traceability review

---

### Administrative Modules

- Customer management
- Supplier management
- Part number management
- Master data maintenance
- Production catalog administration

---

### Reporting

- Excel export using `ClosedXML`
- Filtered production history export
- Validation data reporting

---

## Application Architecture

The project follows a layered MVC architecture with repository-based data access.

```text
Manufacturing-Scan-Management/
|-- Controllers/     MVC controllers
|-- Data/            DbContext configuration
|-- DTO/             Data transfer objects
|-- Interface/       Interfaces and contracts
|-- Models/          Entities and view models
|-- Repository/      Data access layer
|-- Views/           Razor views
|-- wwwroot/         Frontend assets
|-- Program.cs       Application configuration
```

---

## System Flow Diagram

```mermaid
flowchart TD
    A[User opens application] --> B[Login page]
    B --> C[Enter employee number]
    C --> D{User exists in VALIDACIONQR?}

    D -- No --> E[Return to login page]
    D -- Yes --> F[Create authentication cookie]

    F --> G[Load user roles and permissions]
    G --> H[Open dashboard]

    H --> I{Permission type}

    I -- QR Validation --> J[QR validation modules]
    I -- Database --> K[Database administration modules]

    J --> J1[Events]
    J --> J2[Juliana records]
    J --> J3[Containers]
    J --> J4[Electrical tests]

    K --> K1[Customers]
    K --> K2[Suppliers]
    K --> K3[Part numbers]
    K --> K4[Master data]
    K --> K5[Juliana data]
    K --> K6[Hide records]

    J2 --> L[Filter Juliana records]
    L --> M[Display results]

    M --> N{Action}

    N -- Export --> O[Generate Excel report]
    N -- Delete --> P[Delete Juliana record]

    P --> Q[Write audit event to history]
```

---

## Permission System

The application uses claims-based permissions to dynamically control module visibility and access.

| Permission | Access |
|---|---|
| `Validacion QR` | Events, Julianas, Containers, Electrical Test |
| `Base de datos` | Customers, Suppliers, Part Numbers, Master Data |
| `Eliminar` | Record deletion with audit tracking |

---

## Database Integration

The application integrates with multiple SQL Server databases used during manufacturing operations.

Main databases:

- `VALIDACIONQR`
- `LABELS`

The system also relies on SQL views for:

- production reporting,
- authorization aggregation,
- and electrical test validation.

---

## Visual Workflow

### Login and Authorization

The system validates the operator using the employee number and dynamically enables modules based on assigned permissions.

### PartNumbers Modules
Users can:

- search, create, update, and delete Part Numbers, Suppliers, and Customers;
- export Part Number records to Excel.

![Database Modules](DOCS/IMAGES/Database-Modules.png)

---

### Manufacturing Scan Platform Modules

Users can:

- search production scans,
- validate Juliana records,
- review containers,
- track electrical tests,
- and export production history.

![Manufacturing Scan Platform Modules](DOCS/IMAGES/Manufacturing-Scan-Platform-Modules.png)




---

### Administrative Maintenance

Administrators can maintain:

- customers,
- suppliers,
- part numbers,
- and production master catalogs.

The visual references used in this README are stored under `DOCS/IMAGES/`.

---

## Excel Export

The Juliana module supports exporting filtered production records to Excel using `ClosedXML`.

---

## Related Projects

This application is part of a manufacturing traceability ecosystem composed of multiple services and operational platforms.

| Project | Description |
|---|---|
| `Manufacturing-Scan-Platform(https://github.com/cuaj990804/Manufacturing-Scan-Platform)` | Main platform responsible for receiving and processing production scans |



---

## Key Features

- Manufacturing-oriented workflow
- Claims-based authorization
- Multi-database SQL Server integration
- Production traceability management
- Excel export support
- Administrative maintenance modules
- QR validation record tracking
- Production audit support
- ASP.NET Core MVC architecture

---

## Project Purpose

This repository is part of my software engineering portfolio and represents a real-world manufacturing management platform used to administer QR validation workflows, production traceability data, and operational manufacturing records.
