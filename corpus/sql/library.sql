--
-- PostgreSQL database dump
--

\restrict library

-- Dumped from database version 17.12 (Debian 17.12-1.pgdg13+1)
-- Dumped by pg_dump version 17.12 (Debian 17.12-1.pgdg13+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: library; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA library;


ALTER SCHEMA library OWNER TO postgres;

--
-- Name: genre; Type: TYPE; Schema: library; Owner: postgres
--

CREATE TYPE library.genre AS ENUM (
    'novel',
    'poems',
    'it''s other'
);


ALTER TYPE library.genre OWNER TO postgres;

--
-- Name: isbn; Type: DOMAIN; Schema: library; Owner: postgres
--

CREATE DOMAIN library.isbn AS text
	CONSTRAINT isbn_check CHECK ((VALUE ~ '^[0-9]{13}$'::text));


ALTER DOMAIN library.isbn OWNER TO postgres;

--
-- Name: clean(); Type: PROCEDURE; Schema: library; Owner: postgres
--

CREATE PROCEDURE library.clean()
    LANGUAGE sql
    AS $$DELETE FROM library.search; DELETE FROM library.note$$;


ALTER PROCEDURE library.clean() OWNER TO postgres;

SET default_tablespace = '';

--
-- Name: loan; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.loan (
    id bigint NOT NULL,
    day date NOT NULL,
    isbn text NOT NULL,
    member_id bigint NOT NULL
)
PARTITION BY RANGE (day);


ALTER TABLE library.loan OWNER TO postgres;

--
-- Name: loans(bigint); Type: FUNCTION; Schema: library; Owner: postgres
--

CREATE FUNCTION library.loans(who bigint) RETURNS bigint
    LANGUAGE sql
    BEGIN ATOMIC
 SELECT count(*) AS count
    FROM library.loan
   WHERE (loan.member_id = loans.who);
 SELECT
         CASE
             WHEN (who > 0) THEN 1
             ELSE 0
         END AS "case";
END;


ALTER FUNCTION library.loans(who bigint) OWNER TO postgres;

--
-- Name: touch(); Type: FUNCTION; Schema: library; Owner: postgres
--

CREATE FUNCTION library.touch() RETURNS trigger
    LANGUAGE plpgsql
    AS $_$
BEGIN
  -- it's a comment; with a quote
  IF NEW.title = 'CREATE TABLE fake (id int);' THEN
    RAISE NOTICE 'a; b';
  END IF;
  EXECUTE $q$ CREATE TABLE inner_fake (id int); $q$;
  RETURN NEW;
END;
$_$;


ALTER FUNCTION library.touch() OWNER TO postgres;

SET default_table_access_method = heap;

--
-- Name: author; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.author (
    id integer NOT NULL,
    name character varying(120) NOT NULL,
    "Pen name" text,
    born date,
    aliases text[] DEFAULT ARRAY['a; b'::text, 'c'::text]
);


ALTER TABLE library.author OWNER TO postgres;

--
-- Name: COLUMN author."Pen name"; Type: COMMENT; Schema: library; Owner: postgres
--

COMMENT ON COLUMN library.author."Pen name" IS 'The name on the cover';


--
-- Name: author_id_seq; Type: SEQUENCE; Schema: library; Owner: postgres
--

ALTER TABLE library.author ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME library.author_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: book; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.book (
    isbn library.isbn NOT NULL,
    title text NOT NULL,
    author_id integer NOT NULL,
    editor_id integer,
    genre library.genre DEFAULT 'novel'::library.genre NOT NULL,
    price numeric(10,2) DEFAULT 0.00,
    pages integer,
    added timestamp(3) with time zone DEFAULT now() NOT NULL,
    slug text GENERATED ALWAYS AS (lower(title)) STORED,
    tags jsonb DEFAULT '{}'::jsonb NOT NULL,
    loan_days interval day to second(0),
    CONSTRAINT book_price_check CHECK ((price >= (0)::numeric)),
    CONSTRAINT price_or_pages CHECK (((price > (0)::numeric) OR ((pages > 0) AND (title <> ')'::text))))
);


ALTER TABLE library.book OWNER TO postgres;

--
-- Name: TABLE book; Type: COMMENT; Schema: library; Owner: postgres
--

COMMENT ON TABLE library.book IS 'A book; one per ISBN.';


--
-- Name: COLUMN book.price; Type: COMMENT; Schema: library; Owner: postgres
--

COMMENT ON COLUMN library.book.price IS 'In the reader''s currency';


--
-- Name: card; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.card (
    number character(8) NOT NULL,
    member_id bigint NOT NULL
);


ALTER TABLE library.card OWNER TO postgres;

--
-- Name: loan_2026; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.loan_2026 (
    id bigint NOT NULL,
    day date NOT NULL,
    isbn text NOT NULL,
    member_id bigint NOT NULL
);


ALTER TABLE library.loan_2026 OWNER TO postgres;

--
-- Name: member; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.member (
    id bigint NOT NULL,
    email text NOT NULL,
    sponsor bigint,
    left_at timestamp without time zone
);


ALTER TABLE library.member OWNER TO postgres;

--
-- Name: member_id_seq; Type: SEQUENCE; Schema: library; Owner: postgres
--

CREATE SEQUENCE library.member_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE library.member_id_seq OWNER TO postgres;

--
-- Name: member_id_seq; Type: SEQUENCE OWNED BY; Schema: library; Owner: postgres
--

ALTER SEQUENCE library.member_id_seq OWNED BY library.member.id;


--
-- Name: note; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.note (
    id integer NOT NULL,
    body text
);


ALTER TABLE library.note OWNER TO postgres;

--
-- Name: member_note; Type: TABLE; Schema: library; Owner: postgres
--

CREATE TABLE library.member_note (
    member_id bigint
)
INHERITS (library.note);


ALTER TABLE library.member_note OWNER TO postgres;

--
-- Name: note_id_seq; Type: SEQUENCE; Schema: library; Owner: postgres
--

CREATE SEQUENCE library.note_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE library.note_id_seq OWNER TO postgres;

--
-- Name: note_id_seq; Type: SEQUENCE OWNED BY; Schema: library; Owner: postgres
--

ALTER SEQUENCE library.note_id_seq OWNED BY library.note.id;


--
-- Name: open_loans; Type: VIEW; Schema: library; Owner: postgres
--

CREATE VIEW library.open_loans AS
 SELECT l.id,
    b.title
   FROM (library.loan l
     JOIN library.book b USING (isbn));


ALTER VIEW library.open_loans OWNER TO postgres;

--
-- Name: COLUMN open_loans.title; Type: COMMENT; Schema: library; Owner: postgres
--

COMMENT ON COLUMN library.open_loans.title IS 'From the book';


--
-- Name: search; Type: TABLE; Schema: library; Owner: postgres
--

CREATE UNLOGGED TABLE library.search (
    term text,
    hits integer
);


ALTER TABLE library.search OWNER TO postgres;

--
-- Name: loan_2026; Type: TABLE ATTACH; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.loan ATTACH PARTITION library.loan_2026 FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');


--
-- Name: member id; Type: DEFAULT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.member ALTER COLUMN id SET DEFAULT nextval('library.member_id_seq'::regclass);


--
-- Name: member_note id; Type: DEFAULT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.member_note ALTER COLUMN id SET DEFAULT nextval('library.note_id_seq'::regclass);


--
-- Name: note id; Type: DEFAULT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.note ALTER COLUMN id SET DEFAULT nextval('library.note_id_seq'::regclass);


--
-- Data for Name: author; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.author (id, name, "Pen name", born, aliases) FROM stdin;
1	Ada O'Neil	The "back\\slash"	\N	{"a; b",c}
2	Bo	\N	\N	{"a; b",c}
\.


--
-- Data for Name: book; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.book (isbn, title, author_id, editor_id, genre, price, pages, added, tags, loan_days) FROM stdin;
9780000000001	It's; a $$ title\nCREATE TABLE fake (id int);	1	\N	novel	0.00	\N	2027-01-01 10:02:55.249+00	{}	\N
9780000000002	C:\\	2	\N	novel	0.00	\N	2027-01-01 10:02:55.249+00	{}	\N
\.


--
-- Data for Name: card; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.card (number, member_id) FROM stdin;
\.


--
-- Data for Name: loan_2026; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.loan_2026 (id, day, isbn, member_id) FROM stdin;
\.


--
-- Data for Name: member; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.member (id, email, sponsor, left_at) FROM stdin;
1	ada@example.com	\N	\N
\.


--
-- Data for Name: member_note; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.member_note (id, body, member_id) FROM stdin;
\.


--
-- Data for Name: note; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.note (id, body) FROM stdin;
1	/* not a comment
2	-- nor this
\.


--
-- Data for Name: search; Type: TABLE DATA; Schema: library; Owner: postgres
--

COPY library.search (term, hits) FROM stdin;
\.


--
-- Name: author_id_seq; Type: SEQUENCE SET; Schema: library; Owner: postgres
--

SELECT pg_catalog.setval('library.author_id_seq', 2, true);


--
-- Name: member_id_seq; Type: SEQUENCE SET; Schema: library; Owner: postgres
--

SELECT pg_catalog.setval('library.member_id_seq', 1, true);


--
-- Name: note_id_seq; Type: SEQUENCE SET; Schema: library; Owner: postgres
--

SELECT pg_catalog.setval('library.note_id_seq', 2, true);


--
-- Name: author author_name_born_key; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.author
    ADD CONSTRAINT author_name_born_key UNIQUE (name, born);


--
-- Name: author author_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.author
    ADD CONSTRAINT author_pkey PRIMARY KEY (id);


--
-- Name: book book_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.book
    ADD CONSTRAINT book_pkey PRIMARY KEY (isbn);


--
-- Name: card card_member_id_key; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.card
    ADD CONSTRAINT card_member_id_key UNIQUE (member_id);


--
-- Name: card card_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.card
    ADD CONSTRAINT card_pkey PRIMARY KEY (number);


--
-- Name: loan loan_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.loan
    ADD CONSTRAINT loan_pkey PRIMARY KEY (id, day);


--
-- Name: loan_2026 loan_2026_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.loan_2026
    ADD CONSTRAINT loan_2026_pkey PRIMARY KEY (id, day);


--
-- Name: member member_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.member
    ADD CONSTRAINT member_pkey PRIMARY KEY (id);


--
-- Name: note note_pkey; Type: CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.note
    ADD CONSTRAINT note_pkey PRIMARY KEY (id);


--
-- Name: author_pen; Type: INDEX; Schema: library; Owner: postgres
--

CREATE UNIQUE INDEX author_pen ON library.author USING btree ("Pen name") INCLUDE (born);


--
-- Name: member_email; Type: INDEX; Schema: library; Owner: postgres
--

CREATE UNIQUE INDEX member_email ON library.member USING btree (lower(email));


--
-- Name: member_sponsor; Type: INDEX; Schema: library; Owner: postgres
--

CREATE UNIQUE INDEX member_sponsor ON library.member USING btree (sponsor) WHERE (left_at IS NULL);


--
-- Name: loan_2026_pkey; Type: INDEX ATTACH; Schema: library; Owner: postgres
--

ALTER INDEX library.loan_pkey ATTACH PARTITION library.loan_2026_pkey;


--
-- Name: search no_delete; Type: RULE; Schema: library; Owner: postgres
--

CREATE RULE no_delete AS
    ON DELETE TO library.search DO INSTEAD ( UPDATE library.search SET hits = 0;
 SELECT 1 AS "?column?";
);


--
-- Name: book touch; Type: TRIGGER; Schema: library; Owner: postgres
--

CREATE TRIGGER touch BEFORE INSERT ON library.book FOR EACH ROW EXECUTE FUNCTION library.touch();

ALTER TABLE library.book DISABLE TRIGGER touch;


--
-- Name: book book_author_id_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.book
    ADD CONSTRAINT book_author_id_fkey FOREIGN KEY (author_id) REFERENCES library.author(id);


--
-- Name: book book_editor_id_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.book
    ADD CONSTRAINT book_editor_id_fkey FOREIGN KEY (editor_id) REFERENCES library.author(id) ON DELETE SET NULL;


--
-- Name: card card_member_id_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.card
    ADD CONSTRAINT card_member_id_fkey FOREIGN KEY (member_id) REFERENCES library.member(id) ON DELETE CASCADE;


--
-- Name: loan loan_isbn_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE library.loan
    ADD CONSTRAINT loan_isbn_fkey FOREIGN KEY (isbn) REFERENCES library.book(isbn) ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- Name: loan loan_member_id_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE library.loan
    ADD CONSTRAINT loan_member_id_fkey FOREIGN KEY (member_id) REFERENCES library.member(id) DEFERRABLE INITIALLY DEFERRED;


--
-- Name: member_note member_note_member_id_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.member_note
    ADD CONSTRAINT member_note_member_id_fkey FOREIGN KEY (member_id) REFERENCES library.member(id);


--
-- Name: member member_sponsor_fkey; Type: FK CONSTRAINT; Schema: library; Owner: postgres
--

ALTER TABLE ONLY library.member
    ADD CONSTRAINT member_sponsor_fkey FOREIGN KEY (sponsor) REFERENCES library.member(id);


--
-- Name: member; Type: ROW SECURITY; Schema: library; Owner: postgres
--

ALTER TABLE library.member ENABLE ROW LEVEL SECURITY;

--
-- Name: member own; Type: POLICY; Schema: library; Owner: postgres
--

CREATE POLICY own ON library.member USING ((email = CURRENT_USER));


--
-- Name: books; Type: PUBLICATION; Schema: -; Owner: postgres
--

CREATE PUBLICATION books WITH (publish = 'insert, update, delete, truncate');


ALTER PUBLICATION books OWNER TO postgres;

--
-- Name: books book; Type: PUBLICATION TABLE; Schema: library; Owner: postgres
--

ALTER PUBLICATION books ADD TABLE ONLY library.book;


--
-- PostgreSQL database dump complete
--

\unrestrict library

