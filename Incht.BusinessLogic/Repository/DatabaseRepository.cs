using Incht.Common.Extensions;
using Incht.Data;
using Incht.Data.Sql;
using Incht.Data.Sql.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Repository
{
    class DatabaseRepository : IRepository
    {
        public IDbManager dbManage;
        public string TableNameTestItem { private set; get; }
        public string TableNameTestSource { private set; get; }
        public void SetManager(IDbManager manager)
        {
            dbManage = manager;
        }

        public DateTime GetServerDate(DateTime defTime = default(DateTime))
        {
            return dbManage.ExecuteScalar("SELECT GetDate()").CastTo(defTime);
        }

        /// <summary>
        /// 检查数据库，如果不存在自动创建
        /// </summary>
        public void CheckDataBase()
        {
            TableNameTestItem = "TestItem"; //string.Format("TestItem{0:yyyy}", DateTime.Now);
            TableNameTestSource = "TestSource"; // string.Format("TestSource{0:yyyy}", DateTime.Now);
            var datalist = GetDataSource();

            var sql = new List<ISqlInstruction>();

            if (!datalist.Contains("DatabaseVersion"))
                CreateDatabaseVersion(sql);
            if (!datalist.Contains("TemplateInfo"))
                CreateTemplateInfo(sql);
            if (!datalist.Contains("RoleInfo"))
                CreateRoleInfo(sql);
            if (!datalist.Contains("UserPurview"))
                CreateUserPurview(sql);
            if (!datalist.Contains("ProductType"))
                CreateProductType(sql);
            if (!datalist.Contains("ProductClass"))
                CreateProductClass(sql);
            if (!datalist.Contains("StationInfo"))
                CreateStationInfo(sql);
            if (!datalist.Contains("SpecInfo"))
                CreateSpecInfo(sql);
            if (!datalist.Contains("SpecInfoLog"))
                CreateSpecInfoLog(sql);
            if (!datalist.Contains("SpecItem"))
                CreateSpecItem(sql);
            if (!datalist.Contains("SerialNumberInfo"))
                CreateSerialNumberInfo(sql);
            if (!datalist.Contains("WorkInfo"))
                CreateWorkInfo(sql);
            if (!datalist.Contains("WorkOrderDetail"))
                CreateWorkOrderDetail(sql);
            if (!datalist.Contains("TestSystemGroup"))
                CreateTestSystemGroup(sql);
            if (!datalist.Contains("TestSystem"))
                CreateTestSystem(sql);
            if (!datalist.Contains("ResultSetting"))
                CreateResultSetting(sql);
            if (!datalist.Contains("ProductInfo"))
                CreateProductInfo(sql);
            if (!datalist.Contains("UserInfo"))
                CreateUserInfo(sql);
            if (!datalist.Contains("TestInfo"))
                CreateTestInfo(sql);

            if (!datalist.Contains(TableNameTestItem))
                CreateTestItem(sql, TableNameTestItem);
            if (!datalist.Contains(TableNameTestSource))
                CreateTestDatasouce(sql, TableNameTestSource);

            if (sql.Count > 0)
                dbManage.ExecuteBatch(sql);

            sql.Clear();
            Update(sql);

            if (sql.Count > 0)
                dbManage.ExecuteBatch(sql);

        }

        private List<string> GetDataSource()
        {
            var data = dbManage.ExecuteList(new SqlQuery("sysobjects")
                       .Select("name")
                       .Where("xtype", "u"));

            if (data == null || data.Count < 1)
            {
                return new List<string>();
            }
            return data.Select(q => q[0].ToString()).ToList();
        }

        private void CreateTestItem(List<ISqlInstruction> batchSql, string tableName)
        {
            var sql = new StringBuilder();
            sql.AppendFormat("CREATE TABLE [{0}](", tableName);
            sql.AppendLine("[TestItemID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("[TestID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("[SystemID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("[ItemName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("[TestTemp] [nvarchar](255) NOT NULL,");
            sql.AppendLine("[TestInfo] [nvarchar](255) NOT NULL,");
            sql.AppendLine("[ComputeSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("[ItemValue] [nvarchar](255) NOT NULL,");
            sql.AppendLine("[ItemResult] [int] NOT NULL,");
            sql.AppendLine("[OrderID] [int] NOT NULL,");
            sql.AppendFormat("CONSTRAINT [PK_{0}] PRIMARY KEY NONCLUSTERED ", tableName);
            sql.AppendLine(" ([TestItemID] ASC)");
            sql.AppendLine(" WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY];");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendFormat("CREATE CLUSTERED INDEX[IX_{0}_TestID] ON [{0}]", tableName);
            sql.AppendLine(" ([TestID] ASC)");
            sql.AppendLine(" WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendFormat("CREATE NONCLUSTERED INDEX[IX_{0}_OrderID] ON [{0}]", tableName);
            sql.AppendLine(" ([OrderID] ASC)");
            sql.AppendLine(" WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateTestDatasouce(List<ISqlInstruction> batchSql, string tableName)
        {
            var sql = new StringBuilder();
            sql.AppendFormat("CREATE TABLE [{0}](", tableName);
            sql.AppendLine("[SourceID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("[TestID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("[SourceType] [nvarchar](50) NOT NULL,");
            sql.AppendLine("[SourceData] [nvarchar](max) NOT NULL,");
            sql.AppendFormat("CONSTRAINT [PK_{0}] PRIMARY KEY NONCLUSTERED", tableName);
            sql.AppendLine(" ([SourceID] ASC)");
            sql.AppendLine(" WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendFormat("CREATE CLUSTERED INDEX [IX_{0}_TestID] ON [{0}]", tableName);
            sql.AppendLine(" ([TestID] ASC)");
            sql.AppendLine(" WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateDatabaseVersion(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [DatabaseVersion](");
            sql.AppendLine("	[Version] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[VersionDate] [datetime] NOT NULL,");
            sql.AppendLine("	[ModifyDate] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_DatabaseVersion] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[Version] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

        }
        private void CreateProductInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [ProductInfo](");
            sql.AppendLine("	[ProductID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductTypeID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductClassID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductCode] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[ProductName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[ProductRemark] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[ProductTagCurve] [nvarchar](max) NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_ProductInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE CLUSTERED INDEX [IX_ProductInfo_ProductCode] ON [ProductInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductCode] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_ProductInfo_ProductName] ON [ProductInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductName] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_ProductInfo_ProductTypeID] ON [ProductInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductTypeID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_ProductInfo_ProductClassID] ON [ProductInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductClassID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }
        private void CreateProductType(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [ProductType](");
            sql.AppendLine("	[ProductTypeID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductTypeName] [nvarchar](100) NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_ProductType] PRIMARY KEY CLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductTypeID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }


        private void CreateProductClass(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [ProductClass](");
            sql.AppendLine("	[ProductClassID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductTypeID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductClassName] [nvarchar](100) NOT NULL,");
            sql.AppendLine("	[OrderID] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_ProductClass] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductClassID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_ProductClass_OrderID] ON [ProductClass]");
            sql.AppendLine("(");
            sql.AppendLine("	[OrderID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_StationInfo_ProductTypeID] ON [ProductClass]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductTypeID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }


        private void CreateResultSetting(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [ResultSetting](");
            sql.AppendLine("	[ResultID] [int] NOT NULL,");
            sql.AppendLine("	[ResultType] [int] NOT NULL,");
            sql.AppendLine("	[ResultName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[ResultText] [nvarchar](50) NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_ResultSetting] PRIMARY KEY CLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[ResultID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.Append("INSERT [ResultSetting] ([ResultID], [ResultType], [ResultName], [ResultText]) VALUES ");
            sql.Append("(-1, -1, N'计算错误', N'计算错误'),");
            sql.Append("(0, 0, N'测试失败', N'测试失败'),");
            sql.Append("(1, 1, N'测试通过', N'测试通过')");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }
        private void CreateSpecInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [SpecInfo](");
            sql.AppendLine("	[SeqID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SeqName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[StationID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[CenterWavelenghs] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[WavelenghStart] [float] NOT NULL,");
            sql.AppendLine("	[WavelenghEnd] [float] NOT NULL,");
            sql.AppendLine("	[WavelenghStep] [float] NOT NULL,");
            sql.AppendLine("	[TempSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[SeqData] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[CreateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[UpdateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[SeqVersion] [int] NOT NULL,"); //1.0.0.1新增
            sql.AppendLine("	[SeqStatus] [int] NOT NULL,"); //1.0.0.1新增
            sql.AppendLine(" CONSTRAINT [PK_SpecInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[SeqID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

        }

        private void CreateSpecInfoLog(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [SpecInfoLog](");
            sql.AppendLine("	[LogID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SeqID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SeqVersion] [int] NOT NULL,");
            sql.AppendLine("	[UserID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ApprovalUserID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SeqInfo] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[CreateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[ApprovalTime] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_SpecInfoLog] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[LogID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE CLUSTERED INDEX [IX_SpecInfoLog] ON [SpecInfoLog]");
            sql.AppendLine("(");
            sql.AppendLine("	[SeqID] ASC,");
            sql.AppendLine("	[SeqVersion] DESC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_SpecInfoLog_LogID] ON [SpecInfoLog]");
            sql.AppendLine("(");
            sql.AppendLine("	[LogID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateSpecItem(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [SpecItem](");
            sql.AppendLine("	[SpecItemID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SeqID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SystemID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ItemName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TestTemp] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TestInfo] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[ComputeSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[OrderID] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_SpecItem] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[SpecItemID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

        }

        public void CreateSerialNumberInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
           
            sql.AppendLine("CREATE TABLE [SerialNumberInfo](");
            sql.AppendLine("	[ItemID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SN] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[CustomerSN] [nvarchar](255) NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_SerialNumberInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[ItemID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_SerialNumberInfo_ProductID] ON [SerialNumberInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_SerialNumberInfo_SN] ON [SerialNumberInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[SN] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateStationInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [StationInfo](");
            sql.AppendLine("	[StationID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductTypeID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[StationCode] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[StationName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[OrderID] [int] NOT NULL,");
            sql.AppendLine("	[EnableStation] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_StationInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[StationID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_StationInfo_OrderID] ON [StationInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[OrderID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_StationInfo_ProductTypeID] ON [StationInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductTypeID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));

        }
        private void CreateTemplateInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [TemplateInfo](");
            sql.AppendLine("	[TemplateID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[TemplateName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[TemplateType] [int] NOT NULL,");
            sql.AppendLine("	[StationID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ProductID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[TemplateFile] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[ExportName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[CreateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[UpdateTime] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_TemplateInfo] PRIMARY KEY CLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[TemplateID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }
        private void CreateTestInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [TestInfo](");
            sql.AppendLine("	[TestID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[WorkInfoID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SN] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TempSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[TestSaveType] [int] NOT NULL,");
            sql.AppendLine("	[TestItemSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[TestSourceSetting] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[TestResult] [int] NOT NULL,");
            sql.AppendLine("	[StartTestDateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[EndTestDateTime] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_TestInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[TestID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_TestInfo_EndTestDateTime] ON [TestInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[EndTestDateTime] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_TestInfo_SN] ON [TestInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[SN] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_TestInfo_StartTestDateTime] ON [TestInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[StartTestDateTime] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_TestInfo_TestResult] ON [TestInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[TestResult] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateTestSystem(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [TestSystem](");
            sql.AppendLine("	[SystemID] [uniqueidentifier] ROWGUIDCOL  NOT NULL CONSTRAINT [DF_TestSystem_SystemID]  DEFAULT (newid()),");
            sql.AppendLine("	[TestGroupID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SystemName] [nvarchar](100) NOT NULL,");
            sql.AppendLine("	[DisplayName] [nvarchar](100) NOT NULL,");
            sql.AppendLine("	[SystemTypeID] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[DefaultSetting] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[DefaultComputeSign] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[TemperatureSetting] [int] NOT NULL,");
            sql.AppendLine("	[PortSetting] [int] NOT NULL,");
            sql.AppendLine("	[OrderID] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_TestSystem] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[SystemID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateTestSystemGroup(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [TestSystemGroup](");
            sql.AppendLine("	[TestGroupID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[TestGroupName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TestGroupText] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TestGroupSetting] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[TestGroupTestType] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[ProductClassID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[OrderID] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_TestGroup] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[TestGroupID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE CLUSTERED INDEX [IX_TestSystemGroup] ON [TestSystemGroup]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductClassID] ASC,");
            sql.AppendLine("	[OrderID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateUserInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [UserInfo](");
            sql.AppendLine("	[UserID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[UserName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[Password] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[TrueName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[Remark] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[LastLogin] [datetime] NOT NULL,");
            sql.AppendLine("	[CreateTime] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_UserInfo] PRIMARY KEY CLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[UserID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_UserInfo_UserName] ON [UserInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[UserName] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.Append("INSERT [UserInfo] ([UserID], [UserName], [Password], [TrueName], [Remark], [LastLogin], [CreateTime]) VALUES ");
            sql.AppendLine("(N'68228a16-2989-43b8-ae10-f4852df7a719', N'admin', N'60a6a490929d909a28691266db68c430', N'系统管理员', N'系统预留', GETDATE(), GETDATE())");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }
        private void CreateRoleInfo(List<ISqlInstruction> batchSql)
        {

            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [RoleInfo](");
            sql.AppendLine("	[RoleID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("    [RoleCode] [nvarchar](50) NOT NULL,");
            sql.AppendLine("    [RoleName] [nvarchar](50) NOT NULL,");
            sql.AppendLine("    [RoleOrder] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_RoleInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("    [RoleID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE CLUSTERED INDEX [IX_RoleInfo] ON [RoleInfo]");
            sql.AppendLine("(");
            sql.AppendLine("    [RoleOrder] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.Append("INSERT [RoleInfo] ([RoleID], [RoleCode], [RoleName], [RoleOrder]) VALUES ");
            sql.Append("(N'5d85b7f9-2827-44ae-976d-88b263b400e7', N'001', N'用户管理', 1), ");
            sql.Append("(N'3dc8775c-a3bb-422c-8162-42039126cbb2', N'002', N'模型架构', 2), ");
            sql.Append("(N'93d745f2-212e-4f17-a084-7b3c959e708c', N'003', N'分级管理', 3), ");
            sql.Append("(N'0aec6e2b-9f7f-469c-8b6c-2a9fa414a414', N'004', N'测试工位', 4), ");
            sql.Append("(N'20aae8b3-b30b-4f73-83b0-6ea78391e4b7', N'005', N'产品信息', 5), ");
            sql.Append("(N'08d084c0-628e-474e-8951-6f0cf299f4a9', N'006', N'规格管理', 6), ");
            sql.Append("(N'1cc6e9f2-f381-4ef3-b292-5b34fdb1bb76', N'007', N'规格审核', 7), ");
            sql.Append("(N'7e640bf5-f939-47da-9723-1346498f0359', N'008', N'系统设置', 8), ");
            sql.Append("(N'06b1a807-544b-46e4-a967-04660c71c634', N'009', N'仪器设置', 9)");
            sql.AppendLine();
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateUserPurview(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [UserPurview](");
            sql.AppendLine("	[PurviewID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[UserID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[RoleID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_UserPurview] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[PurviewID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_UserPurview_UserID] ON [UserPurview]");
            sql.AppendLine("(");
            sql.AppendLine("	[UserID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.Append("INSERT [UserPurview] ([PurviewID], [UserID], [RoleID]) VALUES ");
            sql.Append("(N'f797c818-73b6-49e8-a819-2ac91ccab4fc', N'68228a16-2989-43b8-ae10-f4852df7a719', N'08d084c0-628e-474e-8951-6f0cf299f4a9'), ");
            sql.Append("(N'3110a204-8009-4edc-9cd1-f56aa0b09004', N'68228a16-2989-43b8-ae10-f4852df7a719', N'1cc6e9f2-f381-4ef3-b292-5b34fdb1bb76'), ");
            sql.Append("(N'46f4d0e0-4384-43c1-a2d2-93753007a855', N'68228a16-2989-43b8-ae10-f4852df7a719', N'5d85b7f9-2827-44ae-976d-88b263b400e7'), ");
            sql.Append("(N'7dc1e75c-9b20-4a47-8ad0-9d18d9660366', N'68228a16-2989-43b8-ae10-f4852df7a719', N'0aec6e2b-9f7f-469c-8b6c-2a9fa414a414'), ");
            sql.Append("(N'5eec3a62-2018-4f0a-b6c8-ac835177f39f', N'68228a16-2989-43b8-ae10-f4852df7a719', N'93d745f2-212e-4f17-a084-7b3c959e708c'), ");
            sql.Append("(N'af01fb23-0069-4d70-9696-1b64b756a649', N'68228a16-2989-43b8-ae10-f4852df7a719', N'7e640bf5-f939-47da-9723-1346498f0359'), ");
            sql.Append("(N'177f322d-2879-40b1-85ac-f9f914203420', N'68228a16-2989-43b8-ae10-f4852df7a719', N'20aae8b3-b30b-4f73-83b0-6ea78391e4b7'), ");
            sql.Append("(N'345f583e-62bc-455d-bfc0-cfa19c896546', N'68228a16-2989-43b8-ae10-f4852df7a719', N'3dc8775c-a3bb-422c-8162-42039126cbb2'), ");
            sql.Append("(N'128fe056-66ac-49be-b2dd-89d18d6f8b58', N'68228a16-2989-43b8-ae10-f4852df7a719', N'06b1a807-544b-46e4-a967-04660c71c634')");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }
        private void CreateWorkInfo(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [WorkInfo](");
            sql.AppendLine("	[WorkInfoID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[WorkInfoOperator] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[WorkOrderID] [nvarchar](50) NOT NULL,");
            sql.AppendLine("	[ProductID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[StationID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[SpecID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[ClientName] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[WorkInfoData] [nvarchar](max) NOT NULL,");
            sql.AppendLine("	[LoginDateTime] [datetime] NOT NULL,");
            sql.AppendLine("	[LogoutDateTime] [datetime] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_WorkInfo] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[WorkInfoID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkInfo_ProductID] ON [WorkInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[ProductID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkInfo_SpecID] ON [WorkInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[SpecID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkInfo_StationID] ON [WorkInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[StationID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkInfo_WorkInfoOperator] ON [WorkInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[WorkInfoOperator] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkInfo_WorkOrderID] ON [WorkInfo]");
            sql.AppendLine("(");
            sql.AppendLine("	[WorkOrderID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }

        private void CreateWorkOrderDetail(List<ISqlInstruction> batchSql)
        {
            var sql = new StringBuilder();
            sql.AppendLine("CREATE TABLE [WorkOrderDetail](");
            sql.AppendLine("    [DetailID] [uniqueidentifier] NOT NULL,");
            sql.AppendLine("	[WorkOrderID] [nvarchar](50) NOT NULL,");
            sql.AppendLine("    [SN] [nvarchar](255) NOT NULL,");
            sql.AppendLine("	[CreateTime] [datetime] NOT NULL,");
            sql.AppendLine("    [TestCount] [int] NOT NULL,");
            sql.AppendLine(" CONSTRAINT [PK_WorkOrderDetail] PRIMARY KEY NONCLUSTERED ");
            sql.AppendLine("(");
            sql.AppendLine("	[DetailID] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            sql.AppendLine(") ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
            sql.Clear();
            sql.AppendLine("CREATE NONCLUSTERED INDEX [IX_WorkOrderDetail_Order] ON [WorkOrderDetail]");
            sql.AppendLine("(");
            sql.AppendLine("    [WorkOrderID] ASC,");
            sql.AppendLine("    [SN] ASC");
            sql.AppendLine(")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]");
            batchSql?.Add(new SqlExp(sql.ToString()));
        }


        private void Update(List<ISqlInstruction> batchSql)
        {
            var data = dbManage.ExecuteScalar(
                new SqlQuery("DatabaseVersion")
                    .Select("Version")
                );
            var version = new Version("1.0.0.0");
            if (data == null) //新数据库
            {
                batchSql?.Add(
                    new SqlInsert("DatabaseVersion")
                        .InColumnValue("Version", version.ToString())
                        .InColumnValue("VersionDate", DateTime.Now)
                        .InColumnValue("ModifyDate", DateTime.Now)
                    );
            }
            else
            {
                version = new Version(data.ToString());

                //if (version < new Version("1.0.0.1"))
                //{
                //    Update_1_0_0_1(batchSql);
                //}
            }


        }

    }
}
