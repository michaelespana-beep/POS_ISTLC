/*
    POS_ISTLC - CRUD de CLIENTES y PRODUCTOS
    ----------------------------------------
    Este script esta ajustado a las tablas REALES de la base POS_ISTLC:
        dbo.CLIENTE   (CEDULA, NOMBRES, APELLIDOS, MAIL, DIRECCION, CELULAR, ESTADO)
        dbo.PRODUCTOS (CODIGO, DESCRIPCION, CATEGORIA, PRECIO, APLICA_IVA, ESTADO)

    Notas:
    - ESTADO en la base se guarda como 'A' / 'I' (VARCHAR(1)), pero los
      formularios trabajan con 'ACTIVO' / 'INACTIVO'. La conversion se hace
      dentro de los procedimientos, por eso NO se modifica la tabla.
    - A la tabla PRODUCTOS se le agregan las columnas NOMBRE y STOCK, que son
      las que pide frmProducto y que la tabla original no tenia.

    Ejecutar TODO el archivo en SQL Server Management Studio.
*/
USE POS_ISTLC;
GO

/* ============================================================
   1) AJUSTES DE TABLAS
   ============================================================ */

/* La tabla CLIENTE debe existir; si no esta, se crea con el mismo formato. */
IF OBJECT_ID('dbo.CLIENTE', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CLIENTE
    (
        CEDULA    VARCHAR(20)  NOT NULL PRIMARY KEY,
        NOMBRES   VARCHAR(100) NULL,
        APELLIDOS VARCHAR(100) NULL,
        MAIL      VARCHAR(100) NULL,
        DIRECCION VARCHAR(100) NULL,
        CELULAR   VARCHAR(100) NULL,
        ESTADO    VARCHAR(1)   NULL
    );
END;
GO

IF OBJECT_ID('dbo.PRODUCTOS', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PRODUCTOS
    (
        CODIGO      VARCHAR(100)  NOT NULL PRIMARY KEY,
        DESCRIPCION VARCHAR(100)  NULL,
        CATEGORIA   VARCHAR(100)  NULL,
        PRECIO      DECIMAL(10,2) NULL,
        APLICA_IVA  VARCHAR(1)    NULL,
        ESTADO      VARCHAR(1)    NULL
    );
END;
GO

/* Columnas que necesita el formulario de productos. */
IF COL_LENGTH('dbo.PRODUCTOS', 'NOMBRE') IS NULL
    ALTER TABLE dbo.PRODUCTOS ADD NOMBRE VARCHAR(150) NULL;
GO

IF COL_LENGTH('dbo.PRODUCTOS', 'STOCK') IS NULL
    ALTER TABLE dbo.PRODUCTOS ADD STOCK INT NULL
        CONSTRAINT DF_PRODUCTOS_STOCK DEFAULT (0);
GO

/* ============================================================
   2) PROCEDIMIENTOS DE CLIENTES
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.SP_INS_CLIENTE
    @CEDULA    VARCHAR(20),
    @NOMBRES   VARCHAR(100),
    @APELLIDOS VARCHAR(100),
    @MAIL      VARCHAR(100),
    @DIRECCION VARCHAR(100),
    @CELULAR   VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.CLIENTE WHERE CEDULA = @CEDULA)
        THROW 50001, 'Ya existe un cliente con esa cedula.', 1;

    INSERT INTO dbo.CLIENTE (CEDULA, NOMBRES, APELLIDOS, MAIL, DIRECCION, CELULAR, ESTADO)
    VALUES (@CEDULA, @NOMBRES, @APELLIDOS, @MAIL, @DIRECCION, @CELULAR, 'A');
END;
GO

/* Consulta todos los clientes, o solo uno si se envia la cedula.
   IMPORTANTE: el parametro tiene valor por defecto NULL. */
CREATE OR ALTER PROCEDURE dbo.SP_CONS_CLIENTES
    @CEDULA VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  CEDULA    AS cedula,
            NOMBRES   AS nombres,
            APELLIDOS AS apellidos,
            MAIL      AS mail,
            DIRECCION AS direccion,
            CELULAR   AS celular,
            CASE WHEN ISNULL(ESTADO, 'A') = 'I' THEN 'INACTIVO' ELSE 'ACTIVO' END AS estado
    FROM dbo.CLIENTE
    WHERE @CEDULA IS NULL
       OR LTRIM(RTRIM(@CEDULA)) = ''
       OR CEDULA = @CEDULA
    ORDER BY APELLIDOS, NOMBRES;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_ACT_CLIENTE
    @CEDULA    VARCHAR(20),
    @NOMBRES   VARCHAR(100),
    @APELLIDOS VARCHAR(100),
    @MAIL      VARCHAR(100),
    @DIRECCION VARCHAR(100),
    @CELULAR   VARCHAR(100),
    @ESTADO    VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENTE WHERE CEDULA = @CEDULA)
        THROW 50002, 'No existe un cliente con esa cedula.', 1;

    UPDATE dbo.CLIENTE
    SET NOMBRES   = @NOMBRES,
        APELLIDOS = @APELLIDOS,
        MAIL      = @MAIL,
        DIRECCION = @DIRECCION,
        CELULAR   = @CELULAR,
        ESTADO    = CASE WHEN UPPER(LTRIM(@ESTADO)) LIKE 'I%' THEN 'I' ELSE 'A' END
    WHERE CEDULA = @CEDULA;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_ELI_CLIENTE
    @CEDULA VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.CLIENTE WHERE CEDULA = @CEDULA)
        THROW 50003, 'No existe un cliente con esa cedula.', 1;

    DELETE FROM dbo.CLIENTE WHERE CEDULA = @CEDULA;
