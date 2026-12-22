# Cliente .NET MAUI

Cliente inicial para Android, iOS y Mac Catalyst con autenticación JWT y listado de personajes.

## Desarrollo

Instala el SDK .NET 10 y la carga de trabajo MAUI correspondiente. Desde la raíz ejecuta `dotnet workload restore RPGHub.Maui/RPGHub.Maui.csproj` y luego `dotnet build RPGHub.Maui/RPGHub.Maui.csproj -f net10.0-android`.

Inicia la API con el perfil HTTP de desarrollo. El emulador Android accede al equipo mediante `http://10.0.2.2:5110`. Para un dispositivo físico configura una URL accesible y HTTPS con un certificado válido. iOS y Mac Catalyst requieren un Mac con Xcode compatible.

El token permanece en memoria durante la sesión. Las compilaciones Android de depuración permiten HTTP local. Para producción utiliza HTTPS.
