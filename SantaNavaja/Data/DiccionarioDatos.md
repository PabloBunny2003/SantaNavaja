# SantaNavaja — Diccionario de datos

## 1. Información general

| Elemento | Descripción |
|---|---|
| Proyecto | SantaNavaja |
| Base de datos | SantaNavajaDB |
| Motor | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Metodología | Code First |
| Esquema | dbo |
| Entidades de negocio | 4 |
| Columnas persistentes | 29 |
| Claves primarias | 4 |
| Claves foráneas | 3 |

## 2. Tabla Clientes

Almacena la información personal y de contacto de los
clientes registrados en la barbería.

| Campo | Tipo de dato | Nulos | Restricción | Descripción |
|---|---|---|---|---|
| IdCliente | int | No | PK, IDENTITY | Identificador único del cliente. |
| Nombre | nvarchar(100) | No | NOT NULL | Nombre del cliente. |
| Apellidos | nvarchar(100) | No | NOT NULL | Apellidos del cliente. |
| Telefono | varchar(15) | No | NOT NULL | Número telefónico de contacto. |
| Correo | nvarchar(100) | Sí | NULL | Correo electrónico del cliente. |
| FechaRegistro | datetime2 | No | DEFAULT SYSDATETIME() | Fecha y hora de registro. |

## 3. Tabla Barberos

Almacena la información del personal encargado de
proporcionar los servicios de barbería.

| Campo | Tipo de dato | Nulos | Restricción | Descripción |
|---|---|---|---|---|
| IdBarbero | int | No | PK, IDENTITY | Identificador único del barbero. |
| Nombre | nvarchar(100) | No | NOT NULL | Nombre del barbero. |
| Apellidos | nvarchar(100) | No | NOT NULL | Apellidos del barbero. |
| Especialidad | nvarchar(100) | No | NOT NULL | Especialidad profesional. |
| Telefono | varchar(15) | No | NOT NULL | Número telefónico de contacto. |
| Activo | bit | No | DEFAULT 1 | Indica disponibilidad para nuevas reservaciones. |
| FechaContratacion | date | Sí | NULL | Fecha de contratación del barbero. |

## 4. Tabla Servicios

Contiene el catálogo de servicios ofrecidos por
SantaNavaja, incluyendo precios y duración estimada.

| Campo | Tipo de dato | Nulos | Restricción | Descripción |
|---|---|---|---|---|
| IdServicio | int | No | PK, IDENTITY | Identificador único del servicio. |
| Nombre | nvarchar(100) | No | NOT NULL | Nombre comercial del servicio. |
| Descripcion | nvarchar(250) | Sí | NULL | Descripción del servicio. |
| Precio | decimal(10,2) | No | CHECK >= 0 | Precio vigente en pesos mexicanos. |
| DuracionMinutos | int | No | CHECK > 0 | Duración estimada en minutos. |
| Activo | bit | No | DEFAULT 1 | Disponibilidad en el catálogo. |

## 5. Tabla Citas

Administra las reservaciones y relaciona a los
clientes, barberos y servicios.

| Campo | Tipo de dato | Nulos | Restricción | Descripción |
|---|---|---|---|---|
| IdCita | int | No | PK, IDENTITY | Identificador único de la cita. |
| IdCliente | int | No | FK | Cliente asociado. |
| IdBarbero | int | No | FK | Barbero responsable. |
| IdServicio | int | No | FK | Servicio reservado. |
| FechaHora | datetime2 | No | NOT NULL | Fecha y hora de inicio programado. |
| Estado | nvarchar(20) | No | CHECK, DEFAULT Pendiente | Estado de la reservación. |
| Observaciones | nvarchar(250) | Sí | NULL | Información adicional de la cita. |
| PrecioAcordado | decimal(10,2) | No | CHECK >= 0 | Precio histórico acordado. |
| DuracionAcordada | int | No | CHECK > 0 | Duración histórica acordada en minutos. |
| FechaRegistro | datetime2 | No | DEFAULT SYSDATETIME() | Fecha y hora de creación. |

