# RAC — Registro de Antecedentes de Conducta

## Stack
- **Backend:** ASP.NET Core 8 Web API · Arquitectura limpia 4 capas
- **Base de datos:** SQL Server + Entity Framework Core 8
- **Autenticación:** JWT (roles: SuperAdmin, AdminInmobiliaria, Operador)
- **Tiempo real:** SignalR (chat grupal por zona + chat privado)
- **Pagos:** Mercado Pago Checkout Pro
- **Notificaciones:** WhatsApp Cloud API (solo plan Premium)

## Levantar el proyecto

### Requisitos previos
- .NET 8 SDK
- SQL Server (local o Docker)
- EF Core tools: `dotnet tool install --global dotnet-ef`

### 1. Configurar appsettings
Editá `RAC.API/appsettings.json`:
- `ConnectionStrings:DefaultConnection` → tu cadena de conexión SQL Server
- `Jwt:Key` → clave secreta mínimo 32 caracteres
- `MercadoPago:AccessToken` → token de tu cuenta MP
- `WhatsApp:*` → credenciales de WhatsApp Cloud API

### 2. Crear base de datos
```bash
cd RAC.API
dotnet ef migrations add Initial --project ../RAC.Infrastructure/RAC.Infrastructure.csproj
dotnet ef database update
```
O bien, en desarrollo el código usa `EnsureCreated()` automáticamente.

### 3. Ejecutar
```bash
dotnet run --project RAC.API/RAC.API.csproj
```
Swagger disponible en: `https://localhost:5001/swagger`

## Endpoints principales
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | /api/auth/registro | Registrar inmobiliaria |
| POST | /api/auth/login | Login → JWT |
| GET | /api/inquilinos/buscar?dni= | Búsqueda por DNI (con límite de plan) |
| POST | /api/inquilinos | Crear inquilino |
| POST | /api/contratos | Crear contrato |
| POST | /api/contratos/{id}/autorizacion | Subir autorización firmada |
| GET | /api/zonas | Listar zonas |
| GET | /api/zonas/{id}/foro | Posts del foro por zona |
| POST | /api/suscripciones/checkout | Iniciar pago Mercado Pago |
| POST | /api/webhooks/mercadopago | Webhook MP (post-pago) |
| GET | /api/admin/inmobiliarias | Lista inmobiliarias (SuperAdmin) |
| PUT | /api/admin/inmobiliarias/{id}/aprobacion | Aprobar/rechazar |

## SignalR Hubs
| Hub | URL | Descripción |
|-----|-----|-------------|
| ChatZonaHub | /hubs/chat-zona | Chat grupal por zona |
| ChatPrivadoHub | /hubs/chat-privado | Chat privado entre inmobiliarias |

## Planes
| Plan | Búsquedas/mes | Foros | Chat privado | WhatsApp |
|------|--------------|-------|--------------|---------|
| Free | 10 | ✗ | ✗ | ✗ |
| ProBase | 50 | ✓ | ✓ | ✗ |
| Pro | 200 | ✓ | ✓ | ✗ |
| Premium | Ilimitadas | ✓ | ✓ | ✓ |
