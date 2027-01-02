CREATE TABLE author (
  id    serial PRIMARY KEY,
  name  text NOT NULL
);

CREATE TABLE book (
  isbn       char(13) PRIMARY KEY,
  title      text NOT NULL,
  author_id  int NOT NULL REFERENCES author (id),
  editor_id  int REFERENCES author (id)
);

CREATE TABLE member (
  id         serial PRIMARY KEY,
  email      text NOT NULL UNIQUE,
  joined     date NOT NULL DEFAULT current_date,
  sponsor_id int REFERENCES member (id)
);

-- A member has one card at most, because the foreign key is unique.
CREATE TABLE card (
  number     char(8) PRIMARY KEY,
  member_id  int NOT NULL UNIQUE REFERENCES member (id)
);

CREATE TABLE loan (
  isbn       char(13) REFERENCES book (isbn),
  member_id  int REFERENCES member (id),
  lent_on    date,
  returned   date,
  PRIMARY KEY (isbn, member_id, lent_on)
);

COMMENT ON COLUMN book.editor_id IS 'Who prepared this edition';
COMMENT ON COLUMN loan.returned IS 'Empty while the book is out';
