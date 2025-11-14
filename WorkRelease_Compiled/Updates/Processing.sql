select * from wrk_CkProcess_Checks_Hdr order by processid
select * from wrk_RunCtnl

select * from sp_xlat where TranslateName = 'Payperiods'

update sp_xlat set value_text = 'C' where TranslateName = 'Payperiods' 
update wrk_RunCtnl set BatchStatus = 'C'


update wrk_CkProcess_Checks_hdr set createtransactions = '1' where processid = '5009'

select * from wrk_CkProcess_Checks_Hdr where processid = '5009'
select * from wrk_CkProcess_Checks_ln where processid = '5009'
select * from wrk_CkProcess_Checks_trans where processid = '5009'
select * from wrk_CkProcess_temp1 where processid = '5009' and trans_code in ('RB')

update wrk_CkProcess_temp1 set Trans_Amt = 96.17, payamt = 96.17 where ckprocdbid = 253
252

select AccrueThruDt from wrk_RunCtnl where Processid = 2316

select A.*,B.CkDate from wrk_CkProcess_Checks_trans A, wrk_CkProcess_Checks_Hdr B 
where A.Inmateid = 260 and A.trans_code in ('RB')
and A.processid = (select max(B.processid) from wrk_CkProcess_Checks_trans B where B.Inmateid = A.Inmateid )
and A.Processid = B.processid

SELECT	*
 FROM	PROCESSINGWF_LN
 WHERE	processid = '5009'
	 AND	CKPROCDBID = -1



