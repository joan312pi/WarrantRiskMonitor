;WITH Numbers AS
(
    SELECT TOP (800)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS Num
    FROM sys.all_objects AS A
    CROSS JOIN sys.all_objects AS B
)
INSERT INTO dbo.Warrant_Master
(
    Warrant_ID,
    Strike_Price,
    Conversion_Ratio,
    Warrant_Type,
    Position_Qty
)
SELECT
    -- 權證代碼
    'W' + RIGHT('00000' + CAST(Num AS VARCHAR(5)), 5)
        + CASE WHEN Num % 2 = 0 THEN 'C' ELSE 'P' END,

    -- 履約價格：80 ~ 200
    CAST(80 + (Num % 25) * 5 AS DECIMAL(18,4)),

    -- 行使比例：0.1 ~ 0.5
    CAST((1 + (Num % 5)) * 0.1 AS DECIMAL(18,4)),

    -- CALL / PUT
    CASE
        WHEN Num % 2 = 0 THEN 'CALL'
        ELSE 'PUT'
    END,

    -- 庫存張數：500 ~ 5000
    500 + (Num % 10) * 500

FROM Numbers;
GO