-- Baseline migration for data-warehouse-service.
-- Intentionally creates no tables: each data group (medical-care,
-- birth-certificates-01, ...) arrives in its own migration. golang-migrate
-- records this version in schema_migrations so later migrations start from 000002.
SELECT 1;
