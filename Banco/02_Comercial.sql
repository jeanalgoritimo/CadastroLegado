USE CadastroLegadoDB;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF COL_LENGTH('dbo.ControleTentativasLogin','Id') IS NULL ALTER TABLE dbo.ControleTentativasLogin ADD Id int IDENTITY NOT NULL;
IF OBJECT_ID('dbo.Categorias','U') IS NULL CREATE TABLE dbo.Categorias(Id int IDENTITY PRIMARY KEY,Nome nvarchar(100) NOT NULL UNIQUE,Descricao nvarchar(300) NULL);
IF OBJECT_ID('dbo.Clientes','U') IS NULL CREATE TABLE dbo.Clientes(Id int IDENTITY PRIMARY KEY,Nome nvarchar(150) NOT NULL,Email nvarchar(150) NULL,Telefone nvarchar(20) NULL,Documento nvarchar(20) NULL,DataCadastro datetime2 NOT NULL DEFAULT SYSDATETIME());
IF OBJECT_ID('dbo.Fornecedores','U') IS NULL CREATE TABLE dbo.Fornecedores(Id int IDENTITY PRIMARY KEY,RazaoSocial nvarchar(150) NOT NULL,Cnpj nvarchar(18) NULL,Email nvarchar(150) NULL,Telefone nvarchar(20) NULL);
IF OBJECT_ID('dbo.Modelos','U') IS NULL CREATE TABLE dbo.Modelos(Id int IDENTITY PRIMARY KEY,CategoriaId int NOT NULL REFERENCES dbo.Categorias(Id),Nome nvarchar(100) NOT NULL);
IF OBJECT_ID('dbo.Produtos','U') IS NULL CREATE TABLE dbo.Produtos(Id int IDENTITY PRIMARY KEY,Nome nvarchar(150) NOT NULL,ModeloId int NOT NULL REFERENCES dbo.Modelos(Id),FornecedorId int NOT NULL REFERENCES dbo.Fornecedores(Id),Preco decimal(18,2) NOT NULL CHECK(Preco>=0),Estoque int NOT NULL DEFAULT 0 CHECK(Estoque>=0),Ativo bit NOT NULL DEFAULT 1);
COMMIT;
GO
