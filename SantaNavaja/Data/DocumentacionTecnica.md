# SantaNavaja — Documentación técnica

## 1. Introducción

SantaNavaja es una aplicación web administrativa
orientada a la gestión de una barbería, desarrollada
como proyecto académico mediante ASP.NET Core MVC,
Entity Framework Core y Microsoft SQL Server.

El sistema centraliza la administración de clientes,
barberos, servicios y reservaciones, incorporando
operaciones CRUD, validaciones de negocio, integridad
referencial y visualización de indicadores operativos.

La base de datos se construye mediante el enfoque
Code First, utilizando modelos de datos escritos en C#
y migraciones de Entity Framework Core.

## 2. Planteamiento del problema

La administración manual de una barbería puede generar
duplicidad de información, conflictos de horarios,
dificultades para consultar reservaciones y pérdida
del historial comercial.

SantaNavaja propone una solución centralizada que
permite organizar la información y automatizar las
principales operaciones administrativas del negocio.

## 3. Objetivo general

Desarrollar una aplicación web para administrar los
procesos operativos de una barbería mediante una
arquitectura MVC y una base de datos relacional
implementada con Entity Framework Core y Code First.

## 4. Objetivos específicos

- Diseñar un modelo relacional de cuatro entidades.
- Implementar la persistencia mediante SQL Server.
- Configurar Entity Framework Core con Code First.
- Implementar operaciones CRUD para cada entidad.
- Garantizar la integridad referencial.
- Validar la disponibilidad de los barberos.
- Evitar conflictos de horarios en las reservaciones.
- Conservar precios y duraciones históricas.
- Diseñar una interfaz de usuario responsive.
- Incorporar un dashboard administrativo.
- Administrar el código fuente mediante Git y GitHub.

## 5. Alcance del sistema

SantaNavaja incluye los siguientes módulos:

| Módulo | Funcionalidad |
|---|---|
| Clientes | Registro, consulta, edición, búsqueda y eliminación. |
| Barberos | Administración del personal y disponibilidad. |
| Servicios | Gestión de precios, duración y disponibilidad. |
| Citas | Administración de reservaciones y estados. |
| Dashboard | Indicadores, gráficas y próximas citas. |

El sistema está orientado a una demostración académica
y a la administración interna de una barbería.

No incluye autenticación, procesamiento de pagos,
facturación electrónica ni reservaciones públicas
realizadas directamente por los clientes.

## 6. Tecnologías utilizadas

| Tecnología | Finalidad |
|---|---|
| C# | Lenguaje de programación principal. |
| .NET 10 | Plataforma de desarrollo. |
| ASP.NET Core MVC | Framework de aplicación web. |
| Entity Framework Core 10 | Mapeo objeto-relacional. |
| SQL Server | Sistema gestor de base de datos. |
| Razor | Generación de vistas dinámicas. |
| HTML5 | Estructura de la interfaz. |
| CSS3 | Personalización visual. |
| Bootstrap | Componentes y diseño responsive. |
| JavaScript | Interactividad del lado del cliente. |
| Chart.js | Visualización de información. |
| Bootstrap Icons | Iconografía. |
| LINQ | Consultas sobre las entidades. |
| Git | Control de versiones. |
| GitHub | Repositorio remoto. |
| Visual Studio | Entorno de desarrollo. |
| SSMS | Administración de SQL Server. |
| Mermaid | Documentación del modelo relacional. |

## 7. Arquitectura del sistema

La aplicación utiliza el patrón Model-View-Controller
(MVC), con una organización monolítica y separación
lógica de responsabilidades.

```mermaid
flowchart TD
    U[Usuario administrativo] --> V[Vistas Razor]
    V --> C[Controladores MVC]
    C --> VM[ViewModels]
    C --> M[Modelos de datos]
    C --> EF[Entity Framework Core]
    M --> EF
    EF --> DB[(SQL Server)]
    DB --> EF
    EF --> C
    C --> V
```

### 7.1 Model

Representa las entidades y propiedades persistentes
del sistema.

Las entidades principales son:

- Cliente
- Barbero
- Servicio
- Cita

Los modelos utilizan Data Annotations para definir
claves, longitudes, tipos de datos y validaciones.

### 7.2 View

Representa la interfaz de usuario mediante vistas Razor,
HTML, CSS, Bootstrap y JavaScript.

Cada entidad dispone de cinco vistas:

- Index
- Create
- Edit
- Details
- Delete

En total, se implementan 20 vistas CRUD.

### 7.3 Controller

Recibe las solicitudes HTTP, ejecuta las operaciones
correspondientes, valida las reglas de negocio e
interactúa con Entity Framework Core.

Controladores principales:

- HomeController
- ClientesController
- BarberosController
- ServiciosController
- CitasController

### 7.4 ViewModels

Los ViewModels permiten transportar información
específica entre los controladores y las vistas.

CitasViewModel concentra los datos necesarios para
registrar y editar reservaciones.

DashboardViewModel organiza los indicadores y datos
utilizados en el panel administrativo.

## 8. Implementación Code First

Code First permite definir inicialmente las entidades
mediante clases de C# y generar posteriormente la
estructura de la base de datos mediante migraciones.

