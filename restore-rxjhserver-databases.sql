USE [master];
GO

IF DB_ID(N'rxjhaccount') IS NULL
BEGIN
    RESTORE DATABASE [rxjhaccount]
    FROM DISK = N'D:\V24 cu\DB\DB\24acc.BAK'
    WITH
        MOVE N'18acc' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\rxjhaccount.mdf',
        MOVE N'18acc_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\rxjhaccount_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

IF DB_ID(N'PublicDB') IS NULL
BEGIN
    RESTORE DATABASE [PublicDB]
    FROM DISK = N'D:\V24 cu\DB\DB\24pub.BAK'
    WITH
        MOVE N'18pub' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\PublicDB.mdf',
        MOVE N'18pub_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\PublicDB_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

IF DB_ID(N'rxjhgame') IS NULL
BEGIN
    RESTORE DATABASE [rxjhgame]
    FROM DISK = N'D:\V24 cu\DB\DB\24game.BAK'
    WITH
        MOVE N'18game' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\rxjhgame.mdf',
        MOVE N'18game_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\rxjhgame_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

IF DB_ID(N'bbg') IS NULL
BEGIN
    RESTORE DATABASE [bbg]
    FROM DISK = N'D:\V24 cu\DB\DB\24bbg.BAK'
    WITH
        MOVE N'jybbg' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\bbg.mdf',
        MOVE N'jybbg_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\bbg_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

IF DB_ID(N'GameLog') IS NULL
BEGIN
    RESTORE DATABASE [GameLog]
    FROM DISK = N'D:\V24 cu\DB\DB\24log.BAK'
    WITH
        MOVE N'666log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\GameLog.mdf',
        MOVE N'666log_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\GameLog_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

IF DB_ID(N'web') IS NULL
BEGIN
    RESTORE DATABASE [web]
    FROM DISK = N'D:\V24 cu\DB\DB\24web.BAK'
    WITH
        MOVE N'23web' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\web.mdf',
        MOVE N'23web_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\web_log.ldf',
        RECOVERY,
        REPLACE,
        STATS = 10;
END;
GO

SELECT name
FROM sys.databases
WHERE name IN (N'rxjhaccount', N'PublicDB', N'rxjhgame', N'bbg', N'GameLog', N'web')
ORDER BY name;
GO
