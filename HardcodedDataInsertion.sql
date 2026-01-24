INSERT INTO ROLE (roleId,roleName) VALUES (1,'receptionist');
INSERT INTO ROLE (roleId,roleName) VALUES (2,'doctor');

select * from Role;

INSERT INTO Specialization(specializationId,specializationName) VALUES (1,'Pediatrics');
INSERT INTO Specialization(specializationId,specializationName) VALUES (2,'Cardiology');
INSERT INTO Specialization(specializationId,specializationName) VALUES (3,'Dermatology');
INSERT INTO Specialization(specializationId,specializationName) VALUES (4,'Neurology');
INSERT INTO Specialization(specializationId,specializationName) VALUES (5,'Orthopedics');

SELECT * FROM Specialization

INSERT INTO WeekDays (dayId,dayNames)
VALUES(1,'Monday'),
(2,'Tuesday'),
(3,'Wednesday'),
(4,'Thursday'),
(5,'Friday'),
(6,'Saturday'),
(7,'Sunday')

SELECT * FROM WeekDays

EXEC sp_help EmployeeProfile

INSERT INTO EmployeeProfile
(employeeId, firstName, lastName, gender, dob, phoneNumber, emailId, experience, username, password, roleId)
VALUES
(101, 'Anu', 'Raj', 'Female', '1998-05-12', '9876543210', 'anu.raj@gmail.com', '2 years', 'anurecep', 'anu@123', 1),
(102, 'Rahul', 'S', 'Male', '1996-11-20', '9123456789', 'rahul.menon@gmail.com', '3 years', 'rahulrecep', 'rahul@123', 1);


INSERT INTO EmployeeProfile
(employeeId, firstName, lastName, gender, dob, phoneNumber, emailId, experience, username, password, roleId)
VALUES
(201, 'Arun', 'Kumar', 'Male', '1985-03-15', '9000011111', 'arun.kumar@gmail.com', '10 years', 'dr_arun', 'arun@123', 2),
(202, 'Neha', 'Gupta', 'Female', '1988-07-10', '9000022222', 'neha.gupta@gmail.com', '8 years', 'dr_neha', 'neha@123', 2),
(203, 'Ravi', 'Sharma', 'Male', '1982-01-25', '9000033333', 'ravi.sharma@gmail.com', '12 years', 'dr_ravi', 'ravi@123', 2),
(204, 'Pooja', 'Mehta', 'Female', '1990-09-05', '9000044444', 'pooja.mehta@gmail.com', '6 years', 'dr_pooja', 'pooja@123', 2),
(205, 'Amit', 'Singh', 'Male', '1984-12-18', '9000055555', 'amit.singh@gmail.com', '11 years', 'dr_amit', 'amit@123', 2);

SELECT * FROM EmployeeProfile

INSERT INTO Doctors (doctorId,fees,employeeId,specializationId)
VALUES 
(1,500,201,1),
(2,300,202,2),
(3,800,203,3),
(4,700,204,4),
(5,750,205,5)

select * from Doctors

EXEC SP_HELP DoctorsWorkingHours;

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(11, 1,1,'10:00','16:00',1),
(12, 2,1,'9:00','16:00',1),
(13, 3,1,'11:00','18:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(14, 4,2,'8:00','16:00',1),
(15, 5,2,'9:00','17:00',1),
(16, 1,2,'10:00','18:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(17, 2,3,'10:00','16:00',1),
(18, 3,3,'11:00','17:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(19, 4,4,'9:00','16:00',1),
(20, 5,4,'10:00','17:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(21, 1,5,'8:00','16:00',1),
(22, 2,5,'9:00','17:00',1),
(23, 3,5,'10:00','18:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(24, 4,6,'11:00','18:00',1),
(25, 5,6,'12:00','23:00',1)

INSERT INTO DoctorsWorkingHours
(doctorWorkingHoursId,doctorId,dayId,startTime,endTime,isAvailable)
values
(26, 5,7,'7:00','20:00',1),
(27, 1,7,'8:00','21:00',1),
(28, 3,7,'12:00','23:00',1)


select * from DoctorsWorkingHours

INSERT INTO Medicines (medicineName, description)
VALUES
('Paracetamol', 'Pain reliever and fever reducer'),
('Amoxicillin', 'Antibiotic for bacterial infections'),
('Ibuprofen', 'Anti-inflammatory painkiller'),
('Cetirizine', 'Allergy relief medicine'),
('Pantoprazole', 'Reduces stomach acid'),
('Metformin', 'Controls blood sugar levels');

INSERT INTO LabTests (labTestName, description)
VALUES
('Complete Blood Count', 'Measures blood components'),
('Blood Sugar Test', 'Checks glucose level'),
('Lipid Profile', 'Measures cholesterol levels'),
('Urine Routine Test', 'General urine examination');

select * from Medicines

select * from LabTests









