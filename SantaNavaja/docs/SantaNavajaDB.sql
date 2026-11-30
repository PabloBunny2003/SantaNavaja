IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Barberos] (
    [IdBarbero] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Apellidos] nvarchar(100) NOT NULL,
    [Especialidad] nvarchar(100) NOT NULL,
    [Telefono] varchar(15) NOT NULL,
    [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [FechaContratacion] date NULL,
    CONSTRAINT [PK_Barberos] PRIMARY KEY ([IdBarbero])
);

CREATE TABLE [Clientes] (
    [IdCliente] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Apellidos] nvarchar(100) NOT NULL,
    [Telefono] varchar(15) NOT NULL,
    [Correo] nvarchar(100) NULL,
    [FechaRegistro] datetime2 NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([IdCliente])
);

CREATE TABLE [Servicios] (
    [IdServicio] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Descripcion] nvarchar(250) NULL,
    [Precio] decimal(10,2) NOT NULL,
    [DuracionMinutos] int NOT NULL,
    [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_Servicios] PRIMARY KEY ([IdServicio]),
    CONSTRAINT [CK_Servicios_Duracion] CHECK ([DuracionMinutos] > 0),
    CONSTRAINT [CK_Servicios_Precio] CHECK ([Precio] >= 0)
);

CREATE TABLE [Citas] (
    [IdCita] int NOT NULL IDENTITY,
    [IdCliente] int NOT NULL,
    [IdBarbero] int NOT NULL,
    [IdServicio] int NOT NULL,
    [FechaHora] datetime2 NOT NULL,
    [Estado] nvarchar(20) NOT NULL DEFAULT N'Pendiente',
    [Observaciones] nvarchar(250) NULL,
    [PrecioAcordado] decimal(10,2) NOT NULL,
    [DuracionAcordada] int NOT NULL,
    [FechaRegistro] datetime2 NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT [PK_Citas] PRIMARY KEY ([IdCita]),
    CONSTRAINT [CK_Citas_Duracion] CHECK ([DuracionAcordada] > 0),
    CONSTRAINT [CK_Citas_Estado] CHECK ([Estado] IN ('Pendiente', 'Confirmada', 'Completada', 'Cancelada')),
    CONSTRAINT [CK_Citas_Precio] CHECK ([PrecioAcordado] >= 0),
    CONSTRAINT [FK_Citas_Barberos] FOREIGN KEY ([IdBarbero]) REFERENCES [Barberos] ([IdBarbero]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Citas_Clientes] FOREIGN KEY ([IdCliente]) REFERENCES [Clientes] ([IdCliente]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Citas_Servicios] FOREIGN KEY ([IdServicio]) REFERENCES [Servicios] ([IdServicio]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Citas_Barbero_FechaHora] ON [Citas] ([IdBarbero], [FechaHora]);

CREATE INDEX [IX_Citas_IdCliente] ON [Citas] ([IdCliente]);

CREATE INDEX [IX_Citas_IdServicio] ON [Citas] ([IdServicio]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130025902_InitialCreate', N'10.0.15');

COMMIT;
GO

