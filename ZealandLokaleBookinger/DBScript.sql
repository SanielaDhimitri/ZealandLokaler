DROP TABLE IF EXISTS Booking;
DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Room;
DROP TABLE IF EXISTS Role;
GO


CREATE TABLE Role (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL
);
GO

INSERT INTO Role (Name)
VALUES
('Admin'),
('Underviser'),
('Studerende');
GO


CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,

    FOREIGN KEY (RoleId) REFERENCES Role(Id)
);
GO


CREATE TABLE Room (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Number NVARCHAR(20) NOT NULL
);
GO


CREATE TABLE Booking (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    RoomId INT NOT NULL,
    Date DATETIME NOT NULL,

    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (RoomId) REFERENCES Room(Id)
);
GO


INSERT INTO Users (Name, Email, Password, RoleId)
VALUES
('Admin', 'admin@gmail.com', 'admin', 1),

('Underviser', 'underviser@zealand.dk', '1234', 2),

('Studerende', 'student@edu.zealand.dk', '1234', 3);
GO


INSERT INTO Room (Number)
VALUES
('A101'),
('B202'),
('C303');
GO


SELECT * FROM Role;
SELECT * FROM Users;
SELECT * FROM Room;
SELECT * FROM Booking;