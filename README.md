# Pasos para ejecutar el proyecto.

## Requisitos previos
* .NET 10
* Azure SQL (o la que desees)
* Visual Studio 2022 o VS Code con la extensión de C#

## Pasos para la ejecución
1. Clonar el repositorio `git clone <url>`
2. Restaurar paquetes, ejecutando dotnet restore en la terminal
3. Configurar la base de datos: Siga el formato del archivo appsettings.json.example donde tendra la estructura que se utilizo para este proyecto, recuerde introducir sus credencias para poner hacer la conexión a la base de datos y utilizar los JWT.
4. Ejecutar las migraciones: `dotnet ef database update`
5. Ejecutar el proyecto con `dotnet run`
