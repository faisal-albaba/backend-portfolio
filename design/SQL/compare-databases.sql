-- 1. Compare columns between MiniMyThings and OnMyWay
-- Shows columns present in one database and not the other (symmetric difference via two EXCEPT blocks)
SELECT
    N'MiniMyThings_Only' AS DiffSide,
    c.TABLE_SCHEMA,
    c.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.IS_NULLABLE,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.DATETIME_PRECISION
FROM MiniMyThings.INFORMATION_SCHEMA.COLUMNS AS c
EXCEPT
SELECT
    N'MiniMyThings_Only' AS DiffSide,
    c.TABLE_SCHEMA,
    c.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.IS_NULLABLE,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.DATETIME_PRECISION
FROM OnMyWay.INFORMATION_SCHEMA.COLUMNS AS c

UNION ALL

SELECT
    N'OnMyWay_Only' AS DiffSide,
    c.TABLE_SCHEMA,
    c.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.IS_NULLABLE,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.DATETIME_PRECISION
FROM OnMyWay.INFORMATION_SCHEMA.COLUMNS AS c
EXCEPT
SELECT
    N'OnMyWay_Only' AS DiffSide,
    c.TABLE_SCHEMA,
    c.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.IS_NULLABLE,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    c.DATETIME_PRECISION
FROM MiniMyThings.INFORMATION_SCHEMA.COLUMNS AS c

ORDER BY TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, DiffSide;
GO

-- 2. Compare foreign keys between MiniMyThings and OnMyWay
-- Uses each database's own sys.foreign_keys, sys.foreign_key_columns, sys.tables, and sys.columns
WITH MiniMyThings_FKs AS (
    SELECT
        OBJECT_SCHEMA_NAME(fk.parent_object_id, DB_ID(N'MiniMyThings')) AS ChildSchema,
        ct.name AS ChildTable,
        cc.name AS PointerColumn,
        OBJECT_SCHEMA_NAME(fk.referenced_object_id, DB_ID(N'MiniMyThings')) AS ParentSchema,
        pt.name AS ParentTable,
        fk.delete_referential_action_desc AS DeleteRule
    FROM MiniMyThings.sys.foreign_keys AS fk
    INNER JOIN MiniMyThings.sys.foreign_key_columns AS fkc
        ON fk.object_id = fkc.constraint_object_id
    INNER JOIN MiniMyThings.sys.tables AS ct
        ON fkc.parent_object_id = ct.object_id
    INNER JOIN MiniMyThings.sys.columns AS cc
        ON fkc.parent_object_id = cc.object_id
       AND fkc.parent_column_id = cc.column_id
    INNER JOIN MiniMyThings.sys.tables AS pt
        ON fkc.referenced_object_id = pt.object_id
),
OnMyWay_FKs AS (
    SELECT
        OBJECT_SCHEMA_NAME(fk.parent_object_id, DB_ID(N'OnMyWay')) AS ChildSchema,
        ct.name AS ChildTable,
        cc.name AS PointerColumn,
        OBJECT_SCHEMA_NAME(fk.referenced_object_id, DB_ID(N'OnMyWay')) AS ParentSchema,
        pt.name AS ParentTable,
        fk.delete_referential_action_desc AS DeleteRule
    FROM OnMyWay.sys.foreign_keys AS fk
    INNER JOIN OnMyWay.sys.foreign_key_columns AS fkc
        ON fk.object_id = fkc.constraint_object_id
    INNER JOIN OnMyWay.sys.tables AS ct
        ON fkc.parent_object_id = ct.object_id
    INNER JOIN OnMyWay.sys.columns AS cc
        ON fkc.parent_object_id = cc.object_id
       AND fkc.parent_column_id = cc.column_id
    INNER JOIN OnMyWay.sys.tables AS pt
        ON fkc.referenced_object_id = pt.object_id
)
SELECT
    N'MiniMyThings_Only' AS DiffSide,
    ChildSchema,
    ChildTable,
    PointerColumn,
    ParentSchema,
    ParentTable,
    DeleteRule
FROM MiniMyThings_FKs
EXCEPT
SELECT
    N'MiniMyThings_Only' AS DiffSide,
    ChildSchema,
    ChildTable,
    PointerColumn,
    ParentSchema,
    ParentTable,
    DeleteRule
FROM OnMyWay_FKs

UNION ALL

SELECT
    N'OnMyWay_Only' AS DiffSide,
    ChildSchema,
    ChildTable,
    PointerColumn,
    ParentSchema,
    ParentTable,
    DeleteRule
FROM OnMyWay_FKs
EXCEPT
SELECT
    N'OnMyWay_Only' AS DiffSide,
    ChildSchema,
    ChildTable,
    PointerColumn,
    ParentSchema,
    ParentTable,
    DeleteRule
FROM MiniMyThings_FKs

ORDER BY ChildSchema, ChildTable, PointerColumn, ParentTable, DiffSide;
GO