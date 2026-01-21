CREATE TABLE Role
(
	roleId int PRIMARY KEY,
	roleName varchar(10) UNIQUE NOT NULL
)

CREATE TABLE Specialization
(
	specializationId INT PRIMARY KEY,
	specializationName VARCHAR(40) UNIQUE NOT NULL
)

CREATE TABLE WeekDays
(
	dayId INT PRIMARY KEY,
	dayNames VARCHAR(15) UNIQUE NOT NULL
)

CREATE TABLE EmployeeProfile 
(
	employeeId INT PRIMARY KEY,
	firstName VARCHAR(30),
	lastName VARCHAR(30),
	gender VARCHAR(15),
	dob DATE,
	phoneNumber Varchar(10),
	emailId VARCHAR(25),
	experience VARCHAR(50),
	username VARCHAR(30),
	password VARCHAR(60),
	roleId int
			FOREIGN KEY REFERENCES Role(roleId)

)

CREATE TABLE Doctors
(
	doctorId INT PRIMARY KEY,
	fees DECIMAL(6,2),
	employeeId INT
				FOREIGN KEY REFERENCES EmployeeProfile(employeeId),
	specializationId INT
						FOREIGN KEY REFERENCES Specialization(specializationId)
)

CREATE TABLE DotorsWorkingHours 
(
	doctorWorkingHoursId INT PRIMARY KEY,
	doctorId INT
				FOREIGN KEY REFERENCES Doctors(doctorId),
	dayId INT
			FOREIGN KEY REFERENCES WeekDays(dayId),
	startTime VARCHAR(50),
	endTime VARCHAR(50),
	isAvailable DATE,
	createdAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	updatedAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
)

CREATE TABLE Patients
(
	patientId INT PRIMARY KEY IDENTITY(1,1),
	name VARCHAR(70),
	dob DATE,
	gender VARCHAR(10),
	contact VARCHAR(10),
	address VARCHAR(150),
	createdAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	updatedAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	employeeId INT
				FOREIGN KEY REFERENCES EmployeeProfile(employeeId)
)

CREATE TABLE Appointment
(
	appointmentId INT PRIMARY KEY IDENTITY(1,1),
	allocated_at DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	doctorId INT
				FOREIGN KEY REFERENCES Doctors(doctorId),
	patientId INT 
				FOREIGN KEY REFERENCES Patients(patientId),
	patientCheckup BIT,
	token VARCHAR(12),
	allocatedTimeDate DATETIME2(0) NOT NULL
)

CREATE TABLE PatientBill
(
	patientBillId INT PRIMARY KEY IDENTITY(1,1),
	billAmount DECIMAL(8,2),
	createdAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	appointmentId INT
					FOREIGN KEY REFERENCES Appointment(appointmentId),
	billStatus VARCHAR(10)
)

CREATE TABLE Prescription
(
	prescriptionId INT PRIMARY KEY IDENTITY(1,1),
	symptoms VARCHAR(100),
	diagnosis VARCHAR(100),
	advice VARCHAR(80),
	patientNotes VARCHAR(100),
	followUpDate DATETIME2(0),
	createdAt  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
	appointmentId INT
					FOREIGN KEY REFERENCES Appointment(appointmentId),
	doctorId INT
				FOREIGN KEY REFERENCES Doctors(doctorId),
	medicines VARCHAR(100),
	labTests VARCHAR(100)
)


CREATE TABLE Medicines
(
    medicineId INT PRIMARY KEY IDENTITY(1,1),
    medicineName VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(100)
);

CREATE TABLE LabTests
(
    labTestId INT PRIMARY KEY IDENTITY(1,1),
    labTestName VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(100)
);

ALTER TABLE Prescription
DROP COLUMN medicines

ALTER TABLE Prescription
DROP COLUMN labTests

CREATE TABLE PrescriptionMedicines
(
    prescriptionMedicineId INT PRIMARY KEY IDENTITY(1,1),

    prescriptionId INT
        FOREIGN KEY REFERENCES Prescription(prescriptionId),

    medicineId INT
        FOREIGN KEY REFERENCES Medicines(medicineId),

    dosage VARCHAR(30),          
    frequency VARCHAR(30),     
    duration VARCHAR(30),        
    instructions VARCHAR(100)   
);


CREATE TABLE PrescriptionLabTests
(
    prescriptionLabTestId INT PRIMARY KEY IDENTITY(1,1),

    prescriptionId INT
        FOREIGN KEY REFERENCES Prescription(prescriptionId),

    labTestId INT
        FOREIGN KEY REFERENCES LabTests(labTestId),

    instructions VARCHAR(100)   
);


EXEC sp_help Appointment;

ALTER TABLE Appointment ADD allocatedTimeUpTo DATETIME2(0) NOT NULL;
ALTER TABLE DotorsWorkingHours ADD DATE DATETIME2(0) NOT NULL;

EXEC sp_help DotorsWorkingHours

ALTER TABLE DotorsWorkingHours DROP COLUMN DATE;

ALTER TABLE DotorsWorkingHours
ALTER COLUMN startTime TIME(0);

ALTER TABLE DotorsWorkingHours
ALTER COLUMN endTime TIME(0);

ALTER TABLE DotorsWorkingHours
ADD isAvailableBit BIT NOT NULL DEFAULT 1;

UPDATE DotorsWorkingHours
SET isAvailableBit = 1;

ALTER TABLE DotorsWorkingHours
DROP COLUMN isAvailable;

EXEC sp_rename 
    'DotorsWorkingHours.isAvailableBit', 
    'isAvailable', 
    'COLUMN';

EXEC sp_help DotorsWorkingHours;

ALTER TABLE Patients ALTER COLUMN contact VARCHAR(20);







