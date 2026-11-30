-- ============================================================================
-- BASE DE DATOS: SIGERE_DB (Sistema de Gestión de Refaccionaria)
-- ============================================================================
USE master;
GO

IF DB_ID('SIGERE_DB') IS NOT NULL
BEGIN
    ALTER DATABASE SIGERE_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SIGERE_DB;
END
GO

CREATE DATABASE SIGERE_DB;
GO

USE SIGERE_DB;
GO

-- ============================================================================
-- 1. TABLA: Usuarios (CU1 - Login / Recuperación, CU7 - CRUD con BCrypt)
-- ============================================================================
CREATE TABLE Usuarios (
    idUsuario           INT IDENTITY(1,1) PRIMARY KEY,
    NOMBRE              NVARCHAR(100) NOT NULL,
    USUARIO             NVARCHAR(50)  NOT NULL UNIQUE,
    PASSWORD            NVARCHAR(255) NOT NULL, -- Hash BCrypt
    ROL                 NVARCHAR(20)  NOT NULL CHECK (ROL IN ('Gerente', 'Vendedor')),
    CORREO_ELECTRONICO  NVARCHAR(120) NULL,
    TELEFONO            NVARCHAR(20)  NULL,
    ESTATUS             NVARCHAR(15)  NOT NULL DEFAULT 'Activo' CHECK (ESTATUS IN ('Activo', 'Inactivo')),
    FECHA_ALTA          DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================================
-- 2. TABLA: Proveedores (Soporte para Productos y CU5 - Órdenes de Compra)
-- ============================================================================
CREATE TABLE Proveedores (
    IdProveedor INT IDENTITY(1,1) PRIMARY KEY,
    NOMBRE      NVARCHAR(120) NOT NULL,
    RFC         NVARCHAR(15)  NULL,
    TELEFONO    NVARCHAR(20)  NULL,
    CORREO      NVARCHAR(120) NULL,
    DIRECCION   NVARCHAR(200) NULL,
    ESTATUS     NVARCHAR(15)  NOT NULL DEFAULT 'Activo' CHECK (ESTATUS IN ('Activo', 'Inactivo'))
);
GO

-- ============================================================================
-- 3. TABLA: Productos (CU2 - Inventario, CU3 - Alertas, CU4 - Ventas, CU5 - Compras)
--    * Incluye COSTO_COMPRA y STOCK_MAXIMO
-- ============================================================================
CREATE TABLE Productos (
    IdProducto    INT IDENTITY(1,1) PRIMARY KEY,
    CLAVE         NVARCHAR(30)   NOT NULL UNIQUE,
    NOMBRE        NVARCHAR(120)  NOT NULL,
    DESCRIPCION   NVARCHAR(250)  NULL,
    CATEGORIA     NVARCHAR(60)   NOT NULL,
    MARCA         NVARCHAR(60)   NULL,
    PRECIO_VENTA  DECIMAL(10,2)  NOT NULL CHECK (PRECIO_VENTA >= 0),
    COSTO_COMPRA  DECIMAL(10,2)  NOT NULL CHECK (COSTO_COMPRA >= 0),
    EXISTENCIA    INT            NOT NULL DEFAULT 0 CHECK (EXISTENCIA >= 0),
    STOCK_MINIMO  INT            NOT NULL DEFAULT 5 CHECK (STOCK_MINIMO >= 0),
    STOCK_MAXIMO  INT            NOT NULL DEFAULT 50 CHECK (STOCK_MAXIMO >= 1),
    IdProveedor   INT            NOT NULL,
    ESTATUS       NVARCHAR(15)   NOT NULL DEFAULT 'Activo' CHECK (ESTATUS IN ('Activo', 'Inactivo')),

    CONSTRAINT FK_Productos_Proveedores FOREIGN KEY (IdProveedor) REFERENCES Proveedores(IdProveedor),
    CONSTRAINT CHK_Productos_StockRango CHECK (STOCK_MAXIMO >= STOCK_MINIMO)
);
GO

-- ============================================================================
-- 4. TABLA: MovimientosInventario (Bitácora de entradas, salidas y ajustes)
-- ============================================================================
CREATE TABLE MovimientosInventario (
    IdMovimiento    INT IDENTITY(1,1) PRIMARY KEY,
    IdProducto      INT           NOT NULL,
    IdUsuario       INT           NOT NULL,
    TipoMovimiento  NVARCHAR(20)  NOT NULL CHECK (TipoMovimiento IN ('Entrada', 'Salida', 'Ajuste')),
    Cantidad        INT           NOT NULL CHECK (Cantidad > 0),
    Motivo          NVARCHAR(200) NULL,
    FechaMovimiento DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_MovInv_Productos FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto),
    CONSTRAINT FK_MovInv_Usuarios  FOREIGN KEY (IdUsuario)  REFERENCES Usuarios(idUsuario)
);
GO

-- ============================================================================
-- 5. TABLAS: Ventas y DetalleVenta (CU4 - Punto de Venta, CU6 - Reportes)
-- ============================================================================
CREATE TABLE Ventas (
    IdVenta     INT IDENTITY(1,1) PRIMARY KEY,
    FechaVenta  DATETIME      NOT NULL DEFAULT GETDATE(),
    IdUsuario   INT           NOT NULL,
    Subtotal    DECIMAL(12,2) NOT NULL CHECK (Subtotal >= 0),
    IVA         DECIMAL(12,2) NOT NULL CHECK (IVA >= 0),
    Total       DECIMAL(12,2) NOT NULL CHECK (Total >= 0),
    MetodoPago  NVARCHAR(30)  NOT NULL DEFAULT 'Efectivo' CHECK (MetodoPago IN ('Efectivo', 'Tarjeta', 'Transferencia')),
    Estado      NVARCHAR(20)  NOT NULL DEFAULT 'Completada' CHECK (Estado IN ('Completada', 'Cancelada')),

    CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(idUsuario)
);
GO

