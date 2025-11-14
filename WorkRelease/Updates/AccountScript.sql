update wrk_CkProcess_Checks_Trans
set acct_id = 7179
where acct_id in (
(select acctdbid from wrk_Account where acctName = 'Canteen')
)

Delete from wrk_Account where acctname = 'Canteen'





------/////////////////////////////////////////////////////////////////////////////////////
------ Circuit Court of Frederick County
--New account number of Circuit
select * from wrk_account where acctname in (
'Circuit Court of Frederick County'
,'Circuit Court for Frederick County'
,'Frederick County Circuit Court'
)


--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'CircuitCourt' as FieldName,acct_id as oldvalue,'Circuit' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'Circuit Court of Frederick County'
,'Circuit Court for Frederick County'
,'Frederick County Circuit Court'
)

--create new record
insert into wrk_Account(acct_id,acctname,address1,address2,zip,universalacct,effdt,printck)
select 'Circuit' as acct_id,acctname,address1,'' as address2,zip,universalacct,effdt,printck
from wrk_account where AcctDBID = 8381

--select * from wrk_account where acct_id = 'Circuit'
--RUn the query to get the acct dbid
update wrk_CkProcess_Checks_Trans 
set acct_id = 8794
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'CircuitCourt')


--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'CircuitCourt')




------/////////////////////////////////////////////////////////////////////////////////////
------ District Court of Frederick County
--New account number of District
select * from wrk_account where acctname in (
'District Court For Frederick County'
,'District Court Of Frederick County'
,'District Court Of Maryland For Frederick County'
)


--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'DistrictCourt' as FieldName,acct_id as oldvalue,'District' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'District Court For Frederick County'
,'District Court Of Frederick County'
,'District Court Of Maryland For Frederick County'
)

--create new record
insert into wrk_Account(acct_id,acctname,address1,address2,zip,universalacct,effdt,printck)
select 'District' as acct_id,acctname,address1,'' as address2,zip,universalacct,effdt,printck
from wrk_account where AcctDBID = 8134

--select * from wrk_account where acct_id = 'District'
--RUn the query to get the acct dbid
update wrk_CkProcess_Checks_Trans 
set acct_id = 8795
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'DistrictCourt')


--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'DistrictCourt')






select * from wrk_account where Acct_ID like '%County%'
------/////////////////////////////////////////////////////////////////////////////////////
------ Frederick County Detention Center
--New account number of Detention

select * from wrk_account where acctname in (
'Frederick County Adult Detention Center'
,'Frederick County Detention Center'
,'Frederick County Det. Center'
,'Frederick County Detention Cen'
,'Frederick Count Detention Center'
)


--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'DetentionCenter' as FieldName,acct_id as oldvalue,'Detention' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'Frederick County Adult Detention Center'
,'Frederick County Detention Center'
,'Frederick County Det. Center'
,'Frederick County Detention Cen'
,'Frederick Count Detention Center'
)

--create new record
insert into wrk_Account(acct_id,acctname,address1,address2,zip,universalacct,effdt,printck)
select 'Detention' as acct_id,'Frederick County Detention Center' as acctname,address1,'' as address2,zip,universalacct,effdt,printck
from wrk_account where AcctDBID = 7215

--select * from wrk_account where acct_id = 'Detention'
--RUn the query to get the acct dbid
update wrk_CkProcess_Checks_Trans 
set acct_id = 8796
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'DetentionCenter')


--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'DetentionCenter')



------/////////////////////////////////////////////////////////////////////////////////////
------ Frederick County Detention Center
--New account number of Detention

select * from wrk_account where acctname in (
'Frederick Count Work Release'
,'Frederick County Work Release'
)

--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'WorkRelease' as FieldName,acct_id as oldvalue,'WR' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'Frederick Count Work Release'
,'Frederick County Work Release'
)

--create new record
---use 7197

--select * from wrk_account where acct_id = 'Detention'
--use existing account
update wrk_CkProcess_Checks_Trans 
set acct_id = 7197
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'WorkRelease')


--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'WorkRelease' and lineid <> 7197)



------/////////////////////////////////////////////////////////////////////////////////////
------ Maryland Child Support Account
--New account number of Detention

select * from wrk_account where acctname in (
'Maryland Child Support Account'
,'Md Child Support Account'
)

--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'ChildSupport' as FieldName,acct_id as oldvalue,'ChildAcct' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'Maryland Child Support Account'
,'Md Child Support Account'
)

--create new record
insert into wrk_Account(acct_id,acctname,address1,address2,zip,universalacct,effdt,printck)
select 'ChildAcct' as acct_id,acctname,address1,'' as address2,zip,universalacct,effdt,printck
from wrk_account where AcctDBID = 5599

--select * from wrk_account where acct_id = 'ChildAcct'
--RUn the query to get the acct dbid
update wrk_CkProcess_Checks_Trans 
set acct_id = 8799
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'ChildAcct')


--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'ChildAcct')



------/////////////////////////////////////////////////////////////////////////////////////
------ Maryland Child Support Account
--New account number of Detention

select * from wrk_account where acctname in (
'Treasurer Of Frederick County'
)

--step one write to audit log
insert into wrk_audit(tablename,lineid,fieldname,oldvalue,newvalue,effdate,updtby)
select 'wrk_account' as tablename,AcctDBID as Lineid,'Treasurer' as FieldName,acct_id as oldvalue,'County' as NewValue,getdate() as effdate,'Convert' as updtby
from wrk_account where acctname in (
'Treasurer Of Frederick County'
)

--update transactions
update wrk_CkProcess_Checks_Trans 
set acct_id = 7182
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'Treasurer')

--delete the old accounts that are being replaced.
select *
--delete 
from wrk_account where acctdbid in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'Treasurer' and lineid <> 7182)




Treasurer of Frederick County      
canteen


select * from wrk_audit

select * from wrk_CkProcess_Checks_Trans
where acct_id in (
select lineid from wrk_audit where tablename = 'wrk_account' and fieldname = 'CircuitCourt')

select * from wrk_account where acct_id like '%cant%'