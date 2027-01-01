/* WARNING: Script requires that SQLITE_DBCONFIG_DEFENSIVE be disabled */
PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE bed (id INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT NOT NULL UNIQUE, [soil type] VARCHAR(20) DEFAULT 'loam; clay', `sun hours` REAL CHECK (`sun hours` >= 0), "key" TEXT, key2, big UNSIGNED BIG INT);
INSERT INTO bed VALUES(1,'North','loam; clay',NULL,'C:\',NULL,NULL);
INSERT INTO bed VALUES(2,'It''s south; "sunny"','loam; clay',NULL,unistr('two\u000alines'),NULL,NULL);
CREATE TABLE plant(
  id INTEGER PRIMARY KEY, -- it's the row's id
  bed_id INTEGER REFERENCES bed(id) ON DELETE SET NULL,
  latin TEXT COLLATE NOCASE NOT NULL,
  note TEXT DEFAULT 'it''s "new"', /* a comment; with ' */
  planted DATE DEFAULT (date('now')),
  UNIQUE (latin, bed_id) ON CONFLICT IGNORE
);
INSERT INTO plant VALUES(1,1,'Rosa; canina','it''s "new"','2027-01-01');
CREATE TABLE IF NOT EXISTS "plant label" (plant INTEGER NOT NULL PRIMARY KEY REFERENCES plant, text TEXT) WITHOUT ROWID;
CREATE TABLE watering (plant_id INTEGER NOT NULL, at TEXT NOT NULL, litres REAL, FOREIGN KEY(plant_id) REFERENCES plant(id) DEFERRABLE INITIALLY DEFERRED, PRIMARY KEY(plant_id, at)) STRICT;
PRAGMA writable_schema=ON;
INSERT INTO sqlite_schema(type,name,tbl_name,rootpage,sql)VALUES('table','plant_search','plant_search',0,'CREATE VIRTUAL TABLE plant_search USING fts5(latin, note, tokenize = ''porter'')');
CREATE TABLE IF NOT EXISTS 'plant_search_data'(id INTEGER PRIMARY KEY, block BLOB);
INSERT INTO plant_search_data VALUES(1,x'');
INSERT INTO plant_search_data VALUES(10,x'00000000000000');
CREATE TABLE IF NOT EXISTS 'plant_search_idx'(segid, term, pgno, PRIMARY KEY(segid, term)) WITHOUT ROWID;
CREATE TABLE IF NOT EXISTS 'plant_search_content'(id INTEGER PRIMARY KEY, c0, c1);
CREATE TABLE IF NOT EXISTS 'plant_search_docsize'(id INTEGER PRIMARY KEY, sz BLOB);
CREATE TABLE IF NOT EXISTS 'plant_search_config'(k PRIMARY KEY, v) WITHOUT ROWID;
INSERT INTO plant_search_config VALUES('version',4);
CREATE TABLE gauge (bed_id INTEGER REFERENCES bed (id), litres NUMERIC(4, 1));
CREATE TABLE IF NOT EXISTS sqlite_sequence(name,seq);
DELETE FROM sqlite_sequence;
INSERT INTO sqlite_sequence VALUES('bed',2);
CREATE VIEW thirsty AS SELECT id FROM plant WHERE id NOT IN (SELECT plant_id FROM watering);
CREATE TRIGGER plant_gone AFTER DELETE ON plant BEGIN
  DELETE FROM watering WHERE plant_id = old.id;
  UPDATE bed SET name = CASE WHEN old.id > 1 THEN name ELSE 'CREATE TABLE fake (id);' END WHERE id = old.bed_id;
END;
CREATE UNIQUE INDEX one_gauge ON gauge (bed_id);
CREATE UNIQUE INDEX low_name ON bed (lower(name));
PRAGMA writable_schema=OFF;
COMMIT;
