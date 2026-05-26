# Application Layer - ImportCost Pro

## Overview

The Application layer contains the business logic, service interfaces, DTOs, and service implementations for the ImportCost Pro system.

## Folder Structure

```
Application/
├── Common/
│   ├── Enums.cs                    # EstadoOrden, TipoGasto, MetodoDistribucion, UnidadMedida
│   └── ServiceResult.cs            # Generic service result wrapper for standardized responses
├── contracts/
│   ├── IPaisService.cs
│   ├── IMonedaService.cs
│   ├── IImportadorService.cs
│   ├── IProveedorService.cs
│   ├── IProductoService.cs
│   ├── ICategoriaArancelariaService.cs
│   ├── ITasaCambioService.cs
│   ├── IOrdenImportacionService.cs
│   ├── IDetalleProductoService.cs
│   ├── IGastoImportacionService.cs
│   ├── IConfiguracionImpuestosService.cs
│   └── ILandedCostService.cs
├── DTOs/
│   ├── Paises/
│   ├── Monedas/
│   ├── Importadores/
│   ├── Proveedores/
│   ├── Productos/
│   ├── CategoriasArancelarias/
│   ├── TasasCambio/
│   ├── OrdenesImportacion/
│   ├── DetalleProductos/
│   ├── GastosImportacion/
│   ├── ConfiguracionImpuestos/
│   └── LandedCost/
├── Services/
│   ├── PaisService.cs
│   ├── MonedaService.cs
│   ├── ImportadorService.cs
│   ├── ProveedorService.cs
│   ├── ProductoService.cs
│   ├── CategoriaArancelariaService.cs
│   ├── TasaCambioService.cs
│   ├── OrdenImportacionService.cs
│   ├── DetalleProductoService.cs
│   ├── GastoImportacionService.cs
│   ├── ConfiguracionImpuestosService.cs
│   └── LandedCostService.cs
└── ServiceExtensions.cs            # Extension method for DI configuration
```

## Service Registration

To use the Application services, register them in your web project's `Program.cs`:

```csharp
using Application;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add application services
builder.Services.AddApplicationServices();

// ... rest of your configuration
```

The `AddApplicationServices()` extension method registers all 12 service interfaces with their implementations using scoped lifetime.

## Service Implementations Status

All service classes are created as stubs with `throw new NotImplementedException()`. They need to be implemented according to the business rules in the project documentation:

- ✅ **IPaisService** → PaisService
- ✅ **IMonedaService** → MonedaService
- ✅ **IImportadorService** → ImportadorService
- ✅ **IProveedorService** → ProveedorService
- ✅ **IProductoService** → ProductoService
- ✅ **ICategoriaArancelariaService** → CategoriaArancelariaService
- ✅ **ITasaCambioService** → TasaCambioService
- ✅ **IOrdenImportacionService** → OrdenImportacionService
- ✅ **IDetalleProductoService** → DetalleProductoService
- ✅ **IGastoImportacionService** → GastoImportacionService
- ✅ **IConfiguracionImpuestosService** → ConfiguracionImpuestosService
- ✅ **ILandedCostService** → LandedCostService

## Key Features

- **ServiceResult Pattern**: All service methods return `ServiceResult` or `ServiceResult<T>` instead of throwing exceptions for business logic failures
- **Async/Await**: All service methods are async and return `Task`
- **Spanish Error Messages**: User-friendly error messages in Spanish for validation and business rule failures
- **DTOs**: Organized by feature with Create, Edit, and Select variants
- **Validation**: All DTOs use data annotations with Spanish error messages
- **Decimal Types**: All monetary, percentage, weight, volume, and rate fields use `decimal` type (no `double` or `float`)

## Notes for Implementation

1. Each service requires `AppDbContext` from the Persistence layer via constructor injection
2. Services must implement all business rules as documented in the project requirements
3. All monetary values must use `decimal` type
4. Spanish error messages must match exactly as specified in the requirements
5. Service methods must not throw exceptions for expected business rule failures; instead return `ServiceResult.Fail()` with appropriate error message
