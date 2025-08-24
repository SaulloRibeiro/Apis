CREATE DATABASE EstudoApiClientes;
USE EstudoApiClientes;

CREATE TABLE Clientes(
id_cliente INT PRIMARY KEY IDENTITY(1,1),
nome_cliente VARCHAR(150) NOT NULL,
cpf_cliente CHAR(11) UNIQUE NOT NULL,
idade_cliente INT
);

SELECT * FROM Clientes;
