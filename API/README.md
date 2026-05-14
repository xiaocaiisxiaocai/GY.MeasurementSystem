# 测试数据查询接口文档

**数据库**: SQL Server

---

## 一、下拉框数据接口

> ⚠️ **注意**: 产品和工站都是通过 `ProductTypeID` 筛选，不是 `ProductID`！

### 1. 获取产品类型列表
**UI名称**: 产品类型
```sql
SELECT ProductTypeID, ProductTypeName FROM ProductType
```
| 字段 | UI显示 |
|------|--------|
| ProductTypeID | 值(隐藏) |
| ProductTypeName | 产品类型 |

---

### 2. 获取产品列表（根据产品类型筛选）
**UI名称**: 产品名称
```sql
SELECT ProductID, ProductCode FROM ProductInfo
WHERE ProductTypeID = @ProductTypeID
```
| 字段 | UI显示 |
|------|--------|
| ProductID | 值(隐藏) |
| ProductCode | 产品名称 |

**参数**: `@ProductTypeID` 产品类型ID

---

### 3. 获取测试工站列表（根据产品类型筛选）
**UI名称**: 测试工站
```sql
SELECT StationID, StationName FROM StationInfo
WHERE ProductTypeID = @ProductTypeID
ORDER BY OrderID
```
| 字段 | UI显示 |
|------|--------|
| StationID | 值(隐藏) |
| StationName | 测试工站 |

**参数**: `@ProductTypeID` 产品类型ID（**不是ProductID**）

---

## 二、测试数据查询接口

### 1. 根据SN/钢管号查询测试记录
```sql
SELECT 
    t.TestID,
    t.SN AS 序列号,
    ISNULL(s.CustomerSN, '未绑定') AS 钢管号,
    ISNULL(w.WorkOrderID, '') AS 工单号,
    ISNULL(w.WorkInfoOperator, '') AS 作业员,
    ISNULL(p.ProductCode, '') AS 产品,
    ISNULL(st.StationName, '') AS 工站,
    ISNULL(sp.SeqName, '') AS 规格,
    t.TestResult AS 结果,
    w.ClientName AS 客户端,
    t.StartTestDateTime AS 开始时间,
    t.EndTestDateTime AS 结束时间
FROM TestInfo t
LEFT JOIN WorkInfo w ON t.WorkInfoID = w.WorkInfoID
LEFT JOIN ProductInfo p ON w.ProductID = p.ProductID
LEFT JOIN StationInfo st ON w.StationID = st.StationID
LEFT JOIN SpecInfo sp ON w.SpecID = sp.SeqID
LEFT JOIN SerialNumberInfo s ON t.SN = s.SN AND w.ProductID = s.ProductID
WHERE t.SN LIKE '%' + @SearchText + '%' 
   OR s.CustomerSN = @SearchText
ORDER BY t.StartTestDateTime DESC
```

| 字段 | UI显示 | 说明 |
|------|--------|------|
| TestID | (隐藏) | 用于查询明细 |
| SN | 序列号 | 内部序列号 |
| CustomerSN | 钢管号 | 客户编号 |
| WorkOrderID | 工单 | |
| WorkInfoOperator | 操作员 | |
| ProductCode | 产品 | |
| StationName | 规格 | UI显示为"规格"列 |
| SeqName | 序列 | 测试规格名称 |
| TestResult | 结果 | 1=通过, 0=失败, -1=错误 |
| ClientName | 客户端 | 测试计算机名 |
| StartTestDateTime | 开始时间 | |
| EndTestDateTime | 结束时间 | |

**参数**: `@SearchText` 测试SN（UI上的"测试SN"输入框）

---

### 2. 根据TestID查询测试项目明细（项目+值）
```sql
SELECT 
    ItemName AS 项目,
    TestTemp AS 温度,
    TestInfo AS 设置,
    ItemValue AS 值,
    ItemResult AS 结果,
    OrderID AS 排序
FROM TestItem
WHERE TestID = @TestID
ORDER BY OrderID
```

| 字段 | UI显示 | 说明 |
|------|--------|------|
| ItemName | 项目 | 如：I1->O1、I1->O2 |
| TestTemp | 温度 | 如：25 |
| TestInfo | 设置 | 测试参数设置 |
| ItemValue | 值 | 测试结果值 |
| ItemResult | 结果 | 1=测试通过, 0=测试失败, -1=计算错误 |
| OrderID | 排序 | 显示顺序 |

**参数**: `@TestID` 测试记录ID（从上面查询获取）

---

### 3. 根据SN直接查询最新测试项目明细
```sql
SELECT ItemName AS 项目, ItemValue AS 值, ItemResult AS 结果
FROM TestItem
WHERE TestID = (
    SELECT TOP 1 TestID FROM TestInfo 
    WHERE SN = @SN 
    ORDER BY StartTestDateTime DESC
)
ORDER BY OrderID
```
**参数**: `@SN` 序列号

---

### 4. 根据钢管号直接查询最新测试项目明细
```sql
SELECT ItemName AS 项目, ItemValue AS 值, ItemResult AS 结果
FROM TestItem
WHERE TestID = (
    SELECT TOP 1 t.TestID 
    FROM TestInfo t
    JOIN WorkInfo w ON t.WorkInfoID = w.WorkInfoID
    JOIN SerialNumberInfo s ON t.SN = s.SN AND w.ProductID = s.ProductID
    WHERE s.CustomerSN = @CustomerSN
    ORDER BY t.StartTestDateTime DESC
)
ORDER BY OrderID
```
**参数**: `@CustomerSN` 钢管号

---

## 三、UI字段对照表

### 查询条件（筛选区域）
| UI名称 | 数据库字段 | 表 |
|--------|------------|-----|
| 测试SN | SN 或 CustomerSN | TestInfo / SerialNumberInfo |
| 产品类型 | ProductTypeName | ProductType |
| 产品名称 | ProductCode | ProductInfo |
| 测试工站 | StationName | StationInfo |
| 工单号 | WorkOrderID | WorkInfo |
| 作业员 | WorkInfoOperator | WorkInfo |
| 开始日期 | StartTestDateTime | TestInfo |
| 结束日期 | EndTestDateTime | TestInfo |

### 列表显示（表格区域）
| UI列名 | 数据库字段 | 表 |
|--------|------------|-----|
| 序列号 | SN | TestInfo |
| 钢管号 | CustomerSN | SerialNumberInfo |
| 工单 | WorkOrderID | WorkInfo |
| 操作员 | WorkInfoOperator | WorkInfo |
| 产品 | ProductCode | ProductInfo |
| 规格 | StationName | StationInfo |
| 序列 | SeqName | SpecInfo |
| 结果 | TestResult | TestInfo |
| 客户端 | ClientName | WorkInfo |
| 开始时间 | StartTestDateTime | TestInfo |
| 结束时间 | EndTestDateTime | TestInfo |

### 测试明细（项目+值）
| UI列名 | 数据库字段 | 表 |
|--------|------------|-----|
| 项目 | ItemName | TestItem |
| 温度 | TestTemp | TestItem |
| 设置 | TestInfo | TestItem |
| 值 | ItemValue | TestItem |
| 结果 | ItemResult | TestItem |
| 排序 | OrderID | TestItem |

---

## 四、表关系

```
ProductType (产品类型)
    ├── ProductInfo (产品) ── SerialNumberInfo (SN↔钢管号)
    └── StationInfo (工站) ── SpecInfo (规格)
                                   └── WorkInfo (工作信息)
                                           └── TestInfo (测试记录)
                                                   └── TestItem (测试项目明细)
```
