----search patient by contant and name

CREATE PROCEDURE sp_SearchPatient
(
    @contact VARCHAR(20) = NULL,
    @name VARCHAR(70) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        patientId,
        name,
        dob,
        gender,
        contact,
        address,
        createdAt,
        updatedAt
    FROM Patients
    WHERE
        (
            @contact IS NULL 
            OR contact = @contact
        )
        AND
        (
            @name IS NULL 
            OR name LIKE '%' + @name + '%'
        )
    ORDER BY name;
END;

select * from Patients
EXEC sp_SearchPatient 
    @name = 'Ramrgbesh';


exec sp_help PrescriptionMedicines




CREATE PROCEDURE sp_AddAppointment
(
    @doctorId INT,
    @patientId INT,
    @allocatedTimeDate DATETIME2(0),
    @allocatedTimeUpTo DATETIME2(0),

    -- OUTPUT parameters
    @outToken VARCHAR(12) OUTPUT,
    @outAllocatedTimeDate DATETIME2(0) OUTPUT,
    @outAllocatedTimeUpTo DATETIME2(0) OUTPUT,
    @outStatusMessage VARCHAR(100) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @tokenNumber INT,
        @token VARCHAR(12),
        @isSlotTaken BIT = 0;

    /* ==========================================
       1. Check if the slot is already booked
       ========================================== */
    IF EXISTS
    (
        SELECT 1
        FROM Appointment
        WHERE doctorId = @doctorId
          AND CAST(allocatedTimeDate AS DATE) = CAST(@allocatedTimeDate AS DATE)
          AND
          (
              @allocatedTimeDate < allocatedTimeUpTo
              AND @allocatedTimeUpTo > allocatedTimeDate
          )
    )
    BEGIN
        SET @outStatusMessage = 'Selected time slot is already booked';
        SET @outToken = NULL;
        SET @outAllocatedTimeDate = NULL;
        SET @outAllocatedTimeUpTo = NULL;
        RETURN;
    END

    /* ==========================================
       2. Generate token (per doctor/day)
       ========================================== */
    SELECT 
        @tokenNumber = COUNT(*) + 1
    FROM Appointment
    WHERE doctorId = @doctorId
      AND CAST(allocatedTimeDate AS DATE) = CAST(@allocatedTimeDate AS DATE);

    SET @token = CONCAT('D', @doctorId, '-', @tokenNumber);

    /* ==========================================
       3. Insert appointment
       ========================================== */
    INSERT INTO Appointment
    (
        allocated_at,
        doctorId,
        patientId,
        patientCheckup,
        token,
        allocatedTimeDate,
        allocatedTimeUpTo
    )
    VALUES
    (
        SYSDATETIME(),
        @doctorId,
        @patientId,
        1,                  -- default patientCheckup
        @token,
        @allocatedTimeDate,
        @allocatedTimeUpTo
    );

    /* ==========================================
       4. OUTPUT values
       ========================================== */
    SET @outToken = @token;
    SET @outAllocatedTimeDate = @allocatedTimeDate;
    SET @outAllocatedTimeUpTo = @allocatedTimeUpTo;
    SET @outStatusMessage = 'Appointment booked successfully';
END;


----appoinment testing

select * from Appointment

DECLARE 
    @token VARCHAR(12),
    @fromTime DATETIME2,
    @toTime DATETIME2,
    @status VARCHAR(100);

EXEC sp_AddAppointment
    @doctorId = 5,
    @patientId = 1,
    @allocatedTimeDate = '2026-01-25 06:10',
    @allocatedTimeUpTo = '2026-01-25 06:30',
    @outToken = @token OUTPUT,
    @outAllocatedTimeDate = @fromTime OUTPUT,
    @outAllocatedTimeUpTo = @toTime OUTPUT,
    @outStatusMessage = @status OUTPUT;

SELECT
    @status AS StatusMessage,
    @token AS Token,
    @fromTime AS AllocatedFrom,
    @toTime AS AllocatedUpTo;


delete from Appointment where appointmentId=6

select * from DoctorsWorkingHours

