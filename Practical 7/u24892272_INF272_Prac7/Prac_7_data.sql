CREATE DATABASE Practical_7_Db;
GO

USE Practical_7_Db;
GO

CREATE TABLE Student (
    Student_Id      INT IDENTITY(1,1) PRIMARY KEY,
    [Name]            NVARCHAR(50)  NOT NULL,
    Surname         NVARCHAR(50)  NOT NULL,
    Email           NVARCHAR(100) NOT NULL,
    DateOfBirth     DATE          NOT NULL
);

CREATE TABLE Grade (
    Student_Id      INT PRIMARY KEY,
    Average_Grade           DECIMAL(5,2) NOT NULL,
    CONSTRAINT FK_Grade_Student FOREIGN KEY (Student_Id)
        REFERENCES Student(Student_Id)
);


INSERT INTO Student (Name, Surname, Email, DateOfBirth) VALUES
    ('John', 'Doe', 'John.doe@example.com', '2002-03-14'),
    ('John', 'Cena', 'John.Cena@example.com', '2001-11-02'),
    ('Peter', 'Parker', 'peter.parker@example.com', '2003-06-21'),
    ('Jean', 'Grey', 'jean.grey@example.com', '2002-09-09'),
    ('Paul', 'Pogba', 'paul.pogba@example.com', '2001-01-27');

INSERT INTO Grade (Student_Id, Average_Grade) VALUES
    (1, 68.50),
    (2, 91.25),
    (3, 54.00),
    (4, 77.80),
    (5, 63.40);