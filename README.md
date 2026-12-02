# Librería

Solución ASP.NET Core (.NET 10) con dos proyectos independientes:

| Proyecto | Tipo | URL | Contenido |
|---|---|---|---|
| `Libreria.Api` | Web API (controladores) | http://localhost:5081 | API REST, base SQLite (EF Core), autenticación HTTP Basic |
| `Libreria.Web` | ASP.NET Core MVC | http://localhost:5080 | Controladores + vistas Razor; consume la API con `HttpClient` |

## Ejecutar

En dos terminales:

```bash
cd Libreria.Api
dotnet run
```

```bash
cd Libreria.Web
dotnet run
```

Abrir http://localhost:5080 e ingresar con **admin / admin**.

La base `Libreria.Api/libreria.db` se crea sola al primer arranque con datos de ejemplo.

## Estructura

```
Libreria.slnx
Libreria.Api/
  Controllers/      LibrosController, ClientesController, PrestamosController, ComprasController, LoginController
  Models/           Entidades y DTOs de entrada
  Data/             LibreriaDb (DbContext) y datos de ejemplo
  Auth/             BasicAuthHandler
Libreria.Web/
  Controllers/      ControladorCrud<T> (base genérica) + un controlador por entidad, CuentaController (login)
  Models/           Modelos de vista con validaciones
  Views/            Vistas Razor (Index y Formulario por entidad, Shared/_Layout)
  Servicios/        ServicioApi (cliente HTTP) y ManejadorCredenciales
```

## Autenticación

- La **API** exige `Authorization: Basic` en todas las rutas (`admin`/`admin`, configurable en
  `Libreria.Api/appsettings.json` con `Auth:Usuario` y `Auth:Clave`).
- La **Web** muestra un formulario de login, valida las credenciales contra `GET /api/login` y guarda una
  cookie de sesión cifrada. `ManejadorCredenciales` agrega el encabezado Basic a cada llamada a la API.
- La URL de la API se configura en `Libreria.Web/appsettings.json` (`UrlApi`).

## API

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/login` | Verifica credenciales |
| GET/POST | `/api/libros` | Listar (incluye disponibles) / crear |
| GET/PUT/DELETE | `/api/libros/{id}` | Ver / editar / eliminar |
| GET/POST | `/api/clientes` | Listar / crear |
| GET/PUT/DELETE | `/api/clientes/{id}` | Ver / editar / eliminar |
| GET/POST | `/api/prestamos` | Listar / crear |
| GET/PUT/DELETE | `/api/prestamos/{id}` | Ver / editar / eliminar |
| POST | `/api/prestamos/{id}/devolver` | Marca el préstamo como devuelto hoy |
| GET/POST | `/api/compras` | Listar (incluye total) / crear |
| GET/PUT/DELETE | `/api/compras/{id}` | Ver / editar / eliminar |

```bash
curl -u admin:admin http://localhost:5081/api/libros
```

## Reglas de negocio

- No se puede prestar un libro sin ejemplares disponibles.
- No se puede bajar la cantidad de un libro por debajo de los ejemplares prestados.
- Una compra descuenta ejemplares del stock (solo de los disponibles); editarla lo ajusta y eliminarla lo repone.
- No se puede eliminar un libro o cliente con préstamos o compras registrados.
- Las fechas de vencimiento/devolución no pueden ser anteriores a la del préstamo.

## Cambios en el modelo

Al arrancar, la API crea las **tablas nuevas** que falten (`LibreriaDb.CrearOActualizar`). No modifica
columnas de tablas existentes: para eso borre `libreria.db` o use migraciones de EF Core.

> Basic auth envía la clave codificada (no cifrada): en producción usar siempre HTTPS.
