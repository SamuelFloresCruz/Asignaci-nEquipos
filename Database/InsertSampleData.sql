-- Insertar datos de ejemplo para Teams
INSERT INTO Teams (Name, Coach, City)
VALUES
('Leones Dorados', 'Marcos Pérez', 'Ciudad Central'),
('Toros del Norte', 'Ana López', 'San Pedro'),
('Tigres Azules', 'Raúl Mendoza', 'Santa Rosa');
GO

-- Insertar datos de ejemplo para Players
INSERT INTO Players (FirstName, LastName, Position, TeamId)
VALUES
('Carlos', 'González', 'Delantero', 1),
('Miguel', 'Hernández', 'Defensa', 1),
('Lucía', 'Ramírez', 'Mediocampista', 1),
('Sofía', 'Martínez', 'Portera', 2),
('Diego', 'Reyes', 'Defensa', 2),
('Mateo', 'Vargas', 'Mediocampista', 2),
('Elena', 'Sánchez', 'Delantera', 3),
('Jorge', 'Torres', 'Defensa', 3),
('Valeria', 'Ortega', 'Mediocampista', 3);
GO

PRINT 'Se insertaron datos de ejemplo en Teams y Players.';
