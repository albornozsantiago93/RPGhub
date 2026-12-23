# Cliente MAUI

## Estructura

- `RPGHub.Maui` contiene las vistas XAML, los estilos y los modelos de vista.
- `RPGHub.Client.Application` define los contratos y modelos del cliente.
- `RPGHub.Client.Infrastructure` implementa la comunicación HTTP y conserva el token en memoria.

Las capas del cliente son independientes de las capas del servidor y consumen sus endpoints mediante HTTP.

## Windows con Visual Studio 2022

Se requiere el SDK .NET 9 indicado en `global.json`, la carga de trabajo de desarrollo de aplicaciones multiplataforma de .NET y las herramientas de compilación de MSVC v143 para x64/x86. La configuración `.vsconfig` permite seleccionar estos componentes desde Visual Studio Installer.

Si aparece `GetLatestMSVCVersion` con una ruta `VC\Tools\MSVC` inexistente, abre Visual Studio Installer, modifica la instalación de VS 2022 y añade las herramientas de compilación de C++ para x64/x86. Después vuelve a abrir la solución.

El proyecto admite un archivo local opcional `Local.Build.props`, excluido de Git, para indicar `VCToolsInstallDir` cuando ya existe un toolset compatible en otra instalación. En el equipo de desarrollo se comprobó esta alternativa con el toolset 14.29 de Build Tools 2019. La instalación de MSVC v143 en VS 2022 sigue siendo la configuración recomendada.

La configuración NuGet de la raíz asigna los paquetes públicos a nuget.org. Las restauraciones requieren acceso a ese origen.

Para restaurar el runtime de Windows desde la raíz:

```powershell
dotnet restore RPGHub.Maui/RPGHub.Maui.csproj -r win-x64 --configfile .nuget-workload.config
dotnet build RPGHub.Maui/RPGHub.Maui.csproj -f net9.0-windows10.0.19041.0 -r win-x64 --no-restore
dotnet run --project RPGHub.Maui/RPGHub.Maui.csproj -f net9.0-windows10.0.19041.0 -r win-x64 --no-build
```

Selecciona `RPGHub.Maui` como proyecto de inicio en Visual Studio. Para usar la API local, inicia el perfil HTTP de `RPGHub.Api` en el puerto 5110.

Las direcciones se configuran en `Configuration/api-endpoints.Development.json` para Debug y `Configuration/api-endpoints.json` para las demás configuraciones. Para dispositivos físicos y entornos desplegados, configura una dirección HTTPS accesible.

En Windows se habilita Android con `-p:IncludeAndroid=true` cuando estén instaladas sus cargas de trabajo. iOS y Mac Catalyst requieren macOS y Xcode compatible.
