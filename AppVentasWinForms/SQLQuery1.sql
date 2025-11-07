USE AppVentasDb;
GO

IF OBJECT_ID('dbo.DetalleVentas','U') IS NOT NULL DROP TABLE dbo.DetalleVentas;
IF OBJECT_ID('dbo.Productos','U')     IS NOT NULL DROP TABLE dbo.Productos;
IF OBJECT_ID('dbo.Clientes','U')      IS NOT NULL DROP TABLE dbo.Clientes;
IF OBJECT_ID('dbo.Proveedores','U')   IS NOT NULL DROP TABLE dbo.Proveedores;
IF OBJECT_ID('dbo.Categorias','U')    IS NOT NULL DROP TABLE dbo.Categorias;
GO

CREATE TABLE dbo.Categorias(
  CategoriaID INT IDENTITY(1,1) PRIMARY KEY,
  NombreCategoria NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.Proveedores(
  ProveedorID INT IDENTITY(1,1) PRIMARY KEY,
  NombreProveedor NVARCHAR(100) NOT NULL,
  Telefono NVARCHAR(20) NULL,
  Correo NVARCHAR(100) NULL,
  Direccion NVARCHAR(200) NULL
);

CREATE TABLE dbo.Clientes(
  ClienteID INT IDENTITY(1,1) PRIMARY KEY,
  NombreCompleto NVARCHAR(150) NOT NULL,
  Correo NVARCHAR(100) NULL,
  Telefono NVARCHAR(20) NULL,
  Direccion NVARCHAR(200) NULL
);

CREATE TABLE dbo.Productos(
  ProductoID INT IDENTITY(1,1) PRIMARY KEY,
  NombreProducto NVARCHAR(100) NOT NULL,
  Precio DECIMAL(10,2) NOT NULL,
  Stock INT NOT NULL,
  CategoriaID INT NOT NULL
    CONSTRAINT FK_Productos_Categorias
    REFERENCES dbo.Categorias(CategoriaID)
);

-- (Opcional) Semillas
INSERT INTO dbo.Categorias (NombreCategoria)
VALUES ('Bebidas alcohólicas');

INSERT INTO dbo.Proveedores (NombreProveedor, Telefono, Correo, Direccion)
VALUES ('Distribuidora Caribe', '809-555-0001', 'ventas@caribe.com', 'Sto. Dgo.');

INSERT INTO dbo.Clientes (NombreCompleto, Correo, Telefono, Direccion)
VALUES ('Camila Camacho', 'camila@mail.com', '809-000-0001', 'Sto. Dgo.'),
       ('Oliver Ubri',    'oliver@mail.com', '809-000-0002', 'Sto. Dgo.'),
       ('Edward Francisco','edward@mail.com','809-000-0003','Sto. Dgo.');

DECLARE @catId INT = (SELECT TOP 1 CategoriaID FROM dbo.Categorias WHERE NombreCategoria='Bebidas alcohólicas');

INSERT INTO dbo.Productos (NombreProducto, Precio, Stock, CategoriaID)
VALUES ('Cerveza 355ml',   120.00, 50, @catId),
       ('Vino Tinto 750ml',950.00, 20, @catId),
       ('Ron 700ml',       750.00, 15, @catId);
GO

SELECT * FROM dbo.Clientes;
SELECT p.ProductoID, p.NombreProducto, p.Precio, p.Stock, c.NombreCategoria
FROM dbo.Productos p JOIN dbo.Categorias c ON p.CategoriaID = c.CategoriaID;
