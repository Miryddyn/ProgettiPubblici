USE Master;
GO

If DB_ID('OfficinaDb') IS NULL 
	Create Database OfficinaDb;
GO

USE OfficinaDb;
GO

if OBJECT_ID('Cliente', 'U') IS NULL 
CREATE TABLE Cliente(
	clienteID int PRIMARY KEY IDENTITY(1,1),
	codice char(32) NOT NULL DEFAULT NEWID() UNIQUE,
	nome varchar(250) NOT NULL,
	cognome varchar(250) NOT NULL,
	indirizzo varchar(250),
	telefono varchar(20),
	email varchar(250)
);
GO

IF OBJECT_ID('Intervento', 'U') IS NULL
CREATE TABLE Intervento(
	interventoID int PRIMARY KEY IDENTITY(1,1),
	codice char(32) NOT NULL DEFAULT NEWID() UNIQUE,
	targa varchar(20) NOT NULL,
	modello varchar(250) NOT NULL,
	marca varchar(250) NOT NULL,
	anno int NOT NULL,
	prezzo decimal(18,2) NOT NULL,
	stato varchar(50) CHECK(stato IN ('In corso','Completato','Da eseguire')),
	data_ingresso datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
	clienteRIF int NOT NULL,
	FOREIGN KEY (clienteRIF) REFERENCES dbo.Cliente(clienteID) ON DELETE CASCADE
);
GO

SELECT * FROM Cliente 
	JOIN Intervento on Cliente.clienteID=Intervento.clienteRIF
	ORDER BY Cliente.clienteID;


	USE [OfficinaDb]
GO

SELECT *
  FROM [dbo].[ClienteIntervento]

GO

