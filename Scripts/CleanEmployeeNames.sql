/* ============================================================================
   CleanEmployeeNames.sql
   ---------------------------------------------------------------------------
   Problem
   -------
   Some employees were created/imported with a trailing CR/LF (sometimes a TAB)
   inside Employee.Name. Excel renders such a value on two lines and the row
   height doubles, which is what makes the exported sheet look broken.

   What this script does
   ---------------------
   1. Prints the rows that will change (with <CR> / <LF> / <TAB> markers).
   2. Replaces CR, LF and TAB with a single space.
   3. Collapses any repeated spaces created by step 2.
   4. Trims leading / trailing spaces.
   5. Verifies that no line break is left.

   Safe / idempotent: running it twice changes nothing.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

/* ---------- 1) Preview ---------------------------------------------------- */
SELECT
    Id,
    EmployeeCode,
    '[' + REPLACE(REPLACE(REPLACE(Name, CHAR(13), '<CR>'), CHAR(10), '<LF>'), CHAR(9), '<TAB>') + ']' AS NameBefore
FROM dbo.Employee
WHERE Name LIKE '%' + CHAR(10) + '%'
   OR Name LIKE '%' + CHAR(13) + '%'
   OR Name LIKE '%' + CHAR(9) + '%'
ORDER BY EmployeeCode;

/* ---------- 2) CR / LF / TAB -> space ------------------------------------- */
UPDATE dbo.Employee
SET Name = REPLACE(REPLACE(REPLACE(Name, CHAR(13), ' '), CHAR(10), ' '), CHAR(9), ' ')
WHERE Name LIKE '%' + CHAR(10) + '%'
   OR Name LIKE '%' + CHAR(13) + '%'
   OR Name LIKE '%' + CHAR(9) + '%';

/* ---------- 3) Collapse repeated spaces ----------------------------------- */
DECLARE @pass INT = 0;
WHILE @pass < 5
BEGIN
    UPDATE dbo.Employee
    SET Name = REPLACE(Name, '  ', ' ')
    WHERE Name LIKE '%  %';

    IF @@ROWCOUNT = 0 BREAK;
    SET @pass += 1;
END

/* ---------- 4) Trim ------------------------------------------------------- */
/* NB: "Name <> LTRIM(RTRIM(Name))" never matches because SQL Server's =
   comparison ignores trailing spaces — compare the byte lengths instead. */
UPDATE dbo.Employee
SET Name = LTRIM(RTRIM(Name))
WHERE DATALENGTH(Name) <> DATALENGTH(LTRIM(RTRIM(Name)));

COMMIT TRANSACTION;

/* ---------- 5) Verify ----------------------------------------------------- */
SELECT
    SUM(CASE WHEN Name LIKE '%' + CHAR(10) + '%'
               OR Name LIKE '%' + CHAR(13) + '%'
               OR Name LIKE '%' + CHAR(9)  + '%'
               OR Name LIKE '% ' OR Name LIKE ' %' THEN 1 ELSE 0 END) AS StillDirty,
    COUNT(*) AS TotalEmployees
FROM dbo.Employee;
