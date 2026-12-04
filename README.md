# Sistema de Gestión de Biblioteca Escolar

Proyecto final del curso de Programación III de la Universidad Internacional San Isidro Labrador (UISIL). El sistema permite gestionar libros, usuarios, préstamos y devoluciones de una biblioteca escolar.

## Requisitos

- Windows.
- Visual Studio 2026, con Desarrollo de ASP.NET y web instalado.
- .NET Framework 4.7.2 (Developer Pack).
- SQL Server Express LocalDB e IIS Express.

## 1. Instalación del proyecto

1. Descargar el proyecto desde GitHub utilizando **Code > Download ZIP** y descomprimirlo.
2. Abrir el archivo de solución `.slnx` en Visual Studio.
3. Restaurar los paquetes NuGet desde el Explorador de soluciones.
4. Compilar la solución.

## 2. Configuración de la base de datos

El proyecto está configurado para utilizar SQL Server LocalDB y una base de datos llamada `BibliotecaEscolar`. Si se utiliza LocalDB, no es necesario modificar el archivo `Web.config`. Si se utiliza otra instancia de SQL Server, se debe ajustar la conexión `BibliotecaContext` en dicho archivo.

1. En Visual Studio, ingresar a **Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes**.
2. Seleccionar `Sistema_Gestion_Biblioteca_Escolar` como proyecto predeterminado y de inicio.
3. Ejecutar el siguiente comando:

```powershell
Update-Database
```

Este comando crea o actualiza la base de datos y precarga la cuenta de demostración del personal.

## 3. Ejecución del proyecto

1. Seleccionar IIS Express en Visual Studio.
2. Presionar `F5` para iniciar la aplicación.
3. Abrir la aplicación mediante HTTPS e iniciar sesión con las siguientes credenciales de demostración:

   - **Usuario:** `Admin`
   - **Contraseña:** `123`

**Nota:** La cuenta precargada es únicamente para uso académico en un entorno local. Estas credenciales no deben utilizarse en producción.
