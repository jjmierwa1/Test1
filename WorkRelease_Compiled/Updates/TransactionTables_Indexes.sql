drop table wrk_CKProcess_Temp1
go
CREATE TABLE [wrk_CKProcess_Temp1](
	[CKProcDBID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[ProcessID] [int] NULL,
	[Schdid] [int] NULL,
	[Trans_Code] [varchar](5) NULL,
	[InmateID] [int] NULL,
	[Trans_Amt] [decimal](9, 2) NULL,
	[Trans_Note] [varchar](150) NULL,
	[ProcessStatus] [varchar](1) NULL,
	[Trans_Type] [varchar](1) NULL,
	[UpDtBy] [varchar](15) NULL,
	[ProcessDT] [datetime] NULL,
	[SeqNbr] [int] NULL,
	[payamt] [decimal](9, 2) NULL,
	[Acct_id] [int] NULL)
go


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

drop table wrk_CkProcess_Checks_Ln
go
CREATE TABLE [dbo].[wrk_CkProcess_Checks_Ln](
	[CkLnDBID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[CkHdrDBID] [int] NULL,
	[ProcessID] [int] NULL,
	[VendorAcctID] [int] NULL,
	[CheckNbr] [int] NULL,
	[Reference] [varchar](15) NULL,
	[CkAmount] [decimal](9, 2) NULL,
	[CkAmtLong] [varchar](250) NULL,
	[CkDate] [varchar](15) NULL,
	[CKMemo] [varchar](800) NULL,
	[CKStatus] [varchar](1) NULL,
	[EffDate] [datetime] NULL,
	[POSPAY] [varchar](1) NULL,
	[POSDate] [datetime] NULL)
go

drop table wrk_CkProcess_Checks_Hdr
go
CREATE TABLE [dbo].[wrk_CkProcess_Checks_Hdr](
	[CkHdrDBID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[CheckStartNbr] [int] NULL,
	[CheckEndNbr] [int] NULL,
	[ProcessStatus] [varchar](1) NULL,
	[Processid] [int] NULL,
	[CkDate] [datetime] NULL,
	[ProcessorID] [varchar](15) NULL,
	[ProcessDt] [datetime] NULL,
	[createtransactions] [int] NULL,
	[createvendors] [int] NULL,
	[createchecknbrs] [int] NULL)

drop table wrk_Receipts
go
CREATE TABLE [dbo].[wrk_Receipts](
	[RecptID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[InmateID] [int] NULL,
	[InmateReceiptID] [int] NULL,
	[CheckDate] [datetime] NULL,
	[CkAmt] [decimal](9, 2) NULL,
	[CkVendor] [varchar](100) NULL,
	[CkNbr] [varchar](15) NULL,
	[Notes] [varchar](250) NULL,
	[ReferenceInfo] [varchar](30) NULL,
	[ProcessStatus] [varchar](1) NULL)

drop table wrk_Receipt_WF
go
CREATE TABLE [dbo].[wrk_Receipt_WF](
	[RecWfDBID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[InmateID] [int] NULL,
	[RecptID] [int] NULL,
	[ProcessStatus] [varchar](1) NULL,
	[ProcessID] [int] NULL,
	[EffDate] [datetime] NULL,
	[UpdtBy] [int] NULL)

drop table wrk_Process_Schedule
go
CREATE TABLE [dbo].[wrk_Process_Schedule](
	[SchdID] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[ProcessID] [int] NULL,
	[ProcessName] [varchar](20) NULL,
	[ProcessDate] [datetime] NULL,
	[AccrueThruDT] [datetime] NULL,
	[EffDt] [datetime] NULL,
	[UpDtBy] [varchar](15) NULL,
	[Batchtotal] [decimal](9, 2) NULL)

drop table ProcessingWF_Ln
go
CREATE TABLE [dbo].[ProcessingWF_Ln](
	[IDLNWF] [int] Primary Key IDENTITY(1,1) NOT NULL,
	[CkProcDBID] [int] NULL,
	[ProcessID] [int] NULL,
	[InmateID] [int] NULL,
	[Status] [varchar](1) NULL,
	[EffDate] [datetime] NULL)




CREATE NONCLUSTERED INDEX [ProcessingWF_Ln_A] ON [dbo].[ProcessingWF_Ln]
(
	[ProcessID] ASC,
	[InmateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipt_wf_A] ON [dbo].[wrk_Receipt_WF]
(
	[InmateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipt_wf_B] ON [dbo].[wrk_Receipt_WF]
(
	[RecptID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipt_wf_C] ON [dbo].[wrk_Receipt_WF]
(
	[ProcessStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipt_wf_D] ON [dbo].[wrk_Receipt_WF]
(
	[UpdtBy] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipts_A] ON [dbo].[wrk_Receipts]
(
	[InmateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_Receipts_B] ON [dbo].[wrk_Receipts]
(
	[InmateReceiptID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO


CREATE NONCLUSTERED INDEX [wrk_Receipts_C] ON [dbo].[wrk_Receipts]
(
	[InmateReceiptID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO



CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Ln_A] ON [dbo].[wrk_CkProcess_Checks_Ln]
(
	[CheckNbr] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Ln_B] ON [dbo].[wrk_CkProcess_Checks_Ln]
(
	[ProcessID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Ln_C] ON [dbo].[wrk_CkProcess_Checks_Ln]
(
	[VendorAcctID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [wrk_CkProcess_Checks_Ln_D] ON [dbo].[wrk_CkProcess_Checks_Ln]
(
	[CkDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
GO



CREATE NONCLUSTERED INDEX [wrk_CKProcess_Temp1_A] ON [dbo].[wrk_CKProcess_Temp1]
(
	[ProcessID] ASC,
	[InmateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
Go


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