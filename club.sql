
DROP DATABASE IF EXISTS Club;
CREATE DATABASE Club;
USE Club;

-- =========================
-- TABLA SOCIOS
-- =========================
CREATE TABLE Socio(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40),
    apellido VARCHAR(40),
    direccion VARCHAR(80),
    telefono VARCHAR(20),
    email VARCHAR(60),
    fechaAlta DATE,
    estado ENUM('ACTIVO','SUSPENDIDO') DEFAULT 'ACTIVO'
);

-- =========================
-- TABLA NO SOCIOS
-- =========================
CREATE TABLE NoSocio(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40),
    apellido VARCHAR(40),
    telefono VARCHAR(20)
);

-- =========================
-- TABLA CARNET
-- =========================
CREATE TABLE Carnet(
    id INT AUTO_INCREMENT PRIMARY KEY,
    idSocio INT,
    fechaEmision DATE,
    FOREIGN KEY(idSocio) REFERENCES Socio(id)
);

-- =========================
-- TABLA CUOTAS
-- =========================
CREATE TABLE Cuota(
    id INT AUTO_INCREMENT PRIMARY KEY,
    idSocio INT,
    fechaPago DATE,
    fechaVencimiento DATE,
    importe DECIMAL(10,2),
    estado ENUM('PAGADA','VENCIDA') DEFAULT 'PAGADA',
    FOREIGN KEY(idSocio) REFERENCES Socio(id)
);

-- =========================
-- TABLA PROFESOR
-- =========================
CREATE TABLE Profesor(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40),
    apellido VARCHAR(40),
    especialidad VARCHAR(50),
    sueldo DECIMAL(10,2)
);

-- =========================
-- TABLA ACTIVIDAD
-- =========================
CREATE TABLE Actividad(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50),
    horario VARCHAR(30),
    idProfesor INT,
    FOREIGN KEY(idProfesor) REFERENCES Profesor(id)
);

-- =========================
-- TABLA INSCRIPCION
-- =========================
CREATE TABLE Inscripcion(
    id INT AUTO_INCREMENT PRIMARY KEY,
    idSocio INT NULL,
    idNoSocio INT NULL,
    idActividad INT,
    fecha DATE,
    FOREIGN KEY(idSocio) REFERENCES Socio(id),
    FOREIGN KEY(idNoSocio) REFERENCES NoSocio(id),
    FOREIGN KEY(idActividad) REFERENCES Actividad(id)
);

-- =========================
-- TABLA ASISTENCIA PROFESOR
-- =========================
CREATE TABLE AsistenciaProfesor(
    id INT AUTO_INCREMENT PRIMARY KEY,
    idProfesor INT,
    fecha DATE,
    horaIngreso TIME,
    FOREIGN KEY(idProfesor) REFERENCES Profesor(id)
);

-- =========================
-- TABLA RUTINA
-- =========================
CREATE TABLE Rutina(
    id INT AUTO_INCREMENT PRIMARY KEY,
    idSocio INT,
    idProfesor INT,
    descripcion VARCHAR(200),
    FOREIGN KEY(idSocio) REFERENCES Socio(id),
    FOREIGN KEY(idProfesor) REFERENCES Profesor(id)
);

-- =========================
-- DATOS SOCIOS (10)
-- =========================
INSERT INTO Socio(nombre,apellido,direccion,telefono,email,fechaAlta,estado) VALUES
('Juan','Perez','Av Siempre Viva 123','111111111','juan@mail.com','2026-01-10','ACTIVO'),
('Ana','Gomez','Mitre 456','222222222','ana@mail.com','2026-01-11','ACTIVO'),
('Luis','Fernandez','Belgrano 100','333333333','luis@mail.com','2026-01-12','ACTIVO'),
('María','Lopez','San Martín 200','444444444','maria@mail.com','2026-01-13','ACTIVO'),
('Pedro','Ruiz','Sarmiento 300','555555555','pedro@mail.com','2026-01-14','ACTIVO'),
('Laura','Martinez','Roca 500','666666666','laura@mail.com','2026-01-15','ACTIVO'),
('Carlos','Diaz','Lavalle 600','777777777','carlos@mail.com','2026-01-16','ACTIVO'),
('Sofia','Acosta','Moreno 700','888888888','sofia@mail.com','2026-01-17','ACTIVO'),
('Diego','Romero','Brown 800','999999999','diego@mail.com','2026-01-18','ACTIVO'),
('Valeria','Sosa','Rivadavia 900','101010101','valeria@mail.com','2026-01-19','ACTIVO');

-- NO SOCIOS (10)
INSERT INTO NoSocio(nombre,apellido,telefono) VALUES
('Mario','Suarez','111111'),
('Rocio','Perez','222222'),
('Tomas','Nuñez','333333'),
('Lucia','Gil','444444'),
('Martin','Mendez','555555'),
('Paula','Vega','666666'),
('Julian','Luna','777777'),
('Camila','Castro','888888'),
('Nicolas','Silva','999999'),
('Elena','Flores','101010');

