-- Crear base de datos
CREATE DATABASE IF NOT EXISTS parqueadero_db;
USE parqueadero_db;

-- Tabla de vehículos
CREATE TABLE Vehiculos (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Placa VARCHAR(10) NOT NULL,
    TipoVehiculo ENUM('Carro', 'Moto') NOT NULL,
    FechaIngreso DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FechaSalida DATETIME NULL,
    TiempoMinutos INT NULL,
    ValorPagado DECIMAL(10,2) NULL,
    CorreoEnviado BOOLEAN DEFAULT FALSE,
    Estado ENUM('Activo', 'Finalizado') DEFAULT 'Activo',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_placa_estado (Placa, Estado),
    INDEX idx_fechaIngreso (FechaIngreso)
);

-- Tabla de tarifas
CREATE TABLE Tarifas (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    TipoVehiculo ENUM('Carro', 'Moto') NOT NULL,
    TarifaPorMinuto DECIMAL(10,2) NOT NULL,
    FechaVigencia DATE NOT NULL,
    Activo BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY uk_tipo_fecha (TipoVehiculo, FechaVigencia)
);

-- Tabla de logs de correos
CREATE TABLE LogsCorreo (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VehiculoId INT NOT NULL,
    Destinatario VARCHAR(100),
    Asunto VARCHAR(200),
    Cuerpo TEXT,
    Estado ENUM('Exitoso', 'Fallido') NOT NULL,
    FechaEnvio DATETIME DEFAULT CURRENT_TIMESTAMP,
    ErrorMensaje TEXT,
    FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id) ON DELETE CASCADE,
    INDEX idx_vehiculo_fecha (VehiculoId, FechaEnvio)
);

-- Insertar tarifas iniciales
INSERT INTO Tarifas (TipoVehiculo, TarifaPorMinuto, FechaVigencia) 
VALUES 
    ('Carro', 50.00, CURDATE()),
    ('Moto', 50.00, CURDATE());


-- Verificar que todo se creó correctamente
SHOW TABLES;