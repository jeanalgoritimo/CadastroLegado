IF DB_ID(N'CadastroLegadoDB') IS NULL EXEC(N'CREATE DATABASE CadastroLegadoDB');
GO
USE CadastroLegadoDB;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF OBJECT_ID('dbo.Usuarios','U') IS NULL
 CREATE TABLE dbo.Usuarios(Id int IDENTITY PRIMARY KEY, Nome nvarchar(120) NOT NULL, Login nvarchar(80) NOT NULL UNIQUE, SenhaHash nvarchar(500) NOT NULL, Ativo bit NOT NULL DEFAULT 1, Perfil nvarchar(30) NOT NULL DEFAULT 'Usuario' CHECK(Perfil IN ('Usuario','Administrador')));
IF COL_LENGTH('dbo.Usuarios','Perfil') IS NULL
 ALTER TABLE dbo.Usuarios ADD Perfil nvarchar(30) NOT NULL CONSTRAINT DF_Usuarios_Perfil DEFAULT 'Usuario' CHECK(Perfil IN ('Usuario','Administrador'));
IF OBJECT_ID('dbo.ControleTentativasLogin','U') IS NULL
 CREATE TABLE dbo.ControleTentativasLogin(Id int IDENTITY PRIMARY KEY, Login nvarchar(80) NOT NULL UNIQUE, Tentativas int NOT NULL DEFAULT 0, PrimeiraTentativaUtc datetime2 NULL, BloqueadoAteUtc datetime2 NULL);
IF OBJECT_ID('dbo.AuditoriaAutenticacao','U') IS NULL
 CREATE TABLE dbo.AuditoriaAutenticacao(Id bigint IDENTITY PRIMARY KEY, Login nvarchar(80) NULL, TipoEvento nvarchar(40) NOT NULL, Descricao nvarchar(300) NULL, EnderecoIP nvarchar(45) NULL, DataEventoUtc datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.AuditoriaAutenticacao') AND name='IX_Auditoria_Data')
 CREATE INDEX IX_Auditoria_Data ON dbo.AuditoriaAutenticacao(DataEventoUtc DESC,Id DESC);
COMMIT;
GO
SELECT Id,Nome,Login,Perfil,Ativo FROM dbo.Usuarios;
