DBCC CHECKIDENT ('Tbl.Games', RESEED, 0);
DBCC CHECKIDENT ('Tbl.Boats', RESEED, 0);
DBCC CHECKIDENT ('Tbl.Locations', RESEED, 0);
DBCC CHECKIDENT ('Tbl.GameLogs', RESEED, 0);

delete from Tbl.Boats
where Id>0
delete from Tbl.Locations
where Id>0
delete from Tbl.GameLogs
where Id>0
delete from Tbl.Games
where Id>0