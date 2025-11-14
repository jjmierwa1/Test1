Delete from wrk_ckprocess_checks_trans
        delete from wrk_CkProcess_Checks_Ln
        Delete from wrk_CkProcess_Checks_Hdr
        Delete from wrk_CKProcess_Temp1
        Delete from wrk_Receipts
        Delete from wrk_Receipt_wf
        Delete from WRK_PROCESS_SCHEDULE
        Delete from ProcessingWF_Ln
        update wrk_paycalendar set status = 'C' where ProcessDate < getdate()



drop table wrk_CkProcess_Checks_Trans
go
CREATE TABLE [dbo].[wrk_CkProcess_Checks_Trans](
	[CKTransDBID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[CkProcDBID] [int] NULL,
	[ProcessID] [int] NULL,
	[InmateID] [int] NULL,
	[Trans_Code] [varchar](5) NULL,
	[Acct_ID] [int] NULL,
	[PayAmt] [decimal](9, 2) NULL,
	[Trans_Note] [varchar](400) NULL,
	[ProcessorID] [varchar](15) NULL,
	[ProcessDt] [datetime] NULL,
	[cknbr] [varchar](20) NULL,
	[Acct_ID_Temp] [varchar](20) NULL,
	[ckref] [varchar](20) NULL)
go




/****** Object:  Index [_dta_index_wrk_CkProcess_Checks_Trans_39_1454628225__K4_K1_K3_K5_K6_2_7_8]    Script Date: 4/20/2015 9:13:02 AM ******/
CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_SystemA] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[InmateID] ASC,
	[CKTransDBID] ASC,
	[ProcessID] ASC,
	[Trans_Code] ASC,
	[Acct_ID] ASC
)
INCLUDE ( 	[CkProcDBID],
	[PayAmt],
	[Trans_Note]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO



CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_SystemB] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[Trans_Code] ASC,
	[InmateID] ASC,
	[ProcessID] ASC,
	[Acct_ID] ASC,
	[CKTransDBID] ASC
)
INCLUDE ( 	[CkProcDBID],
	[PayAmt],
	[Trans_Note]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_SystemC] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[Trans_Code] ASC,
	[InmateID] ASC,
	[Acct_ID] ASC,
	[ProcessID] ASC
)
INCLUDE ( 	[PayAmt]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_A] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[InmateID] ASC,
	[Acct_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_D] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[InmateID] ASC,
	[Acct_ID] ASC,
	[Trans_Code] ASC,
	[ProcessID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO



CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_B] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[ProcessID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Trans_C] ON [dbo].[wrk_CkProcess_Checks_Trans]
(
	[InmateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

select Inmateid,Deposits, Expenses, Accruals,(Deposits + Accruals) - Expenses as Differences from [vwCkFinal_InmateBalance]
where (Deposits + Accruals) - expenses <> 0

select book_no from wrk_inmate where inmateid = 1134

select * from wrk_CkProcess_Checks_Trans where inmateid = 300 order by ProcessDt



select A.InmateID,A.Deposits,A.Expenses,A.Accruals, A.AccrualBalance,A.balance,B.Book_No,B.FirstName,B.LastName
from vwCkFinal_InmateBalance A,wrk_Inmate B
where A.AccrualBalance <> 0
and A.InmateID = B.InmateID

select count(ACCT_ID) from wrk_Account where ACCT_ID in 
 ('048420-5'
,'005842-7'
,'048306-3'
,'050819-2')