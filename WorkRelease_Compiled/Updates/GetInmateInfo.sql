--This query feeds these two table.s
Select FCARNO,LAST,FIRST,MIDDLE,DOB 
,StreetNbr,Street,APT_FLR,CITY,STATE,ZIP,HM_CITY,HM_NUM,rtrim(HM_CITY) + '-' + HM_NUM as HMPhone
FROM DBO.NMMAIN where FCARNO = '023706' 

create table wr_Inmate(
InmateDBID int Primary Key identity(1,1)
,ARNum varchar(10)
,LastName varchar(50)
,FirstName varchar(50)
,Middle varchar(50)
,DOB datetime
,AddDt datetime
,AddedBy varchar(30)
)

Create Table wr_Inmate_Address(
InAddID int Primary Key identity(1,1)
,InmateDBID int
,StreetNbr varchar(75)
,AptNbr varchar(30)
,City varchar(50)
,State varchar(5)
,Zip varchar(10)
,HomePh varchar(15)
,AddDt datetime
,AddedBy varchar(30)
)
