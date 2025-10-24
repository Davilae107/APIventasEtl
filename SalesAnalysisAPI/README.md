# Sales Analysis API

API REST en ASP.NET Core Web API (.NET 8) para proceso ETL de análisis de ventas.

## 🚀 Características

- **Framework**: .NET 8
- **Base de Datos**: SQL Server (SalesAnalysisDB)
- **Acceso a Datos**: ADO.NET con SqlConnection y SqlDataReader
- **Puertos**: 
  - HTTP: 5000
  - HTTPS: 5001
- **Documentación**: Swagger/OpenAPI
- **CORS**: Habilitado para localhost

## 📋 Endpoints Disponibles

### GET /api/customers
Retorna la lista completa de clientes desde la tabla `Customers`.

**Respuesta:**
```json
[
  {
    "codigo_Cliente": "C001",
    "nombre": "Juan",
    "apellido": "Pérez",
    "email": "juan@example.com",
    "telefono": "809-555-0001",
    "direccion": "Calle Principal 123",
    "ciudad": "Santo Domingo",
    "pais": "República Dominicana"
  }
]
```

### GET /api/products
Retorna la lista de productos activos (Estado = 1) desde la tabla `Products`.

**Respuesta:**
```json
[
  {
    "codigo_Producto": "P001",
    "nombre": "Laptop Dell",
    "descripcion": "Laptop profesional",
    "categoria": "Tecnología",
    "subcategoria": "Computadoras",
    "precio_Base": 45000.00,
    "unidad_Medida": "Unidad",
    "stock_Disponible": 15,
    "estado": 1
  }
]
```

## 🔧 Configuración

### Cadena de Conexión
La cadena de conexión está configurada en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "SalesAnalysisDB": "Server=localhost;Database=SalesAnalysisDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 🏃 Cómo Ejecutar

1. **Restaurar paquetes NuGet:**
```powershell
dotnet restore
```

2. **Compilar el proyecto:**
```powershell
dotnet build
```

3. **Ejecutar la API:**
```powershell
dotnet run
```

4. **Acceder a Swagger UI:**
   - Abrir navegador en: `http://localhost:5000`

## 📦 Dependencias

- Microsoft.Data.SqlClient (5.1.5)
- Swashbuckle.AspNetCore (6.5.0)

## 🏗️ Estructura del Proyecto

```
SalesAnalysisAPI/
├── Program.cs                          # Configuración principal
├── appsettings.json                    # Configuración de la aplicación
├── SalesAnalysisAPI.csproj            # Archivo del proyecto
├── Controllers/
│   ├── CustomersController.cs         # Endpoint de clientes
│   └── ProductsController.cs          # Endpoint de productos
├── Models/
│   ├── Customer.cs                     # Modelo de cliente
│   └── Product.cs                      # Modelo de producto
├── Repositories/
│   └── SalesAnalysisRepository.cs     # Acceso a datos con ADO.NET
└── Properties/
    └── launchSettings.json            # Configuración de lanzamiento
```

## 🛡️ Características Técnicas

✅ Inyección de dependencias  
✅ Logging con ILogger  
✅ Manejo de errores con try-catch  
✅ StatusCode apropiados (200, 500)  
✅ Async/await para operaciones asíncronas  
✅ CORS habilitado  
✅ Swagger/OpenAPI para documentación  
✅ ADO.NET puro (sin Entity Framework)  

## 📝 Notas

- La API utiliza autenticación de Windows para conectarse a SQL Server
- Solo retorna productos con Estado = 1 (activos)
- Todos los endpoints implementan logging detallado
- El manejo de errores retorna mensajes descriptivos
