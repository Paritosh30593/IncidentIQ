/*
    Database permissions for the IncidentIQ managed identities.

    MANUAL SCRIPT: not applied by EF migrations or the CD pipeline.

    When:  after creating a database from scratch (before the first CD run),
           or after replacing either identity.
    Where: the application database (not master).
    Who:   the SQL server's Microsoft Entra admin.

    Safe to re-run.

    Identities (change the names below if they differ in your environment):
      pd-az-sql-migrate-westus-02     GitHub Actions, runs EF migrations
      pd-personal-projects-westus-02  Web API (Container App)

    Azure resource roles (for example SQL Security Manager for the pipeline's
    firewall rule) are separate and are not covered here.
    See docs/database-migrations.md.
*/

------------------------------------------------------------
-- 1. Migration identity: schema changes and seed data
------------------------------------------------------------
IF DATABASE_PRINCIPAL_ID('pd-az-sql-migrate-westus-02') IS NULL
    CREATE USER [pd-az-sql-migrate-westus-02] FROM EXTERNAL PROVIDER;

ALTER ROLE db_ddladmin   ADD MEMBER [pd-az-sql-migrate-westus-02];
ALTER ROLE db_datareader ADD MEMBER [pd-az-sql-migrate-westus-02];
ALTER ROLE db_datawriter ADD MEMBER [pd-az-sql-migrate-westus-02];

-- The schema must exist before it can be granted on.
-- The EF migration skips creating it when it is already there.
IF SCHEMA_ID('rbac') IS NULL
    EXEC('CREATE SCHEMA [rbac] AUTHORIZATION [dbo]');

-- CONTROL is needed to change system versioning on temporal tables.
-- Add a line here for every new schema.
GRANT CONTROL ON SCHEMA::[dbo]  TO [pd-az-sql-migrate-westus-02];
GRANT CONTROL ON SCHEMA::[rbac] TO [pd-az-sql-migrate-westus-02];

------------------------------------------------------------
-- 2. Web API identity: data access only
------------------------------------------------------------
IF DATABASE_PRINCIPAL_ID('pd-personal-projects-westus-02') IS NULL
    CREATE USER [pd-personal-projects-westus-02] FROM EXTERNAL PROVIDER;

ALTER ROLE db_datareader ADD MEMBER [pd-personal-projects-westus-02];
ALTER ROLE db_datawriter ADD MEMBER [pd-personal-projects-westus-02];
GRANT EXECUTE TO [pd-personal-projects-westus-02];

-- Only if the Web API identity was made db_owner earlier:
-- ALTER ROLE db_owner DROP MEMBER [pd-personal-projects-westus-02];

------------------------------------------------------------
-- 3. Verify: what both identities currently have
------------------------------------------------------------
SELECT u.name AS identity_name, r.name AS role_name
FROM sys.database_role_members m
JOIN sys.database_principals r ON r.principal_id = m.role_principal_id
JOIN sys.database_principals u ON u.principal_id = m.member_principal_id
WHERE u.name IN ('pd-az-sql-migrate-westus-02', 'pd-personal-projects-westus-02');

SELECT USER_NAME(grantee_principal_id) AS identity_name,
       class_desc,
       CASE WHEN class_desc = 'SCHEMA' THEN SCHEMA_NAME(major_id) END AS schema_name,
       permission_name,
       state_desc
FROM sys.database_permissions
WHERE USER_NAME(grantee_principal_id) IN ('pd-az-sql-migrate-westus-02', 'pd-personal-projects-westus-02');
