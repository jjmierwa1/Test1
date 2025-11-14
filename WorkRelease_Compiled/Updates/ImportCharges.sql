select * from JMMAIN

SELECT top 1000 * FROM DBO.NMMAIN  where fcarno = '048400'
INNER JOIN DBO.JMMAIN ON DBO.NMMAIN.NAME_ID = DBO.JMMAIN.NAME_ID
where fcarno = '023706'
order by


SELECT A.FCARNO,A.LAST,A.FIRST,A.MIDDLE
,B.book_Id,B.Bookdate,bkstatus,chrgdesc,Book_Num
--,B.Case_Id,B.FCDISTNO,B.FCCIRCNO,B.CHARGE,B.Name_ID
FROM NMMAIN A ,JMMAIN B
where A.FCARNO = '048400'
and A.NAME_ID = B.NAME_ID

SELECT A.FCARNO,A.LAST,A.FIRST
,B.FCTRACKNO,B.FCDISTNO,B.FCCIRCNO,B.Book_Num,B.armainid,B.arre_id,b.case_id,b.agency,b.charge,b.book_id
--,select B.*
FROM NMMAIN A ,ARMAIN B
where A.FCARNO = '048400'
and A.NAME_ID = B.NAME_ID
and B.FCCIRCNO = 'K12-51566'

43919   2013001619
43207   2013001049           

SELECT A.FCARNO,A.LAST,A.FIRST,A.MIDDLE,
B.archrgid,B.book_id,B.sentdate,B.sentyear,B.sentmonth,B.sentday,B.rptdate,B.maxreldate,B.sentnote,B.jsentencid,B.minreldate
FROM NMMAIN A ,Jsentenc B
where A.FCARNO = '048400'
and B.Book_id in ('43919','43207') and sentdate is not null
and A.NAME_ID = B.NAME_ID

SELECT top 1000 * FROM DBO.JMMAIN 
SELECT top 1000 * FROM DBO.archrg
SELECT top 1000 * FROM DBO.Jsentenc 
SELECT top 1000 * FROM DBO.jrelease where Book_id in ('43919','43207')
SELECT top 1000 Case_Id,FCDISTNO,FCCCIRCNO,CHARGE,Name_ID FROM DBO.ARMAIN 

Create table wr_Inmate_Sentence(
SentenceDBID int primary key identity(1,1)
,InmateDBID int
,BookNum varchar(12)
,BookID varchar(10)
,Court varchar(10)
,CaseDocketNbr varchar(15)
,Charge varchar(150)
,Agency varchar(30)
,SentenceDT datetime
,SentYrs int
,SentMnths int
,SentDays int
,SentNotes varchar(5000)
,RptDate datetime
,MaxRelDate datetime
,MinRelDate datetime
,AddDT datetime
,AddBy varchar(30)
)



