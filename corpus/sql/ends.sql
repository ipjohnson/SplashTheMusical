-- A foreign key for each pair of ends a line can have, over two schemas.
CREATE SCHEMA crew;
CREATE TABLE ship (
  name text,
  port text,
  flag text NOT NULL,
  sister text REFERENCES ship (name),
  PRIMARY KEY (name)
);
CREATE TABLE crew.sailor (id int PRIMARY KEY, name text NOT NULL);

-- A table of two foreign keys that are its whole primary key stays a table.
CREATE TABLE crew.berth (
  ship text REFERENCES public.ship,
  sailor int REFERENCES crew.sailor,
  PRIMARY KEY (ship, sailor)
);

-- A key of two columns, the whole of one foreign key.
CREATE TABLE cabin (
  ship text NOT NULL REFERENCES ship,
  deck int NOT NULL,
  ship_code text NOT NULL,
  ship_year int,
  UNIQUE (ship, deck),
  UNIQUE (ship_code, ship_year),
  FOREIGN KEY (ship_code, ship_year) REFERENCES register (code, year)
);
CREATE TABLE crew.ticket (
  ship text NOT NULL,
  deck int NOT NULL,
  sailor int NOT NULL UNIQUE,
  CONSTRAINT in_cabin FOREIGN KEY (ship, deck) REFERENCES public.cabin (ship, deck),
  CONSTRAINT of_sailor FOREIGN KEY (sailor) REFERENCES crew.sailor (id)
);

-- The file creates no table register and no table harbour.master.
CREATE TABLE log (id int PRIMARY KEY, port int NOT NULL REFERENCES harbour.master, entry int REFERENCES REGISTER (id));