El flujo utilizado en SantaNavaja es:

```mermaid
flowchart TD
    A[Clases de C#] --> B[Data Annotations]
    B --> C[DbContext y Fluent API]
    C --> D[Generación de migraciones]
    D --> E[Aplicación de migraciones]
    E --> F[(SantaNavajaDB)]
```

La base de datos se genera y administra mediante
Entity Framework Core.

Los comandos principales utilizados son:

    Add-Migration InitialCreate
    Update-Database
    Script-Migration

El archivo de migración registra las operaciones
necesarias para construir la estructura relacional.

El ModelSnapshot conserva una representación del
modelo utilizado por Entity Framework Core para
detectar modificaciones posteriores.

## 9. Configuración del DbContext

SantaNavajaContext hereda de DbContext y representa
el contexto de persistencia de la aplicación.

Contiene las siguientes propiedades:

    DbSet<Cliente> Clientes
    DbSet<Barbero> Barberos
    DbSet<Servicio> Servicios
    DbSet<Cita> Citas

La configuración adicional se realiza mediante
OnModelCreating y Fluent API.

Se implementan:

- Tres relaciones uno a muchos.
- Cinco restricciones CHECK.
- Cinco valores predeterminados.
- Eliminación referencial restringida.
- Un índice compuesto explícito para la agenda.

El contexto se registra mediante inyección de
dependencias en Program.cs y utiliza el proveedor
de SQL Server.

## 10. Diseño de la base de datos

| Elemento | Cantidad |
|---|---:|
| Entidades de negocio | 4 |
| Columnas persistentes | 29 |
| Claves primarias | 4 |
| Claves foráneas | 3 |
| Relaciones uno a muchos | 3 |
| Restricciones CHECK | 5 |
| Valores predeterminados | 5 |

### 10.1 Diagrama entidad-relación

![Diagrama entidad-relación](DiagramaER.png)

La entidad Citas concentra las relaciones con
Clientes, Barberos y Servicios.

Cada cita requiere un registro existente de
cada uno de los tres catálogos.

### 10.2 Documentación complementaria

- [Diagrama entidad-relación](DiagramaER.md)
- [Diccionario de datos](DiccionarioDatos.md)
- [Script de base de datos](SantaNavajaDB.sql)

## 11. Implementación de operaciones CRUD

CRUD corresponde a las operaciones fundamentales
de administración de información:

| Operación | Acción MVC | Finalidad |
|---|---|---|
| Create | Create | Registrar información. |
| Read | Index y Details | Consultar información. |
| Update | Edit | Actualizar información. |
| Delete | Delete | Eliminar información. |

Los cuatro módulos implementan estas operaciones
mediante controladores, vistas y Entity Framework Core.

Se utilizan operaciones asíncronas para realizar
consultas y guardar modificaciones.

Las consultas de lectura incorporan AsNoTracking
cuando no requieren seguimiento de entidades.

## 12. Reglas de negocio

### 12.1 Clientes

- Validación de datos obligatorios.
- Validación general de teléfonos y correos.
- Búsqueda mediante datos de identificación.
- Restricción de eliminación cuando existen citas.

### 12.2 Barberos

- Administración de especialidades.
- Activación y desactivación del personal.
- Validación de disponibilidad para nuevas citas.
- Restricción de eliminación de registros referenciados.

### 12.3 Servicios

- Validación de precios no negativos.
- Duración mayor que cero.
- Administración de servicios activos e inactivos.
- Restricción de eliminación de registros referenciados.

### 12.4 Citas

- Validación de clientes, barberos y servicios.
- Registro inicial con estado Pendiente.
- Validación de fechas para nuevas citas y reprogramaciones.
- Detección de conflictos de horarios.
- Conservación del precio y duración acordados.
- Control de transiciones de estado.
- Restricción de modificaciones en estados finales.
- Validación temporal para completar reservaciones.

## 13. Control de estados de las citas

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

Una cita completada o cancelada no puede regresar
a un estado anterior mediante el flujo normal.

Las observaciones pueden actualizarse sin modificar
los datos comerciales o de agenda de una cita final.

La transición de Confirmada a Completada requiere
que haya terminado el horario programado.

## 14. Disponibilidad y conflictos de horario

La fecha de finalización se calcula sumando la
duración acordada a la fecha y hora de inicio.

    Fin = FechaHora + DuracionAcordada

Existe conflicto cuando una nueva reservación se
superpone con otra cita no cancelada del mismo barbero.

La condición general es:

    InicioExistente < FinNuevo
    FinExistente > InicioNuevo

Ambas condiciones deben cumplirse simultáneamente.

Se utilizan transacciones con nivel de aislamiento
Serializable para ejecutar la validación y el
guardado dentro de una misma operación transaccional.

Este mecanismo protege el flujo de reservaciones
implementado por la aplicación.

## 15. Integridad y validaciones

Las validaciones se distribuyen entre el modelo,
los controladores y SQL Server.

