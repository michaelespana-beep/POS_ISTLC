/*
    ============================================================================
    POS_ISTLC - INSTALACION COMPLETA DE LA BASE DE DATOS (DESDE CERO)
    ============================================================================

    USAR ESTE ARCHIVO CUANDO SE TRABAJA EN UNA COMPUTADORA NUEVA
    (por ejemplo la del laboratorio del instituto), donde todavia no existe
    nada: ni la base, ni las tablas, ni los procedimientos.

    COMO EJECUTARLO
    ---------------
    1. Abrir SQL Server Management Studio (SSMS) y conectarse al servidor.
    2. Archivo > Abrir > Archivo... y seleccionar este archivo.
    3. Verificar que arriba, en la lista de bases, diga "master".
    4. Presionar F5 (Ejecutar).

    El script se puede ejecutar varias veces sin problema: no borra datos,
    solo crea lo que falta y actualiza los procedimientos.

    NOTA: este archivo incluye TODO lo que hay en CRUD_Clientes_Productos.sql.
    Si se modifica un procedimiento, hay que modificarlo en los dos archivos.
    ============================================================================
*/

/* ============================================================
   1) BASE DE DATOS
   ============================================================ */
IF DB_ID('POS_ISTLC') IS NULL
BEGIN
    PRINT 'Creando la base de datos POS_ISTLC...';
    CREATE DATABASE POS_ISTLC;
END
ELSE
    PRINT 'La base de datos POS_ISTLC ya existe.';
GO

USE POS_ISTLC;
GO

/* ============================================================
   2) TABLAS
   ============================================================ */

IF OBJECT_ID('dbo.USUARIO', 'U') IS NULL
BEGIN
    PRINT 'Creando tabla USUARIO...';
    CREATE TABLE dbo.USUARIO
    (
        ID         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CODIGO     VARCHAR(20)  NULL,
        NOMBRES    VARCHAR(100) NULL,
        APELLIDOS  VARCHAR(100) NULL,
        CONTRASENA VARCHAR(100) NULL,
        ESTADO     VARCHAR(1)   NULL
    );
END;
GO

IF OBJECT_ID('dbo.CLIENTE', 'U') IS NULL
BEGIN
    PRINT 'Creando tabla CLIENTE...';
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
    PRINT 'Creando tabla PRODUCTOS...';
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

/* Columnas que necesita el formulario de productos (frmProducto). */
IF COL_LENGTH('dbo.PRODUCTOS', 'NOMBRE') IS NULL
    ALTER TABLE dbo.PRODUCTOS ADD NOMBRE VARCHAR(150) NULL;
GO

IF COL_LENGTH('dbo.PRODUCTOS', 'STOCK') IS NULL
    ALTER TABLE dbo.PRODUCTOS ADD STOCK INT NULL
        CONSTRAINT DF_PRODUCTOS_STOCK DEFAULT (0);
GO

/* ============================================================
   3) USUARIO PARA PODER INICIAR SESION
   Sin este registro la aplicacion no deja entrar.
   ============================================================ */
IF NOT EXISTS (SELECT 1 FROM dbo.USUARIO WHERE CODIGO = 'ANDERMUNOZ')
BEGIN
    PRINT 'Creando usuario de acceso ANDERMUNOZ...';
    INSERT INTO dbo.USUARIO (CODIGO, NOMBRES, APELLIDOS, CONTRASENA, ESTADO)
    VALUES ('ANDERMUNOZ', 'ANDERSON JAVIER', 'MUNOZ RIVERA', '123456', 'A');
END;
GO

/* ============================================================
   4) PROCEDIMIENTO DE INICIO DE SESION
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.SP_CONS_LOGIN
    @USUARIO    VARCHAR(30),
    @CONTRASENA VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, CODIGO, NOMBRES, APELLIDOS, CONTRASENA, ESTADO
    FROM dbo.USUARIO
    WHERE CODIGO = @USUARIO
      AND CONTRASENA = @CONTRASENA;
END;
GO

/* ============================================================
   5) PROCEDIMIENTOS DE CLIENTES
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
   6) PROCEDIMIENTOS DE PRODUCTOS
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

CREATE OR ALTER PROCEDURE dbo.SP_CONS_PRODUCTOS
    @CODIGO VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  CODIGO                  AS codigo,
            ISNULL(NOMBRE, '')      AS nombre,
            ISNULL(DESCRIPCION, '') AS descripcion,
            ISNULL(PRECIO, 0)       AS precio,
            ISNULL(STOCK, 0)        AS stock,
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

/* ============================================================
   7) VERIFICACION FINAL
   Revise los resultados: debe ver 3 tablas y 9 procedimientos.
   ============================================================ */
PRINT '';
PRINT '=========================================================';
PRINT ' INSTALACION TERMINADA';
PRINT '=========================================================';
GO

SELECT @@SERVERNAME AS nombre_del_servidor_para_conexion_txt;

SELECT 'TABLA' AS tipo, name AS objeto FROM sys.tables
UNION ALL
SELECT 'PROCEDIMIENTO', name FROM sys.procedures
ORDER BY tipo, objeto;

SELECT CODIGO AS usuario_para_iniciar_sesion, CONTRASENA AS contrasena
FROM dbo.USUARIO;
GO
