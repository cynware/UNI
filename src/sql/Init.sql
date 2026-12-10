CREATE TABLE IF NOT EXISTS Moderations (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT ,
    CreatedAt   TEXT NOT NULL , -- data in format ISO 8601
    Text        TEXT NOT NULL ,
    Verdict     TEXT NOT NULL
) ;
