-- ========================================
-- 测试脚本：验证查询SQL是否正确
-- ========================================

-- 1. 查询产品类型（下拉框）
SELECT ProductTypeID, ProductTypeName FROM ProductType

-- 2. 根据产品类型查产品（注意：用ProductTypeID）
SELECT ProductID, ProductCode FROM ProductInfo
WHERE ProductTypeID = '2F904469-D151-4507-BF3B-311BA76D7A92'  -- Coupler的ProductTypeID

-- 3. 根据产品类型查工站（注意：也是用ProductTypeID，不是ProductID！）
SELECT StationID, StationName FROM StationInfo
WHERE ProductTypeID = '2F904469-D151-4507-BF3B-311BA76D7A92'  -- Coupler的ProductTypeID
ORDER BY OrderID

-- ========================================
-- 测试：根据SN查测试记录
-- ========================================

-- 4. 查测试记录列表（改成你实际的SN测试）
SELECT 
    t.TestID,
    t.SN AS 序列号,
    ISNULL(s.CustomerSN, '未绑定') AS 钢管号,
    ISNULL(w.WorkOrderID, '') AS 工单号,
    ISNULL(w.WorkInfoOperator, '') AS 作业员,
    ISNULL(p.ProductCode, '') AS 产品,
    ISNULL(st.StationName, '') AS 工站,
    t.TestResult AS 结果,
    t.StartTestDateTime AS 开始时间,
    t.EndTestDateTime AS 结束时间
FROM TestInfo t
LEFT JOIN WorkInfo w ON t.WorkInfoID = w.WorkInfoID
LEFT JOIN ProductInfo p ON w.ProductID = p.ProductID
LEFT JOIN StationInfo st ON w.StationID = st.StationID
LEFT JOIN SerialNumberInfo s ON t.SN = s.SN AND w.ProductID = s.ProductID
WHERE t.SN = '000'  -- 改成你要测试的SN
ORDER BY t.StartTestDateTime DESC

-- 5. 查测试项目明细（用上面查出的TestID）
-- 先查出TestID，再查明细
DECLARE @TestID uniqueidentifier
SELECT TOP 1 @TestID = TestID FROM TestInfo WHERE SN = '000' ORDER BY StartTestDateTime DESC

SELECT 
    ItemName AS 项目,
    TestTemp AS 温度,
    TestInfo AS 设置,
    ItemValue AS 值,
    ItemResult AS 结果
FROM TestItem
WHERE TestID = @TestID
ORDER BY OrderID

