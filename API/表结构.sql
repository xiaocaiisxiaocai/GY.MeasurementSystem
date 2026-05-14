-- 核心表结构（只读查询参考）

-- 产品类型（下拉框）
-- ProductType: ProductTypeID(PK), ProductTypeName

-- 产品信息（下拉框）  
-- ProductInfo: ProductID(PK), ProductTypeID(FK), ProductCode, ProductName

-- 测试工站（下拉框）
-- StationInfo: StationID(PK), ProductTypeID(FK), StationName, OrderID

-- SN与钢管号绑定关系
-- SerialNumberInfo: ItemID(PK), ProductID(FK), SN, CustomerSN(钢管号)

-- 测试记录
-- TestInfo: TestID(PK), WorkInfoID(FK), SN, TestResult, StartTestDateTime, EndTestDateTime

-- 测试项目明细（项目+值）★核心★
-- TestItem: TestItemID(PK), TestID(FK), ItemName(项目名), ItemValue(测试值), ItemResult, OrderID

-- 工作信息（关联产品/工站）
-- WorkInfo: WorkInfoID(PK), ProductID(FK), StationID(FK), WorkOrderID(工单), WorkInfoOperator(作业员)

