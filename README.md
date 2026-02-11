# Semáforo de Alertas de Convenios (.NET 8 + SQL Server)

Aplicación web MVC para registrar convenios, controlar su fecha de vencimiento y mostrar un reporte tipo semáforo:

- **Verde**: faltan más de 30 días.
- **Naranja**: faltan 30 días o menos (alerta preventiva por correo).
- **Rojo**: faltan 20 días o menos (alerta crítica por correo).

## Proyecto

- `AlertasConvenios/`: aplicación ASP.NET Core MVC (.NET 8).
- `AlertasConvenios/sql/init.sql`: script base para SQL Server.

## Configuración rápida

1. Actualiza la cadena de conexión en `AlertasConvenios/appsettings.json`.
2. Configura SMTP en `EmailSettings`.
3. Ejecuta la app:

```bash
cd AlertasConvenios
dotnet restore
dotnet run
```

La ruta principal abre el reporte semáforo: `/Convenios/Reporte`.
