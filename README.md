# NetControl Desktop

Aplicación WPF para administrar reglas individuales de Windows Defender Firewall por ruta de ejecutable. El estado solicitado se conserva separado del estado observado; una operación solo se muestra como aplicada después de verificar las reglas persistentes y activas.

## Funcionalidad

- Detectar programas publicados en el registro de desinstalación de Windows, agregar archivos `.exe`, buscar y filtrar la lista.
- Crear y quitar reglas entrantes y salientes `Block` con perfil `Any`, ligadas a la ruta exacta del ejecutable.
- Verificar reglas activas y persistentes y mostrar estados incoherentes como error.
- Solicitar UAC solo para cambios de firewall; lectura y persistencia de usuario no necesitan elevación.
- Guardar aplicaciones, preferencias e historial en SQLite bajo `%LocalAppData%\NetControl\netcontrol.db`.
- Configurar tema, inicio del usuario actual y notificaciones locales; restaurar solo reglas con identidad y metadatos de propiedad de NetControl.

NetControl no desactiva el firewall, no toca reglas ajenas y no modifica la conectividad general. Las operaciones de firewall reales requieren aprobación UAC y no se ejecutaron durante las pruebas de este proyecto.

## Estructura

- `src/NetControl.Core`: modelos y contratos.
- `src/NetControl.Infrastructure`: controlador PowerShell de Windows Firewall y SQLite nativo (`winsqlite3.dll`).
- `src/NetControl.Desktop`: aplicación WPF, MVVM, servicios de Windows, vistas y composición de dependencias.
- `tests/NetControl.Tests`: pruebas autónomas de SQLite y del controlador con ejecutor simulado; no requiere paquetes de pruebas externos.
- `installer`: script de Inno Setup y alternativa PowerShell para instalación por usuario.

## Requisitos

- Windows 10 o Windows 11.
- .NET 10 SDK para compilar. La publicación portátil para Windows x64 incluye el runtime y no requiere instalarlo.
- Windows PowerShell y los cmdlets `NetSecurity` incluidos con Windows para operar el firewall.

## Compilar, ejecutar y probar

Desde la raíz:

```powershell
dotnet build .\NetControl.sln
dotnet run --project .\src\NetControl.Desktop\NetControl.Desktop.csproj
dotnet run --project .\tests\NetControl.Tests\NetControl.Tests.csproj
```

La suite es un ejecutable de pruebas propio, por lo que se ejecuta con `dotnet run` y no con `dotnet test`. Comprueba operaciones de repositorios y el flujo de firewall con un backend simulado; no crea ni elimina reglas reales.

## Publicar e instalar

Publica la aplicación Windows x64 con el runtime incluido y compila el instalador con Inno Setup 6:

```powershell
dotnet publish .\src\NetControl.Desktop\NetControl.Desktop.csproj `
  --configuration Release `
  --output .\publish

& "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" .\installer\NetControlSetup.iss
```

El instalador generado es `NetControlSetup.exe`. Distribuye ese único archivo: al ejecutarlo instala NetControl en el perfil del usuario, crea un acceso directo en el menú Inicio (disponible en Windows Search) y permite iniciar la aplicación al terminar. No requiere administrador para instalar.

También se puede distribuir `NetControl-Portable-win-x64.zip`: descomprime el contenido y ejecuta `publish\NetControl.Desktop.exe` en Windows 10/11 x64.

La alternativa manual para desarrolladores instala una carpeta publicada y crea el acceso directo:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\installer\Install-NetControl.ps1
```

El desinstalador del Setup cierra NetControl, solicita UAC solo si existen reglas que quitar y elimina únicamente las reglas verificadas como propias. Si la limpieza falla o se cancela UAC, la desinstalación se detiene y conserva la aplicación. La base de datos e historial se preservan en `%LocalAppData%\NetControl`. La instalación manual con PowerShell no registra desinstalador; antes de eliminarla, restaura las reglas desde Configuración.

## Manual básico

1. Abre **Aplicaciones** y selecciona **Detectar instaladas** o **Agregar .exe**.
2. Busca por nombre o ruta completa y combina los filtros de origen y estado. **Bloqueadas** muestra las aplicaciones cuyo bloqueo está confirmado por Windows Firewall. La detección no agrega automáticamente todos los resultados: el usuario confirma las aplicaciones que administra.
3. Usa el interruptor de la aplicación para bloquear o permitir. Acepta el cuadro UAC cuando Windows lo solicite.
4. Cada apertura de la aplicación y cada regreso al **Panel de control** vuelve a consultar Windows Firewall; espera a que termine “Consultando reglas administradas...” para leer los conteos confirmados. “Error” indica que el resultado no coincide con lo solicitado o no se pudo consultar.
5. El **Panel de control** muestra las últimas cinco acciones desde el inicio, sin esperar a que termine la verificación del firewall; consulta **Historial** para ver más detalles.
6. Desde **Configuración** puedes cambiar tema, notificaciones e inicio del usuario actual, y restaurar las reglas de NetControl.
7. Quitar una aplicación primero intenta retirar sus reglas propias; no la elimina si la limpieza no se confirma.

El estado solicitado de cada aplicación se guarda en SQLite antes de pedir el cambio al firewall y se vuelve a guardar al cerrar. Si el guardado final falla, la aplicación muestra el error y permite cancelar el cierre para reintentar. La navegación no espera a que terminen las consultas del firewall.

Si una operación se cancela o el firewall está administrado por una política que impide el cambio, NetControl conserva el error y no afirma que el estado solicitado se haya aplicado. Al desinstalar, restaura las reglas antes de borrar los archivos del programa.

## Validación y límites conocidos

- `dotnet build .\NetControl.sln` debe completar sin errores.
- `dotnet run --project .\tests\NetControl.Tests\NetControl.Tests.csproj` comprueba SQLite, estados, limpieza por lote con una sola elevación, cancelación UAC y que la ruta del ejecutable no se inserte como código PowerShell.
- El script de firewall debe analizarse y probarse en una VM Windows controlada antes de una validación de bloqueo real. No se hicieron pruebas de conectividad de aplicaciones ni de persistencia tras reinicio.
- SQLite usa `winsqlite3.dll` de Windows para evitar una dependencia NuGet adicional.
- `NetControlSetup.exe` es un instalador por usuario, no un MSI firmado. No se incluye firma de código.
