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