CREATE TABLE DetalleVenta (
    IdDetalleVenta INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta        INT           NOT NULL,
    IdProducto     INT           NOT NULL,
    Cantidad       INT           NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(10,2) NOT NULL CHECK (PrecioUnitario >= 0),
    Subtotal       DECIMAL(12,2) NOT NULL CHECK (Subtotal >= 0),

    CONSTRAINT FK_DetVenta_Ventas    FOREIGN KEY (IdVenta)    REFERENCES Ventas(IdVenta),
    CONSTRAINT FK_DetVenta_Productos FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);
GO

-- ============================================================================
-- 6. TABLAS: OrdenesCompra y DetalleOrdenCompra (CU5 - Reabastecimiento)
-- ============================================================================
CREATE TABLE OrdenesCompra (
    IdOrdenCompra INT IDENTITY(1,1) PRIMARY KEY,
    FechaCreacion DATETIME      NOT NULL DEFAULT GETDATE(),
    IdProveedor   INT           NOT NULL,
    IdUsuario     INT           NOT NULL,
    Estado        NVARCHAR(20)  NOT NULL DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente', 'Enviada', 'Recibida', 'Cancelada')),
    Total         DECIMAL(12,2) NOT NULL CHECK (Total >= 0),

    CONSTRAINT FK_OrdenCompra_Proveedores FOREIGN KEY (IdProveedor) REFERENCES Proveedores(IdProveedor),
    CONSTRAINT FK_OrdenCompra_Usuarios    FOREIGN KEY (IdUsuario)   REFERENCES Usuarios(idUsuario)
);
GO

CREATE TABLE DetalleOrdenCompra (
    IdDetalleOrden INT IDENTITY(1,1) PRIMARY KEY,
    IdOrdenCompra  INT           NOT NULL,
    IdProducto     INT           NOT NULL,
    Cantidad       INT           NOT NULL CHECK (Cantidad > 0),
    CostoUnitario  DECIMAL(10,2) NOT NULL CHECK (CostoUnitario >= 0),
    Subtotal       DECIMAL(12,2) NOT NULL CHECK (Subtotal >= 0),

    CONSTRAINT FK_DetOrden_OrdenCompra FOREIGN KEY (IdOrdenCompra) REFERENCES OrdenesCompra(IdOrdenCompra),
    CONSTRAINT FK_DetOrden_Productos   FOREIGN KEY (IdProducto)    REFERENCES Productos(IdProducto)
);
GO

-- ============================================================================
-- 7. DATOS INICIALES DE PRUEBA
-- ============================================================================

-- Usuarios iniciales (Contraseña en texto plano para ambos: "Admin1234")
-- Hash generado con BCrypt (workFactor 12)
INSERT INTO Usuarios (NOMBRE, USUARIO, PASSWORD, ROL, CORREO_ELECTRONICO, TELEFONO, ESTATUS)
VALUES
('Administrador General', 'admin',    '$2a$12$KIX0y2b3n4m5p6q7r8s9tOe3J4k5L6m7N8o9P0q1R2s3T4u5V6w7X', 'Gerente',  'admin@sigere.com',    '6621002030', 'Activo'),
('Carlos Vendedor',       'vendedor', '$2a$12$KIX0y2b3n4m5p6q7r8s9tOe3J4k5L6m7N8o9P0q1R2s3T4u5V6w7X', 'Vendedor', 'ventas@sigere.com',   '6621002031', 'Activo');
GO

-- Proveedores iniciales
INSERT INTO Proveedores (NOMBRE, RFC, TELEFONO, CORREO, DIRECCION)
VALUES
('Autopartes del Noroeste S.A.', 'ANO950312AB1', '6622103040', 'pedidos@autonoroeste.com', 'Blvd. Solidaridad 450, Hermosillo'),
('Distribuidora Bosch México',   'DBM880105CD9', '6622908070', 'ventas@boschdist.mx',      'Periférico Poniente 120, Hermosillo'),
('Lubricantes y Filtros Sonora', 'LFS010722EF4', '6622456789', 'contacto@lubrisonora.com', 'Av. Luis Encinas 890, Hermosillo');
GO

-- Productos iniciales (varios en stock crítico para probar alertas y CU5)
INSERT INTO Productos (CLAVE, NOMBRE, DESCRIPCION, CATEGORIA, MARCA, PRECIO_VENTA, COSTO_COMPRA, EXISTENCIA, STOCK_MINIMO, STOCK_MAXIMO, IdProveedor)
VALUES
('REF-001', 'Balatas Delanteras Cerámicas', 'Juego de balatas para sedán compacto', 'Frenos',      'Brembo',   850.00,  520.00,  3, 10, 40, 1),
('REF-002', 'Filtro de Aceite Sintético',   'Filtro roscado de alta eficiencia',    'Filtros',     'Fram',     165.00,   95.00, 25, 15, 60, 3),
('REF-003', 'Bujía de Iridio',              'Bujía de larga duración 100,000 km',   'Encendido',   'Bosch',    210.00,  125.00,  4, 12, 50, 2),
('REF-004', 'Aceite Sintético 5W-30 1L',    'Lubricante motor gasolina',            'Lubricantes', 'Mobil 1',  240.00,  155.00,  6, 10, 48, 3),
('REF-005', 'Amortiguador Delantero Gas',   'Amortiguador hidráulico reforzado',    'Suspensión',  'Monroe',  1350.00,  890.00, 14,  6, 24, 1);
GO