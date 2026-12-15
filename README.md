# ApiPeliculas con login y JWT

Copia para practicar ASP.NET Core 8, Entity Framework y SQL Server. La plantilla base no cambia. No hay usuarios ni contraseñas predeterminados. Los controladores de peliculas y categorias requieren un token.

## Uso en este equipo

La base local `ApiPeliculasJwt` ya tiene las migraciones y no tiene usuarios.
La clave JWT ya esta guardada en User Secrets de este proyecto, fuera de la carpeta.
Desde aqui ejecuta `cd ApiPeliculas` y `dotnet run --launch-profile https`.
Luego abre `https://localhost:7246/swagger`.

## Si clonas la plantilla a otro equipo

Desde esta carpeta:

```powershell
cd ApiPeliculas
$bytes = [byte[]]::new(32)
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes))
```

El proyecto apunta por defecto a la base nueva `ApiPeliculasJwt` en SQL Server LocalDB. Si usas otra instancia, configura `ConnectionStrings:ConnectionDB` con `dotnet user-secrets set` y **elige una base de practica separada**. No apliques migraciones a la base de la plantilla original.

Con `dotnet-ef` 9.0.2 instalado, ejecuta:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update
dotnet run --launch-profile https
```

Si no tienes `dotnet-ef`: `dotnet tool install --global dotnet-ef --version 9.0.2`. Abre `https://localhost:7246/swagger`. Si el certificado local no es de confianza, ejecuta `dotnet dev-certs https --trust` en tu terminal.

## Prueba en Swagger

1. `POST /api/auth/registro`: envia `{"usuario":"practicante","password":"TU_CLAVE_DE_PRUEBA"}`. Espera **201**. El registro solo esta habilitado en Development.
2. `POST /api/auth/login`: envia los mismos datos. Espera **200** con `accessToken`; una clave incorrecta devuelve **401**.
3. `GET /api/auth/perfil` sin token devuelve **401**. En Swagger pulsa **Authorize** y pega solo el valor de `accessToken` (sin el prefijo Bearer). Repite la solicitud: devuelve **200**. Tambien puedes llamar al CRUD.
4. En Postman o HTTP directo el encabezado es `Authorization: Bearer <token>`. El token caduca a los 30 minutos.

## Archivos para repasar

- `Controllers/AuthController.cs`: registra, verifica la contrasena y devuelve el JWT.
- `Autenticacion/ServicioJwt.cs`: firma y parametriza la validacion del token.
- `Program.cs`: configura autenticacion, autorizacion, limites de intentos y Swagger.
- `Data/ApplicationDbContext.cs` y `Migrations/`: usuarios en SQL Server con nombre unico y contrasena almacenada como hash.

Plantilla didactica para desarrollo local. Para un sistema de produccion, utiliza un proveedor de identidad (OIDC/OAuth) y una estrategia de seguridad acorde a la aplicacion. No subas claves al repositorio.



- dotnet ef migrations add AgregaGeneros

- dotnet ef database update
