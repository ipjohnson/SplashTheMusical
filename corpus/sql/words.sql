-- Names, types and comments that Mermaid's Markdown, HTML, entity codes and icons would change.
CREATE TABLE `_log_` (
  `_id_` int PRIMARY KEY COMMENT '_not italic_, **not bold** and 2 * 3 * 4',
  `a*b*c` decimal(10, 2) COMMENT 'a < b & c > d, <b>no tag</b>',
  `<i>x</i>` text COMMENT '#quot; #35; &amp; fa:fa-car',
  path text COMMENT 'C:\\temp\\_new_, ~5 to ~10',
  `two  words` text COMMENT 'The first line
and the second',
  state enum('draft', 'ordered', 'packed', 'sent', 'delivered', 'returned') COMMENT 'What the shop last did with the order, which the customer sees on the page of the order',
  blank text COMMENT '  '
) ENGINE=InnoDB COMMENT='A comment of the table';
CREATE TABLE `__migrations` (`_of_` int REFERENCES `_log_` (`_id_`), at timestamp);
