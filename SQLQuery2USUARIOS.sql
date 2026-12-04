
INSERT INTO Roles (Nombre) VALUES ('Administrador'); 
INSERT INTO Roles (Nombre) VALUES ('Agente');       
INSERT INTO Roles (Nombre) VALUES ('Cliente');      


INSERT INTO Usuarios (Nombre, Usuario, Clave, IdRol) 
VALUES 
('Mayra Jeronimo', 'Mayra1234', 'mayra2026*', 1),
('Thevenin Valenzuela', 'Thevenin1234', 'thevenin2026*', 2),
('Oswaldo Basurto', 'Oswaldo1234', 'oswaldo2026*', 3);


SELECT * FROM Roles;
SELECT * FROM Usuarios;
