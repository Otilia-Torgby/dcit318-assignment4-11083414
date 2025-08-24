-- Tables
CREATE TABLE Doctors (
  DoctorID INT PRIMARY KEY IDENTITY(1,1),
  FullName VARCHAR(100) NOT NULL,
  Specialty VARCHAR(100) NOT NULL,
  Availability BIT NOT NULL
);

CREATE TABLE Patients (
  PatientID INT PRIMARY KEY IDENTITY(1,1),
  FullName VARCHAR(100) NOT NULL,
  Email VARCHAR(100) NOT NULL
);

CREATE TABLE Appointments (
  AppointmentID INT PRIMARY KEY IDENTITY(1,1),
  DoctorID INT NOT NULL FOREIGN KEY REFERENCES Doctors(DoctorID),
  PatientID INT NOT NULL FOREIGN KEY REFERENCES Patients(PatientID),
  AppointmentDate DATETIME NOT NULL,
  Notes VARCHAR(200) NULL
);

-- Sample rows
INSERT INTO Doctors (FullName, Specialty, Availability) VALUES
('Dr. Ama Mensah', 'Cardiology', 1),
('Dr. Kojo Owusu', 'Dermatology', 1),
('Dr. Abena Serwaa', 'Pediatrics', 0);

INSERT INTO Patients (FullName, Email) VALUES
('Alice Smith', 'alice@example.com'),
('James Tetteh', 'james@example.com'),
('Abena Sekyi', 'abena@example.com');

SELECT * FROM Patients;