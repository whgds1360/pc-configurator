-- Run in the existing database. Expect seven component keys with RESTRICT or NO ACTION.
-- For a legacy key that allows deletes, stop writes and run add_restrict first.
-- Only after it succeeds, run drop_old. Then run this query again.
SELECT k.COLUMN_NAME, k.REFERENCED_TABLE_NAME, k.CONSTRAINT_NAME, r.DELETE_RULE,
       CASE WHEN r.DELETE_RULE NOT IN ('RESTRICT', 'NO ACTION') THEN CONCAT(
           'ALTER TABLE configs ADD CONSTRAINT fk_configs_restrict_', k.COLUMN_NAME,
           ' FOREIGN KEY (', k.COLUMN_NAME, ') REFERENCES ', k.REFERENCED_TABLE_NAME,
           ' (id) ON DELETE RESTRICT ON UPDATE ', r.UPDATE_RULE, ';'
       ) END AS add_restrict,
       CASE WHEN r.DELETE_RULE NOT IN ('RESTRICT', 'NO ACTION') THEN CONCAT(
           'ALTER TABLE configs DROP FOREIGN KEY `', REPLACE(k.CONSTRAINT_NAME, '`', '``'), '`;'
       ) END AS drop_old
FROM information_schema.KEY_COLUMN_USAGE AS k
JOIN information_schema.REFERENTIAL_CONSTRAINTS AS r
    ON r.CONSTRAINT_SCHEMA = k.CONSTRAINT_SCHEMA
    AND r.TABLE_NAME = k.TABLE_NAME AND r.CONSTRAINT_NAME = k.CONSTRAINT_NAME
WHERE k.TABLE_SCHEMA = DATABASE() AND k.TABLE_NAME = 'configs'
  AND k.REFERENCED_TABLE_SCHEMA = DATABASE() AND k.REFERENCED_COLUMN_NAME = 'id'
  AND (k.COLUMN_NAME, k.REFERENCED_TABLE_NAME) IN (
      ('cpu_id', 'cpus'), ('gpu_id', 'gpus'), ('motherboard_id', 'motherboards'),
      ('power_unit_id', 'power_units'), ('ram_id', 'rams'), ('pc_case_id', 'pc_cases'),
      ('cooler_id', 'coolers'))
ORDER BY k.COLUMN_NAME;