## 6. Relaciones entre entidades

| Clave foránea | Tabla dependiente | Tabla principal | Cardinalidad | Eliminación |
|---|---|---|---|---|
| FK_Citas_Clientes | Citas | Clientes | N:1 | NO_ACTION |
| FK_Citas_Barberos | Citas | Barberos | N:1 | NO_ACTION |
| FK_Citas_Servicios | Citas | Servicios | N:1 | NO_ACTION |

Las relaciones son obligatorias desde la perspectiva
de la entidad Cita.

La eliminación de clientes, barberos o servicios
referenciados por una cita está restringida.

## 7. Restricciones CHECK

| Restricción | Tabla | Regla |
|---|---|---|
| CK_Servicios_Precio | Servicios | Precio >= 0 |
| CK_Servicios_Duracion | Servicios | DuracionMinutos > 0 |
| CK_Citas_Estado | Citas | Estados permitidos |
| CK_Citas_Precio | Citas | PrecioAcordado >= 0 |
| CK_Citas_Duracion | Citas | DuracionAcordada > 0 |

## 8. Valores predeterminados

| Tabla | Campo | Valor |
|---|---|---|
| Clientes | FechaRegistro | SYSDATETIME() |
| Barberos | Activo | 1 |
| Servicios | Activo | 1 |
| Citas | Estado | Pendiente |
| Citas | FechaRegistro | SYSDATETIME() |

## 9. Índice compuesto

| Propiedad | Descripción |
|---|---|
| Nombre | IX_Citas_Barbero_FechaHora |
| Tabla | Citas |
| Primera columna | IdBarbero |
| Segunda columna | FechaHora |
| Tipo | No único |
| Finalidad | Optimizar consultas de agenda y disponibilidad. |

## 10. Dominio de estados de las citas

| Estado | Descripción |
|---|---|
| Pendiente | Reservación registrada sin confirmar. |
| Confirmada | Reservación confirmada. |
| Completada | Servicio registrado como concluido. |
| Cancelada | Reservación cancelada. |

## 11. Reglas de negocio

- Cada cita debe asociarse a un cliente, barbero y
  servicio existentes.
- Las nuevas reservaciones requieren un barbero y
  un servicio activos.
- No se permiten superposiciones de horarios para
  un mismo barbero mediante el flujo de reservación.
- El precio y la duración acordados se conservan
  mientras no se cambie el servicio de la cita.
- Las citas completadas y canceladas son estados finales.
- No se permite completar una cita antes de finalizar
  su horario programado.
- Las observaciones pueden actualizarse incluso
  después de finalizar una cita.
- La eliminación de registros referenciados está
  restringida mediante integridad referencial.
- Las reglas temporales y de transición se validan
  en la aplicación.

## 12. Consideraciones técnicas

La estructura de la base de datos se administra mediante
migraciones de Entity Framework Core.

Las Data Annotations permiten personalizar los modelos
y validar los datos recibidos por la aplicación.

Fluent API complementa la configuración mediante
restricciones, relaciones, índices y valores predeterminados.

La tabla __EFMigrationsHistory es administrada por
Entity Framework Core y no forma parte de las cuatro
entidades de negocio.

Las validaciones de disponibilidad y transición de
estados implementadas en el controlador no sustituyen
las restricciones físicas de SQL Server.

## 13. Abreviaturas

| Abreviatura | Significado |
|---|---|
| PK | Primary Key — Clave primaria |
| FK | Foreign Key — Clave foránea |
| NULL | Admite valores nulos |
| NOT NULL | No admite valores nulos |
| IDENTITY | Identificador generado automáticamente |
| CHECK | Restricción de dominio |
| DEFAULT | Valor predeterminado |
| ORM | Object-Relational Mapping |
| EF Core | Entity Framework Core |
| MXN | Peso mexicano |