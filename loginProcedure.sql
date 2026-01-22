--Login Stored Procedure 
CREATE PROCEDURE sp_login
(
    @username VARCHAR(30),
    @password VARCHAR(60),

    @outEmployeeId INT OUTPUT,
    @outDoctorId INT OUTPUT,
    @outRoleId INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Initialize outputs
    SET @outEmployeeId = NULL;
    SET @outDoctorId = NULL;
    SET @outRoleId = NULL;

    -- Step 1: Validate login
    SELECT 
        @outEmployeeId = employeeId,
        @outRoleId = roleId
    FROM EmployeeProfile
    WHERE username = @username
      AND password = @password;

    -- Login failed
    IF @outEmployeeId IS NULL
        RETURN -1;

    -- Step 2: If Doctor, fetch doctorId
    IF @outRoleId = 2   -- doctor
    BEGIN
        SELECT 
            @outDoctorId = doctorId
        FROM Doctors
        WHERE employeeId = @outEmployeeId;
    END

    RETURN 1; -- success
END;

    SELECT * FROM EmployeeProfile

DECLARE 
    @employeeId INT,
    @doctorId INT,
    @roleId INT,
    @returnValue INT;

EXEC @returnValue = sp_login
    @username = 'dr_arun',
    @password = 'arun@123',
    @outEmployeeId = @employeeId OUTPUT,
    @outDoctorId = @doctorId OUTPUT,
    @outRoleId = @roleId OUTPUT;

SELECT 
    @returnValue AS ReturnValue,
    @employeeId AS EmployeeId,
    @doctorId AS DoctorId,
    @roleId AS RoleId;

SELECT * FROM PatientBill