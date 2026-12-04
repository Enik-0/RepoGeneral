CREATE DATABASE IF NOT EXISTS escuela
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_general_ci;

USE escuela;

CREATE TABLE IF NOT EXISTS alumnos
(
    legajo   INT(11)     NOT NULL AUTO_INCREMENT,
    nombre   VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    nota     FLOAT       NOT NULL,
    PRIMARY KEY (legajo)
)
ENGINE = InnoDB
DEFAULT CHARSET = utf8mb4
COLLATE = utf8mb4_general_ci;
