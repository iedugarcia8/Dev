CREATE DATABASE AlertasConveniosDb;
GO

USE AlertasConveniosDb;
GO

CREATE TABLE Convenios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    Responsable NVARCHAR(120) NOT NULL,
    CorreoNotificacion NVARCHAR(200) NOT NULL,
    FechaVencimiento DATE NOT NULL,
    AlertaUnMesEnviada BIT NOT NULL DEFAULT(0),
    AlertaVeinteDiasEnviada BIT NOT NULL DEFAULT(0)
);
GO
