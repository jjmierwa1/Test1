
select * from wrk_Account --Listing of available payees.  Use this as address info for an account. Increatement AcctID by 1 start from scratch.
select * from wrk_inmate --Single record Book_No is key from Ileads
select * from wrk_inmate_address --Can be multiple address. Use last effective row
select * from wrk_inmate_court  --Court cases and verdicates
select * from wrk_inmate_paysched  --Schedule of payments.  Use this as source for check run.
select * from wrk_payschedule  -- wrk_inmate_paysched is the same thing.  Figure out what is needed.
select * from wrk_inmate_wr --Work Release periods.
select * from wrk_payto  --Check register of payments. Maybe create a temp table to create check run process.
select * from wrk_transcode --Listing of available pay transaction codes.
select * from wrk_Receipts --Checks received from the inmate
select * from wrk_Receipt_WF --Processing workflow for the checks received from the inmate R=Recieved D=Deposit P=Processing C=Completed

select * from vwInmate_Hdr
select * from vwAccount where Acct_ID = '' or AcctName = '' --Add zip city and state to zip code for account table.
Select * from vwPaySchedule where InmateID =  --Payment Schedule
select * from wrk_inmate_charges --Charges imported from Ileads
select * from vwInmate_Sentence --Sentencing imported from Ileads


select * from wrk_RunCtnl  --This table contains the batch header informatation. Batch is open and closed here and on sp_xlat viewed in vwPayFrequency
select * from vwPayFrequency --Status is Open or Closed.  Cannot start new one until old one is closed.
Select * from wrk_CKProcess_Temp1 --The values that are scheduled will be calculated and posted here first. From wrk_Inmate_PaySched and 





------------Current Datatbase-----------------------------------------------
select * from dbo.tblPayTo where Paid_to > '2009-01-01' --looks like a check register with Acct, Date Paid, Pay AMount,Status,TransCode caseNO
select * from dbo.tblBankRef order by BANK_REF_DATE --looks old 2009  84148 rows
select * from dbo.tblReceiptBook --Recording last number 
select * from dbo.tblTable --not sure what this does
select * from dbo.tblTrans where TRANS_DATE > '2010-01-01' --294,000 rows.
select * from dbo.tblTransCode --Definition table
select * from dbo.tblZIP where ZIP = '21788'--zip code list
select * from dbo.WRDB_NOTES --looks needed

maybe use this for conversion source information.
select * from dbo.tblPayTo where BOOK_NO = '041615' --looks like a check register with Acct, Date Paid, Pay AMount,Status,TransCode caseNO
select * from dbo.tblBankRef order by BANK_REF_DATE --looks old 2009  84148 rows
select * from dbo.tblReceiptBook --Recording last number 
select * from dbo.tblTable --not sure what this does
select * from dbo.tblTrans where  BOOK_NO = '041615' --294,000 rows.
select * from dbo.tblTransCode --Definition table
select * from dbo.tblZIP where ZIP = '21788'--zip code list
select * from dbo.WRDB_NOTES --looks needed

---Create an index
CREATE INDEX index_name
 ON table_name (column_name)