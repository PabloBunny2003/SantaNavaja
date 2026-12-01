# SantaNavaja

### Sistema web de gestión administrativa para barberías

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![CSharp](https://img.shields.io/badge/C%23-Language-239120)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/Entity_Framework_Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927)
![Bootstrap](https://img.shields.io/badge/Bootstrap-UI-7952B3?logo=bootstrap&logoColor=white)
![Status](https://img.shields.io/badge/Proyecto-Académico-C5A572)

## Descripción

SantaNavaja es una aplicación web administrativa
desarrollada para centralizar la gestión operativa
de una barbería.

Permite administrar clientes, barberos, servicios
y reservaciones mediante operaciones CRUD, reglas
de negocio y un dashboard con indicadores dinámicos.

El proyecto utiliza ASP.NET Core MVC, Entity Framework
Core y Microsoft SQL Server, implementando la base
de datos mediante el enfoque Code First.

## Características principales

- Operaciones CRUD para cuatro entidades.
- Búsqueda y filtrado de registros.
- Administración de barberos activos e inactivos.
- Gestión de servicios, precios y duración.
- Registro y reprogramación de reservaciones.
- Validación de disponibilidad de barberos.
- Prevención de superposición de horarios.
- Conservación de precios y duraciones históricos.
- Control de transiciones de estado.
- Validación temporal de citas completadas.
- Integridad referencial mediante SQL Server.
- Dashboard administrativo con indicadores dinámicos.
- Gráficas mediante Chart.js.
- Interfaz responsive con identidad visual propia.

## Módulos del sistema

| Módulo | Descripción |
|---|---|
| Dashboard | Indicadores operativos y comerciales. |
| Clientes | Administración de clientes. |
| Barberos | Gestión del personal y disponibilidad. |
| Servicios | Administración del catálogo comercial. |
| Citas | Gestión de reservaciones y estados. |

## Tecnologías

| Categoría | Tecnologías |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core MVC |
| Frontend | Razor, HTML5, CSS3, JavaScript |
| Interfaz | Bootstrap, Bootstrap Icons |
| Visualización | Chart.js |
| ORM | Entity Framework Core 10 |
| Base de datos | Microsoft SQL Server |
| Metodología | Code First |
| Control de versiones | Git y GitHub |
| Desarrollo | Visual Studio y SSMS |
| Documentación | Markdown y Mermaid |

## Arquitectura

La aplicación utiliza una arquitectura MVC monolítica
con separación lógica de responsabilidades.

```mermaid
flowchart TD
    A[Usuario administrativo] --> B[Vistas Razor]
    B --> C[Controladores MVC]
    C --> D[Modelos y ViewModels]
    C --> E[Entity Framework Core]
    D --> E
    E --> F[(SQL Server)]
```

## Modelo de datos

SantaNavaja cuenta con cuatro entidades de negocio:

- Clientes.
- Barberos.
- Servicios.
- Citas.

La entidad Citas establece relaciones uno a muchos
con los tres catálogos principales.

![Diagrama entidad-relación](SantaNavaja/docs/DiagramaER.png)

| Característica | Cantidad |
|---|---:|
| Entidades | 4 |
| Columnas persistentes | 29 |
| Claves primarias | 4 |
| Claves foráneas | 3 |
| Relaciones uno a muchos | 3 |
| Restricciones CHECK | 5 |
| Vistas CRUD | 20 |

## Estructura del proyecto

```text
SantaNavaja/
├── Controllers/
├── Data/
│   └── SantaNavajaContext.cs
├── Models/
├── ViewModels/
├── Migrations/
├── Views/
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── img/
│   └── lib/
├── docs/
├── Program.cs
├── appsettings.json
└── SantaNavaja.csproj
```

## Requisitos previos

- SDK de .NET 10.
- Visual Studio compatible con .NET 10.
- Carga de trabajo de desarrollo ASP.NET y web.
- Microsoft SQL Server.
- SQL Server Management Studio (opcional).
- Git.

## Instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/PabloBunny2003/SantaNavaja.git
cd SantaNavaja/SantaNavaja
```

### 2. Restaurar las dependencias

```bash
dotnet restore
```

### 3. Configurar la conexión

Modificar el archivo appsettings.json para utilizar
una instancia local de SQL Server.

Ejemplo con autenticación de Windows:

```json
{
  "ConnectionStrings": {
    "ConexionSantaNavaja": "Server=localhost;Database=SantaNavajaDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

Este fragmento debe integrarse en la configuración
existente sin eliminar las demás secciones.

Si se utiliza una instancia con nombre, debe
especificarse el nombre correspondiente y escapar
la barra invertida en el archivo JSON.

La configuración TrustServerCertificate está
destinada al entorno de desarrollo local.

No deben almacenarse contraseñas ni credenciales
privadas en el repositorio.

### 4. Crear la base de datos

Abrir el proyecto en Visual Studio.

Seleccionar:

Herramientas > Administrador de paquetes NuGet >
Consola del Administrador de paquetes.

Verificar que SantaNavaja sea el proyecto
predeterminado y ejecutar:

```powershell
Update-Database
```

Entity Framework Core aplicará las migraciones
existentes y construirá la estructura de la base
de datos mediante Code First.

No es necesario crear una nueva migración inicial.

### 5. Ejecutar la aplicación

```bash
dotnet run
```

Abrir la dirección indicada en la consola.

También puede ejecutarse directamente desde
Visual Studio mediante F5 o Ctrl + F5.

### 6. Registrar datos iniciales

Desde la interfaz, registrar información ficticia
en el siguiente orden:

1. Clientes.
2. Barberos.
3. Servicios.
4. Citas.

Los barberos y servicios deberán encontrarse activos
para registrar nuevas reservaciones.

## Code First

La estructura de la base de datos se administra
mediante entidades de C#, Data Annotations,
Fluent API y migraciones de Entity Framework Core.

Comandos utilizados durante el desarrollo:

```powershell
Add-Migration InitialCreate
Update-Database
Script-Migration
```

Add-Migration InitialCreate se utilizó durante
la creación original del modelo.

Para instalar el proyecto existente solamente
se requiere aplicar las migraciones incluidas.

## Estados de las reservaciones

```mermaid
stateDiagram-v2
    [*] --> Pendiente
    Pendiente --> Confirmada
    Pendiente --> Cancelada
    Confirmada --> Completada
    Confirmada --> Cancelada
    Completada --> [*]
    Cancelada --> [*]
```

Las citas completadas y canceladas no pueden
regresar a estados anteriores.

La finalización de una cita requiere que haya
terminado su horario programado.

## Identidad visual

La interfaz utiliza una combinación de negro carbón,
dorado y marfil, inspirada en una barbería moderna.

| Color | Hexadecimal |
|---|---|
| Negro carbón | #101010 |
| Negro secundario | #151515 |
| Gris oscuro | #1C1C1C |
| Dorado | #C5A572 |
| Marfil | #F5F1E8 |
| Gris claro | #AAAAAA |

Tipografías: Cinzel e Inter.

## Dashboard

El panel administrativo presenta:

- Clientes registrados.
- Barberos activos.
- Servicios activos.
- Citas del día.
- Valor estimado de citas completadas.
- Ticket promedio mensual.
- Distribución de estados.
- Actividad de los últimos siete días.
- Servicios populares.
- Próximas reservaciones.

Los indicadores comerciales se calculan mediante
los precios acordados de las citas completadas.

No representan necesariamente ingresos cobrados,
ya que el sistema no incluye procesamiento de pagos.

## Documentación

| Documento | Enlace |
|---|---|
| Documentación técnica | [Consultar](SantaNavaja/docs/DocumentacionTecnica.md) |
| Diagrama entidad-relación | [Consultar](SantaNavaja/docs/DiagramaER.md) |
| Diccionario de datos | [Consultar](SantaNavaja/docs/DiccionarioDatos.md) |
| Script SQL | [Consultar](SantaNavaja/docs/SantaNavajaDB.sql) |

## Control de versiones

El proyecto utiliza un flujo de trabajo basado
en ramas de funcionalidad y Pull Requests.

| Rama | Propósito |
|---|---|
| main | Versión integrada. |
| feature/database | Modelo relacional y migraciones. |
| feature/crud-catalogs | CRUD de catálogos. |
| feature/crud-appointments | Gestión de reservaciones. |
| feature/ui-ux | Diseño y dashboard. |
| feature/final-delivery | Validación y documentación. |

## Limitaciones

- No incluye autenticación ni autorización.
- No administra pagos ni facturación electrónica.
- No contempla horarios laborales ni días festivos.
- No valida conflictos de horario por cliente.
- No incorpora reservaciones públicas.
- Algunas dependencias visuales requieren internet.
- Las reglas temporales utilizan la hora del servidor.
- No está preparado para un entorno productivo.

Se recomienda utilizar exclusivamente datos
ficticios para las demostraciones académicas.

## Mejoras futuras

- Autenticación mediante ASP.NET Core Identity.
- Autorización basada en roles.
- Calendario interactivo.
- Reservaciones públicas.
- Notificaciones automáticas.
- Administración de pagos.
- Reportes comerciales.
- Pruebas automatizadas.
- Despliegue en producción.

## Autor

**PabloBunny2003**

Proyecto académico de Ingeniería en Sistemas
Computacionales.

[Perfil de GitHub](https://github.com/PabloBunny2003)

---

**SantaNavaja — Sistema de gestión administrativa
desarrollado mediante ASP.NET Core MVC y Code First.**