-- PROFESORES (10)
INSERT INTO Profesor(nombre,apellido,especialidad,sueldo) VALUES
('Pablo','Ramos','Musculación',350000),
('Jorge','Diaz','Spinning',350000),
('Carla','Ruiz','Yoga',350000),
('Natalia','Lopez','Pilates',350000),
('Hugo','Sosa','Crossfit',350000),
('Sandra','Perez','Natación',350000),
('Miguel','Fernandez','Funcional',350000),
('Andrea','Vega','Zumba',350000),
('Ricardo','Torres','Boxeo',350000),
('Marina','Suarez','Aeróbica',350000);

-- ACTIVIDADES (10)
INSERT INTO Actividad(nombre,horario,idProfesor) VALUES
('Musculación','08:00',1),
('Spinning','09:00',2),
('Yoga','10:00',3),
('Pilates','11:00',4),
('Crossfit','12:00',5),
('Natación','13:00',6),
('Funcional','14:00',7),
('Zumba','15:00',8),
('Boxeo','16:00',9),
('Aeróbica','17:00',10);

-- CARNETS (10)
INSERT INTO Carnet(idSocio,fechaEmision) VALUES
(1,CURDATE()),(2,CURDATE()),(3,CURDATE()),(4,CURDATE()),(5,CURDATE()),
(6,CURDATE()),(7,CURDATE()),(8,CURDATE()),(9,CURDATE()),(10,CURDATE());

-- CUOTAS (10)
INSERT INTO Cuota(idSocio,fechaPago,fechaVencimiento,importe,estado) VALUES
(1,'2026-06-01','2026-06-30',25000,'PAGADA'),
(2,'2026-06-01','2026-06-19',25000,'PAGADA'),
(3,'2026-06-01','2026-06-15',25000,'VENCIDA'),
(4,'2026-06-01','2026-06-30',25000,'PAGADA'),
(5,'2026-06-01','2026-06-19',25000,'PAGADA'),
(6,'2026-06-01','2026-06-10',25000,'VENCIDA'),
(7,'2026-06-01','2026-06-30',25000,'PAGADA'),
(8,'2026-06-01','2026-06-30',25000,'PAGADA'),
(9,'2026-06-01','2026-06-19',25000,'PAGADA'),
(10,'2026-06-01','2026-06-30',25000,'PAGADA');

-- INSCRIPCIONES (10)
INSERT INTO Inscripcion(idSocio,idActividad,fecha) VALUES
(1,1,CURDATE()),(2,2,CURDATE()),(3,3,CURDATE()),(4,4,CURDATE()),
(5,5,CURDATE()),(6,6,CURDATE()),(7,7,CURDATE()),(8,8,CURDATE()),
(9,9,CURDATE()),(10,10,CURDATE());

-- ASISTENCIA PROFESORES (10)
INSERT INTO AsistenciaProfesor(idProfesor,fecha,horaIngreso) VALUES
(1,CURDATE(),'08:00:00'),
(2,CURDATE(),'08:05:00'),
(3,CURDATE(),'08:10:00'),
(4,CURDATE(),'08:15:00'),
(5,CURDATE(),'08:20:00'),
(6,CURDATE(),'08:25:00'),
(7,CURDATE(),'08:30:00'),
(8,CURDATE(),'08:35:00'),
(9,CURDATE(),'08:40:00'),
(10,CURDATE(),'08:45:00');

-- RUTINAS (10)
INSERT INTO Rutina(idSocio,idProfesor,descripcion) VALUES
(1,1,'Rutina inicial'),
(2,2,'Rutina cardio'),
(3,3,'Rutina yoga'),
(4,4,'Rutina pilates'),
(5,5,'Rutina crossfit'),
(6,6,'Rutina natación'),
(7,7,'Rutina funcional'),
(8,8,'Rutina zumba'),
(9,9,'Rutina boxeo'),
(10,10,'Rutina aeróbica');

-- =====================================
-- PROCEDIMIENTOS ALMACENADOS
-- =====================================

DELIMITER $$

CREATE PROCEDURE ListarSocios()
BEGIN
    SELECT * FROM Socio;
END $$

CREATE PROCEDURE ListarNoSocios()
BEGIN
    SELECT * FROM NoSocio;
END $$

CREATE PROCEDURE ListarActividades()
BEGIN
    SELECT a.nombre, a.horario,
           p.nombre AS Profesor
    FROM Actividad a
    INNER JOIN Profesor p ON a.idProfesor=p.id;
END $$

CREATE PROCEDURE CuotasVencenHoy()
BEGIN
    SELECT s.id,s.nombre,s.apellido,c.fechaVencimiento
    FROM Socio s
    INNER JOIN Cuota c ON s.id=c.idSocio
    WHERE c.fechaVencimiento = CURDATE();
END $$

CREATE PROCEDURE SociosConCuotaVencida()
BEGIN
    SELECT s.id,s.nombre,s.apellido,c.fechaVencimiento
    FROM Socio s
    INNER JOIN Cuota c ON s.id=c.idSocio
    WHERE c.fechaVencimiento < CURDATE();
END $$

CREATE PROCEDURE InscripcionesPorActividad()
BEGIN
    SELECT a.nombre,
           COUNT(i.id) AS CantidadInscriptos
    FROM Actividad a
    LEFT JOIN Inscripcion i
        ON a.id=i.idActividad
    GROUP BY a.nombre;
END $$

DELIMITER ;


