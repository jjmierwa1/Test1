
select * from wrk_CkProcess_Checks_Trans where processdt > '2014-10-01' and processdt < '2014-12-01'
select * from dbo.wrk_CkProcess_Checks_ln where processid in (5503)
select * from dbo.wrk_CkProcess_Checks_Trans where processid = 5503
select * from dbo.wrk_CKProcess_Temp1
select * from dbo.wrk_CKProcess_Checks_Proc


select * from wrk_Receipts where CheckDate > '2014-10-01'
select * from wrk_Receipt_wf where recptid in (select recptid from wrk_Receipts where CheckDate > '2014-10-01')

select * from wrk_runctnl
select * from processingwf_ln
select * from wrk_process_schedule where processdate > '2014-10-15'--Deposits and Reviews are logged in this file

--Production Location
update sp_Xlat set Value_Longtext = 'D:\ApplicationDataStorage\WorkRelease' where XlatDBID = '127'
--Testing Location
update sp_Xlat set Value_Longtext = 'http://127.0.0.1/workrelease' where XlatDBID = '124'
update sp_Xlat set Value_Longtext = 'C:\Files\webdevelopment\WorkRelease\WorkFiles' where XlatDBID = '127'

--Reset Script
Delete from wrk_process_schedule where SchdID >= 4283
delete from processingwf_ln where ProcessID >=5503
delete from wrk_runctnl

delete from wrk_Receipt_wf where recptid in (select recptid from wrk_Receipts where CheckDate > '2014-10-01') and ProcessStatus not in ('R')
Delete from wrk_CkProcess_Checks_Trans where processdt > '2014-10-01' and processdt < '2014-12-01' and ProcessID = 5503

delete from dbo.wrk_CkProcess_Checks_ln where processid in (5503)
delete from dbo.wrk_CkProcess_Checks_Trans where processid = 5503
delete from dbo.wrk_CKProcess_Temp1
select * from ProcessingWF_Ln



