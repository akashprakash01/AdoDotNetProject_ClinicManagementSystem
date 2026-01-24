---PROCEDURE TO CHECK THE AVAILABLE DOCTORS

CREATE PROCEDURE sp_AvailableDoctors
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.doctorId,
        CONCAT(e.firstName, ' ', e.lastName) AS doctorName,
        dwh.startTime,
        dwh.endTime
    FROM DoctorsWorkingHours dwh
    INNER JOIN Doctors d
        ON dwh.doctorId = d.doctorId
    INNER JOIN EmployeeProfile e
        ON d.employeeId = e.employeeId
    INNER JOIN WeekDays w
        ON dwh.dayId = w.dayId
    WHERE 
        w.dayNames = DATENAME(WEEKDAY, GETDATE())
        AND dwh.isAvailable = 1;
END;

EXEC sp_AvailableDoctors @dayOffset = 0;




----PROCEDURE TO CHECK THE AVAILABLE BOOKING SLOT

CREATE PROCEDURE sp_DoctorSlotStatusToday
(
    @doctorId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @totalSlots INT = 30,
        @bookedSlots INT = 0,
        @remainingSlots INT = 0,
        @doctorName VARCHAR(100),
        @isWorkingToday BIT = 0;

    -- Get doctor name
    SELECT 
        @doctorName = CONCAT(e.firstName, ' ', e.lastName)
    FROM Doctors d
    INNER JOIN EmployeeProfile e
        ON d.employeeId = e.employeeId
    WHERE d.doctorId = @doctorId;

    -- Check if doctor works today
    SELECT 
        @isWorkingToday = 1
    FROM DoctorsWorkingHours dwh
    INNER JOIN WeekDays w
        ON dwh.dayId = w.dayId
    WHERE dwh.doctorId = @doctorId
      AND w.dayNames = DATENAME(WEEKDAY, GETDATE())
      AND dwh.isAvailable = 1;

    -- If doctor is NOT working today
    IF @isWorkingToday = 0
    BEGIN
        SELECT
            @doctorId AS doctorId,
            @doctorName AS doctorName,
            0 AS totalSlotsPerDay,
            0 AS bookedSlots,
            0 AS remainingSlots,
            'Doctor is not available today' AS statusMessage;

        -- Empty booked slots result
        SELECT 
            CAST(NULL AS DATETIME2) AS slotStartTime,
            CAST(NULL AS DATETIME2) AS slotEndTime
        WHERE 1 = 0;

        RETURN;
    END

    -- Count booked slots for today
    SELECT 
        @bookedSlots = COUNT(*)
    FROM Appointment
    WHERE doctorId = @doctorId
      AND CAST(allocatedTimeDate AS DATE) = CAST(GETDATE() AS DATE);

    SET @remainingSlots = @totalSlots - @bookedSlots;

    /* =======================
       RESULT SET 1 : SUMMARY
       ======================= */
    SELECT
        @doctorId AS doctorId,
        @doctorName AS doctorName,
        @totalSlots AS totalSlotsPerDay,
        @bookedSlots AS bookedSlots,
        @remainingSlots AS remainingSlots,
        'Doctor is available today' AS statusMessage;

    /* ==================================
       RESULT SET 2 : BOOKED TIME SLOTS
       ================================== */
    SELECT
        allocatedTimeDate AS slotStartTime,
        allocatedTimeUpTo AS slotEndTime
    FROM Appointment
    WHERE doctorId = @doctorId
      AND CAST(allocatedTimeDate AS DATE) = CAST(GETDATE() AS DATE)
    ORDER BY allocatedTimeDate;
END;

EXEC sp_DoctorSlotStatusToday @doctorId =22;


--Adding patients by receptionist

CREATE PROCEDURE sp_AddPatient
(
    @name VARCHAR(70),
    @dob DATE,
    @gender VARCHAR(10),
    @contact VARCHAR(20),
    @address VARCHAR(150),
    @employeeId INT,          -- receptionist who added the patient
    @outPatientId INT OUTPUT  -- return generated patientId
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Patients
    (
        name,
        dob,
        gender,
        contact,
        address,
        employeeId
    )
    VALUES
    (
        @name,
        @dob,
        @gender,
        @contact,
        @address,
        @employeeId
    );

    -- Return the newly created patientId
    SET @outPatientId = SCOPE_IDENTITY();
END;

--tessting--
DECLARE @newPatientId INT;

EXEC sp_AddPatient
    @name = 'Ramesh Kumar',
    @dob = '1995-08-15',
    @gender = 'Male',
    @contact = '+919876543210',
    @address = 'Kottayam, Kerala',
    @employeeId = 101,     -- receptionist
    @outPatientId = @newPatientId OUTPUT;

SELECT @newPatientId AS NewPatientId;

SELECT * from Patients

CREATE PROCEDURE sp_UpdatePatient
(
    @patientId INT,
    @name VARCHAR(70),
    @dob DATE,
    @gender VARCHAR(10),
    @contact VARCHAR(20),
    @address VARCHAR(150),
    @employeeId INT,        -- receptionist who updates
    @rowsAffected INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Patients
    SET
        name = @name,
        dob = @dob,
        gender = @gender,
        contact = @contact,
        address = @address,
        employeeId = @employeeId,
        updatedAt = SYSDATETIME()
    WHERE patientId = @patientId;

    SET @rowsAffected = @@ROWCOUNT;
END;


--testing
DECLARE @rows INT;

EXEC sp_UpdatePatient
    @patientId = 1,
    @name = 'Ramesh Kumar',
    @dob = '1995-08-15',
    @gender = 'Male',
    @contact = '+919999888877',
    @address = 'Ernakulam, Kerala',
    @employeeId = 101,
    @rowsAffected = @rows OUTPUT;

SELECT @rows AS RowsUpdated;
