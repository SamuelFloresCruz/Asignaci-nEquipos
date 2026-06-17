-- Script de creación de base de datos para SQL Server
-- Ejecutar manualmente en SQL Server Management Studio.

CREATE DATABASE PlayersTeamsDb;
GO

USE PlayersTeamsDb;
GO

CREATE TABLE Teams (
    TeamId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Coach NVARCHAR(100) NULL,
    City NVARCHAR(100) NULL
);
GO

CREATE TABLE Players (
    PlayerId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Position NVARCHAR(100) NULL,
    TeamId INT NULL,
    CONSTRAINT FK_Players_Teams FOREIGN KEY (TeamId) REFERENCES Teams(TeamId) ON DELETE SET NULL
);
GO

PRINT 'Base de datos PlayersTeamsDb creada con las tablas Teams y Players.';