END;
GO

/* ============================================================
   3) PROCEDIMIENTOS DE PRODUCTOS (sobre la tabla PRODUCTOS)
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.SP_INS_PRODUCTO
    @CODIGO      VARCHAR(100),
    @NOMBRE      VARCHAR(150),
    @DESCRIPCION VARCHAR(100),
    @PRECIO      DECIMAL(10,2),
    @STOCK       INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.PRODUCTOS WHERE CODIGO = @CODIGO)
        THROW 50004, 'Ya existe un producto con ese codigo.', 1;

    IF @PRECIO < 0
        THROW 50007, 'El precio no puede ser negativo.', 1;

    IF @STOCK < 0
        THROW 50008, 'El stock no puede ser negativo.', 1;

    INSERT INTO dbo.PRODUCTOS (CODIGO, NOMBRE, DESCRIPCION, CATEGORIA, PRECIO, APLICA_IVA, STOCK, ESTADO)
    VALUES (@CODIGO, @NOMBRE, @DESCRIPCION, 'GENERAL', @PRECIO, 'S', @STOCK, 'A');
END;
GO

/* Consulta todos los productos, o solo uno si se envia el codigo. */
CREATE OR ALTER PROCEDURE dbo.SP_CONS_PRODUCTOS
    @CODIGO VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  CODIGO                        AS codigo,
            ISNULL(NOMBRE, '')            AS nombre,
            ISNULL(DESCRIPCION, '')       AS descripcion,
            ISNULL(PRECIO, 0)             AS precio,
            ISNULL(STOCK, 0)              AS stock,
            CASE WHEN ISNULL(ESTADO, 'A') = 'I' THEN 'INACTIVO' ELSE 'ACTIVO' END AS estado
    FROM dbo.PRODUCTOS
    WHERE @CODIGO IS NULL
       OR LTRIM(RTRIM(@CODIGO)) = ''
       OR CODIGO = @CODIGO
    ORDER BY nombre, codigo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_ACT_PRODUCTO
    @CODIGO      VARCHAR(100),
    @NOMBRE      VARCHAR(150),
    @DESCRIPCION VARCHAR(100),
    @PRECIO      DECIMAL(10,2),
    @STOCK       INT,
    @ESTADO      VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.PRODUCTOS WHERE CODIGO = @CODIGO)
        THROW 50005, 'No existe un producto con ese codigo.', 1;

    UPDATE dbo.PRODUCTOS
    SET NOMBRE      = @NOMBRE,
        DESCRIPCION = @DESCRIPCION,
        PRECIO      = @PRECIO,
        STOCK       = @STOCK,
        ESTADO      = CASE WHEN UPPER(LTRIM(@ESTADO)) LIKE 'I%' THEN 'I' ELSE 'A' END
    WHERE CODIGO = @CODIGO;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_ELI_PRODUCTO
    @CODIGO VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.PRODUCTOS WHERE CODIGO = @CODIGO)
        THROW 50006, 'No existe un producto con ese codigo.', 1;

    DELETE FROM dbo.PRODUCTOS WHERE CODIGO = @CODIGO;
END;
GO