| Mecanismo | Responsabilidad |
|---|---|
| Data Annotations | Validación de propiedades. |
| ModelState | Verificación de datos recibidos. |
| ViewModels | Control de datos de formularios. |
| Fluent API | Configuración del modelo relacional. |
| PK y FK | Identificación e integridad referencial. |
| CHECK | Restricciones de dominio. |
| Transacciones | Consistencia de operaciones de agenda. |

Se utilizan tokens antifalsificación en las
operaciones POST correspondientes.

Los controladores controlan explícitamente las
propiedades que pueden modificarse para reducir
el riesgo de overposting.

Estas medidas no sustituyen la autenticación ni
la autorización requeridas en un entorno productivo.

## 16. Dashboard administrativo

El dashboard obtiene información dinámica de la base
de datos mediante Entity Framework Core y LINQ.

Presenta:

- Total de clientes.
- Barberos activos.
- Servicios activos.
- Citas del día.
- Valor de citas completadas.
- Ticket promedio mensual.
- Distribución de estados.
- Actividad de los últimos siete días.
- Servicios populares.
- Próximas reservaciones.

Las gráficas se implementan mediante Chart.js.

Los valores comerciales son estimaciones basadas
en los precios acordados de las citas completadas
y su fecha programada.

No representan necesariamente ingresos cobrados,
debido a que el sistema no administra pagos.

## 17. Diseño de interfaz de usuario

SantaNavaja incorpora una identidad visual inspirada
en una barbería contemporánea.

### 17.1 Paleta de colores

| Color | Código hexadecimal | Uso |
|---|---|---|
| Negro carbón | #101010 | Fondo principal. |
| Negro secundario | #151515 | Navegación. |
| Gris oscuro | #1C1C1C | Tarjetas y superficies. |
| Dorado | #C5A572 | Acentos e identidad. |
| Marfil | #F5F1E8 | Texto principal. |
| Gris claro | #AAAAAA | Texto secundario. |

### 17.2 Tipografía

- Cinzel: identidad visual y encabezados.
- Inter: contenido general e interfaz.

### 17.3 Componentes

- Navegación lateral responsive.
- Tarjetas de indicadores.
- Tablas administrativas.
- Formularios personalizados.
- Notificaciones de éxito y error.
- Etiquetas visuales de estados.
- Gráficas dinámicas.
- Favicon personalizado.

## 18. Control de versiones

El proyecto utiliza Git y GitHub para mantener
un historial de modificaciones.

Se emplea un flujo de trabajo basado en ramas
de funcionalidad y Pull Requests.

| Rama | Responsabilidad |
|---|---|
| main | Versión integrada del proyecto. |
| feature/database | Modelos y base de datos. |
| feature/crud-catalogs | CRUD de catálogos. |
| feature/crud-appointments | Administración de citas. |
| feature/ui-ux | Interfaz y dashboard. |
| feature/final-delivery | Validación y documentación final. |

Las funcionalidades se integran mediante Pull
Requests y Merge commits.

Repositorio:

https://github.com/PabloBunny2003/SantaNavaja

## 19. Pruebas funcionales

La estrategia de validación contempla:

- Operaciones CRUD de las cuatro entidades.
- Validación de formularios.
- Búsquedas y filtros.
- Integridad referencial.
- Activación y desactivación de catálogos.
- Conflictos de horarios.
- Conservación de precios históricos.
- Transiciones de estado.
- Finalización temporal de citas.
- Actualización de indicadores.
- Diseño responsive.
- Instalación desde una base de datos nueva.

Los resultados y evidencias deberán incorporarse
durante la validación final del proyecto.

## 20. Limitaciones actuales

- No se incluye autenticación ni autorización.
- No existe un módulo de procesamiento de pagos.
- No se administra facturación electrónica.
- No se gestionan horarios laborales ni días festivos.
- No se incluyen recordatorios automáticos.
- No se valida la superposición de citas por cliente.
- Algunas dependencias visuales utilizan recursos
  externos mediante CDN.
- Las validaciones temporales dependen de la hora
  local del servidor.
- Las reglas de agenda pueden omitirse mediante
  modificaciones directas a la base de datos.
- No se registra la fecha real de finalización
  ni un historial completo de cambios de estado.

## 21. Mejoras futuras

- Autenticación mediante ASP.NET Core Identity.
- Autorización basada en roles.
- Reservaciones públicas para clientes.
- Calendario interactivo.
- Configuración de horarios laborales.
- Control de pagos.
- Reportes comerciales.
- Historial de cambios y auditoría.
- Notificaciones automáticas.
- Pruebas automatizadas.
- Despliegue en un entorno productivo.

## 22. Conclusiones

SantaNavaja integra los fundamentos del desarrollo
de aplicaciones web mediante ASP.NET Core MVC,
Entity Framework Core y SQL Server.

La implementación de Code First permite administrar
la estructura relacional desde el código fuente,
manteniendo una correspondencia entre las entidades
y la base de datos.

La aplicación incorpora operaciones CRUD para cuatro
entidades, integridad referencial, validaciones de
negocio y una interfaz administrativa personalizada.

El proyecto constituye una base académica funcional
que puede evolucionar hacia un sistema de gestión
comercial con mayores capacidades de seguridad,
automatización y análisis de información.