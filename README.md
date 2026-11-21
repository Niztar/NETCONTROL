# NetControl Desktop

Aplicación de escritorio WPF para administrar, de forma individual, el acceso de aplicaciones al Firewall de Windows.

## Estado del desarrollo

Las Fases 1, 2 y 3 están completadas: existe la solución por capas, la navegación MVVM y un administrador de aplicaciones funcional. La pantalla de Aplicaciones detecta ejecutables publicados en el registro de desinstalación de Windows, permite agregar `.exe` mediante el explorador, buscar, filtrar por origen, identificar rutas duplicadas y quitar elementos de la lista. Las secciones aún pendientes muestran explícitamente su fase prevista.

La lista es temporal y se pierde al cerrar la aplicación; SQLite está previsto para la Fase 6. El estado de firewall permanece como pendiente: esta fase no crea ni modifica reglas y no requiere privilegios administrativos.

## Estructura

- `src/NetControl.Core`: modelos y abstracciones independientes de la interfaz y del sistema operativo.
- `src/NetControl.Infrastructure`: integraciones de Windows y persistencia. La detección actual consulta las vistas de registro de 32 y 64 bits. El proyecto apunta a Windows.
- `src/NetControl.Desktop`: aplicación WPF, vistas, ViewModels, recursos y utilidades.

El estado deseado de bloqueo (`IsBlockingRequested`) se mantiene separado del estado observado por el controlador (`FirewallApplicationState`). Esto permitirá mostrar inconsistencias sin afirmar que un cambio se aplicó cuando no fue verificado.

## Requisitos

- Windows 10 o Windows 11.
- .NET 10 SDK.
- Visual Studio 2026 con desarrollo de escritorio de .NET (opcional si se usa la CLI).

## Compilar y ejecutar

Desde la carpeta raíz:

```powershell
dotnet build .\NetControl.sln
dotnet run --project .\src\NetControl.Desktop\NetControl.Desktop.csproj
```

La interfaz usa un tema oscuro y adapta el área de contenido a una ventana redimensionable. Las pantallas de historial y configuración siguen pendientes. La aplicación no requiere privilegios administrativos ni cambia la configuración de red.

## Plan de entrega

1. Solución, capas y estructura base (completada).
2. Interfaz WPF y navegación (completada).
3. Administración de aplicaciones (completada).
4. Integración controlada con Windows Firewall.
5. Bloqueo y desbloqueo verificados.
6. SQLite, sincronización e historial.
7. Pruebas funcionales y de seguridad.
8. Instalador para Windows y manual de uso.
