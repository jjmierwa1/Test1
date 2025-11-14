use master

Alter Database DC_Workrelease
  SET SINGLE_USER With ROLLBACK IMMEDIATE 

 
  RESTORE DATABASE DC_Workrelease
  FROM DISK = 'C:\inetpub\wwwroot\DotNet\Workrelease\Database\DC_WorkRel_backup_2014_02_23_011113_3585150.bak'


  use master

Alter Database DC_Workrelease_Wrk
  SET SINGLE_USER With ROLLBACK IMMEDIATE 



RESTORE DATABASE DC_WorkRelease_Wrk
  FROM DISK = 'K:\Work\WorkRelease\Database\Production\AfterConversion\WorkReleasePRD.bak'
  WITH REPLACE,
  MOVE 'FCADCWorkReleaseV2' TO 'c:\temp\DC_WorkRelease_Wrk.mdf',
  MOVE 'FCADCWorkReleaseV2_log' TO 'c:\temp\DC_WorkRelease_Wrk.ldf';


  use master
  go
    Alter Database WorkRelease
  SET multi_user

  exec sp_who

  kill 52


