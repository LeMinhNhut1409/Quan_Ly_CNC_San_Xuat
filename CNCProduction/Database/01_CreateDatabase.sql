IF DB_ID('CNCProductionDb') IS NULL
BEGIN
    CREATE DATABASE CNCProductionDb;
END
GO

USE CNCProductionDb;
GO

/* =====================================
   0. TAO BANG (SCHEMA)
   ===================================== */
IF OBJECT_ID('dbo.Employees', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
        EmployeeCode NVARCHAR(50) NOT NULL,
        FullName NVARCHAR(150) NOT NULL,
        ChineseName NVARCHAR(150) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID('dbo.Machines', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Machines
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Machines PRIMARY KEY,
        MachineCode NVARCHAR(50) NOT NULL,
        MachineName NVARCHAR(150) NOT NULL,
        Area NVARCHAR(100) NULL,
        DefaultCycleTimeSeconds INT NOT NULL CONSTRAINT DF_Machines_CycleTime DEFAULT (60),
        IsActive BIT NOT NULL CONSTRAINT DF_Machines_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        ProductCode NVARCHAR(50) NOT NULL,
        ProductName NVARCHAR(200) NOT NULL,
        CycleTimeSeconds INT NOT NULL CONSTRAINT DF_Products_CycleTime DEFAULT (60),
        DefaultSpecialInstructions NVARCHAR(MAX) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID('dbo.Shifts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Shifts
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Shifts PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        StartTime TIME NOT NULL,
        EndTime TIME NOT NULL,
        IsOvernight BIT NOT NULL CONSTRAINT DF_Shifts_IsOvernight DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Shifts_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID('dbo.ProductionRuns', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductionRuns
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductionRuns PRIMARY KEY,
        ProductionDate DATE NOT NULL,
        ShiftId INT NOT NULL,
        EmployeeId INT NOT NULL,
        MachineId INT NOT NULL,
        ProductId INT NOT NULL,
        RequiredQuantity INT NOT NULL CONSTRAINT DF_ProductionRuns_RequiredQty DEFAULT (0),
        ManualShiftTarget INT NULL,
        CycleTimeSecondsOverride INT NULL,
        StartAt DATETIME2 NOT NULL,
        EndAt DATETIME2 NOT NULL,
        Status NVARCHAR(50) NOT NULL CONSTRAINT DF_ProductionRuns_Status DEFAULT (N'Pending'),
        CONSTRAINT FK_ProductionRuns_Shifts FOREIGN KEY (ShiftId) REFERENCES dbo.Shifts(Id),
        CONSTRAINT FK_ProductionRuns_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(Id),
        CONSTRAINT FK_ProductionRuns_Machines FOREIGN KEY (MachineId) REFERENCES dbo.Machines(Id),
        CONSTRAINT FK_ProductionRuns_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
    );
END
GO

IF OBJECT_ID('dbo.HourlyProductions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HourlyProductions
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HourlyProductions PRIMARY KEY,
        ProductionRunId INT NOT NULL,
        StartAt DATETIME2 NOT NULL,
        EndAt DATETIME2 NOT NULL,
        PlannedQuantity INT NOT NULL CONSTRAINT DF_HourlyProductions_Planned DEFAULT (0),
        ActualQuantity INT NOT NULL CONSTRAINT DF_HourlyProductions_Actual DEFAULT (0),
        IsBreak BIT NOT NULL CONSTRAINT DF_HourlyProductions_IsBreak DEFAULT (0),
        IsManuallyAdjusted BIT NOT NULL CONSTRAINT DF_HourlyProductions_IsManual DEFAULT (0),
        Note NVARCHAR(500) NULL,
        CONSTRAINT FK_HourlyProductions_ProductionRuns FOREIGN KEY (ProductionRunId)
            REFERENCES dbo.ProductionRuns(Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('dbo.SpecialNotes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SpecialNotes
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SpecialNotes PRIMARY KEY,
        ProductionRunId INT NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        IsImportant BIT NOT NULL CONSTRAINT DF_SpecialNotes_IsImportant DEFAULT (0),
        CONSTRAINT FK_SpecialNotes_ProductionRuns FOREIGN KEY (ProductionRunId)
            REFERENCES dbo.ProductionRuns(Id) ON DELETE CASCADE
    );
END
GO

/* =====================================
   1. NHAN VIEN
   ===================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeCode = 'NV001')
    INSERT INTO dbo.Employees(EmployeeCode, FullName, ChineseName, IsActive)
    VALUES ('NV001', N'Nguyễn Văn An', N'阮文安', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeCode = 'NV002')
    INSERT INTO dbo.Employees(EmployeeCode, FullName, ChineseName, IsActive)
    VALUES ('NV002', N'Trần Minh Khang', N'陈明康', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeCode = 'NV003')
    INSERT INTO dbo.Employees(EmployeeCode, FullName, ChineseName, IsActive)
    VALUES ('NV003', N'Lê Hoàng Phúc', N'黎黄福', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeCode = 'NV004')
    INSERT INTO dbo.Employees(EmployeeCode, FullName, ChineseName, IsActive)
    VALUES ('NV004', N'Phạm Quốc Bảo', N'范国宝', 1);
GO

/* =====================================
   2. MAY CNC
   ===================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineCode = 'CNC-01')
    INSERT INTO dbo.Machines(MachineCode, MachineName, Area, DefaultCycleTimeSeconds, IsActive)
    VALUES ('CNC-01', N'Máy CNC số 01', N'Khu vực A', 120, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineCode = 'CNC-02')
    INSERT INTO dbo.Machines(MachineCode, MachineName, Area, DefaultCycleTimeSeconds, IsActive)
    VALUES ('CNC-02', N'Máy CNC số 02', N'Khu vực A', 90, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineCode = 'CNC-03')
    INSERT INTO dbo.Machines(MachineCode, MachineName, Area, DefaultCycleTimeSeconds, IsActive)
    VALUES ('CNC-03', N'Máy CNC số 03', N'Khu vực B', 150, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineCode = 'CNC-04')
    INSERT INTO dbo.Machines(MachineCode, MachineName, Area, DefaultCycleTimeSeconds, IsActive)
    VALUES ('CNC-04', N'Máy CNC số 04', N'Khu vực B', 100, 1);
GO

/* =====================================
   3. SAN PHAM
   ===================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductCode = 'PRD001')
    INSERT INTO dbo.Products(ProductCode, ProductName, CycleTimeSeconds, DefaultSpecialInstructions, IsActive)
    VALUES ('PRD001', N'Chi tiết nhôm A001', 120, N'Kiểm tra kích thước sau gia công', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductCode = 'PRD002')
    INSERT INTO dbo.Products(ProductCode, ProductName, CycleTimeSeconds, DefaultSpecialInstructions, IsActive)
    VALUES ('PRD002', N'Chi tiết nhôm A002', 90, N'Kiểm tra bề mặt sản phẩm', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductCode = 'PRD003')
    INSERT INTO dbo.Products(ProductCode, ProductName, CycleTimeSeconds, DefaultSpecialInstructions, IsActive)
    VALUES ('PRD003', N'Chi tiết thép S001', 150, N'Kiểm tra dao cắt', 1);
GO

/* =====================================
   4. CA LAM VIEC
   ===================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.Shifts WHERE Name = N'Ca ngày')
    INSERT INTO dbo.Shifts(Name, StartTime, EndTime, IsOvernight, IsActive)
    VALUES (N'Ca ngày', '07:30', '19:30', 0, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Shifts WHERE Name = N'Ca đêm')
    INSERT INTO dbo.Shifts(Name, StartTime, EndTime, IsOvernight, IsActive)
    VALUES (N'Ca đêm', '19:30', '07:30', 1, 1);
GO

/* =====================================
   5. LENH SAN XUAT MAU
   ===================================== */
DECLARE @Today DATE = CAST(GETDATE() AS DATE);
DECLARE @DayBase DATETIME2 = CAST(@Today AS DATETIME2);

DECLARE @ShiftDayId INT = (SELECT TOP 1 Id FROM dbo.Shifts WHERE Name = N'Ca ngày');
DECLARE @ShiftNightId INT = (SELECT TOP 1 Id FROM dbo.Shifts WHERE Name = N'Ca đêm');

DECLARE @Emp1 INT = (SELECT TOP 1 Id FROM dbo.Employees WHERE EmployeeCode = 'NV001');
DECLARE @Emp2 INT = (SELECT TOP 1 Id FROM dbo.Employees WHERE EmployeeCode = 'NV002');
DECLARE @Emp3 INT = (SELECT TOP 1 Id FROM dbo.Employees WHERE EmployeeCode = 'NV003');

DECLARE @Mac1 INT = (SELECT TOP 1 Id FROM dbo.Machines WHERE MachineCode = 'CNC-01');
DECLARE @Mac2 INT = (SELECT TOP 1 Id FROM dbo.Machines WHERE MachineCode = 'CNC-02');
DECLARE @Mac3 INT = (SELECT TOP 1 Id FROM dbo.Machines WHERE MachineCode = 'CNC-03');

DECLARE @Prd1 INT = (SELECT TOP 1 Id FROM dbo.Products WHERE ProductCode = 'PRD001');
DECLARE @Prd2 INT = (SELECT TOP 1 Id FROM dbo.Products WHERE ProductCode = 'PRD002');
DECLARE @Prd3 INT = (SELECT TOP 1 Id FROM dbo.Products WHERE ProductCode = 'PRD003');

DECLARE @Run1Id INT;

IF NOT EXISTS (
    SELECT 1 FROM dbo.ProductionRuns
    WHERE ProductionDate = @Today AND ShiftId = @ShiftDayId AND MachineId = @Mac1 AND ProductId = @Prd1
)
BEGIN
    INSERT INTO dbo.ProductionRuns
    (
        ProductionDate, ShiftId, EmployeeId,
        MachineId, ProductId, RequiredQuantity,
        ManualShiftTarget, CycleTimeSecondsOverride,
        StartAt, EndAt, Status
    )
    VALUES
    (
        @Today, @ShiftDayId, @Emp1,
        @Mac1, @Prd1, 480,
        480, NULL,
        DATEADD(MINUTE, 450, @DayBase),
        DATEADD(MINUTE, 1170, @DayBase),
        N'InProgress'
    );
END

SELECT TOP 1 @Run1Id = Id
FROM dbo.ProductionRuns
WHERE ProductionDate = @Today AND ShiftId = @ShiftDayId AND MachineId = @Mac1 AND ProductId = @Prd1
ORDER BY Id DESC;

IF NOT EXISTS (
    SELECT 1 FROM dbo.ProductionRuns
    WHERE ProductionDate = @Today AND ShiftId = @ShiftDayId AND MachineId = @Mac2 AND ProductId = @Prd2
)
BEGIN
    INSERT INTO dbo.ProductionRuns
    (
        ProductionDate, ShiftId, EmployeeId,
        MachineId, ProductId, RequiredQuantity,
        ManualShiftTarget, CycleTimeSecondsOverride,
        StartAt, EndAt, Status
    )
    VALUES
    (
        @Today, @ShiftDayId, @Emp2,
        @Mac2, @Prd2, 600,
        600, NULL,
        DATEADD(MINUTE, 450, @DayBase),
        DATEADD(MINUTE, 1170, @DayBase),
        N'InProgress'
    );
END

IF NOT EXISTS (
    SELECT 1 FROM dbo.ProductionRuns
    WHERE ProductionDate = @Today AND ShiftId = @ShiftNightId AND MachineId = @Mac3 AND ProductId = @Prd3
)
BEGIN
    INSERT INTO dbo.ProductionRuns
    (
        ProductionDate, ShiftId, EmployeeId,
        MachineId, ProductId, RequiredQuantity,
        ManualShiftTarget, CycleTimeSecondsOverride,
        StartAt, EndAt, Status
    )
    VALUES
    (
        @Today, @ShiftNightId, @Emp3,
        @Mac3, @Prd3, 360,
        360, NULL,
        DATEADD(MINUTE, 1170, @DayBase),
        DATEADD(MINUTE, 1890, @DayBase),
        N'Pending'
    );
END
GO

/* =====================================
   6. SAN LUONG THEO GIO
   ===================================== */
DECLARE @Today2 DATE = CAST(GETDATE() AS DATE);
DECLARE @DayBase2 DATETIME2 = CAST(@Today2 AS DATETIME2);
DECLARE @ShiftDayId2 INT = (SELECT TOP 1 Id FROM dbo.Shifts WHERE Name = N'Ca ngày');
DECLARE @Mac1_2 INT = (SELECT TOP 1 Id FROM dbo.Machines WHERE MachineCode = 'CNC-01');
DECLARE @Prd1_2 INT = (SELECT TOP 1 Id FROM dbo.Products WHERE ProductCode = 'PRD001');

DECLARE @RunId INT = (
    SELECT TOP 1 Id
    FROM dbo.ProductionRuns
    WHERE ProductionDate = @Today2 AND ShiftId = @ShiftDayId2 AND MachineId = @Mac1_2 AND ProductId = @Prd1_2
    ORDER BY Id DESC
);

IF @RunId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.HourlyProductions WHERE ProductionRunId = @RunId)
BEGIN
    INSERT INTO dbo.HourlyProductions
    (
        ProductionRunId, StartAt, EndAt,
        PlannedQuantity, ActualQuantity,
        IsBreak, IsManuallyAdjusted, Note
    )
    VALUES
    (@RunId, DATEADD(MINUTE, 450, @DayBase2), DATEADD(MINUTE, 510, @DayBase2), 40, 38, 0, 0, N'Đầu ca ổn định'),
    (@RunId, DATEADD(MINUTE, 510, @DayBase2), DATEADD(MINUTE, 570, @DayBase2), 40, 40, 0, 0, NULL),
    (@RunId, DATEADD(MINUTE, 570, @DayBase2), DATEADD(MINUTE, 630, @DayBase2), 40, 35, 0, 0, N'Dừng máy kiểm tra dao'),
    (@RunId, DATEADD(MINUTE, 630, @DayBase2), DATEADD(MINUTE, 690, @DayBase2), 40, 0, 0, 0, N'Chưa nhập sản lượng');
END
GO

/* =====================================
   7. GHI CHU SAN XUAT
   ===================================== */
DECLARE @Today3 DATE = CAST(GETDATE() AS DATE);
DECLARE @ShiftDayId3 INT = (SELECT TOP 1 Id FROM dbo.Shifts WHERE Name = N'Ca ngày');
DECLARE @Mac1_3 INT = (SELECT TOP 1 Id FROM dbo.Machines WHERE MachineCode = 'CNC-01');
DECLARE @Prd1_3 INT = (SELECT TOP 1 Id FROM dbo.Products WHERE ProductCode = 'PRD001');

DECLARE @RunId3 INT = (
    SELECT TOP 1 Id
    FROM dbo.ProductionRuns
    WHERE ProductionDate = @Today3 AND ShiftId = @ShiftDayId3 AND MachineId = @Mac1_3 AND ProductId = @Prd1_3
    ORDER BY Id DESC
);

IF @RunId3 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.SpecialNotes WHERE ProductionRunId = @RunId3)
BEGIN
    INSERT INTO dbo.SpecialNotes
    (ProductionRunId, Content, IsImportant)
    VALUES
    (@RunId3, N'Đã kiểm tra mẫu đầu ca, kích thước đạt yêu cầu.', 0),
    (@RunId3, N'Chú ý kiểm tra dao sau mỗi 2 giờ.', 1);
END
GO

USE CNCProductionDb;
GO

IF COL_LENGTH('dbo.ProductionRuns', 'CreatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.ProductionRuns
    ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ProductionRuns_CreatedAt DEFAULT (SYSUTCDATETIME());
END
GO

DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql += N'
IF COL_LENGTH(''dbo.' + t.name + ''', ''CreatedAt'') IS NULL
    ALTER TABLE dbo.' + t.name + ' ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_' + t.name + '_CreatedAt DEFAULT (SYSUTCDATETIME());'
FROM sys.tables t
WHERE t.name IN (N'Employees', N'Machines', N'Products', N'Shifts', N'ProductionRuns', N'HourlyProductions', N'SpecialNotes');

EXEC sp_executesql @sql;
GO
/* =====================================
   8. KIEM TRA DU LIEU
   ===================================== */
SELECT * FROM dbo.Employees;
SELECT * FROM dbo.Machines;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Shifts;
SELECT * FROM dbo.ProductionRuns;
SELECT * FROM dbo.HourlyProductions;
SELECT * FROM dbo.SpecialNotes;
GO
SELECT COLUMN_NAME, TABLE_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'CreatedAt';

USE CNCProductionDb;
GO
ALTER TABLE dbo.Machines
DROP CONSTRAINT DF_Machines_CycleTime;
GO

ALTER TABLE dbo.Machines
ALTER COLUMN DefaultCycleTimeSeconds DECIMAL(18, 4) NOT NULL;
GO

ALTER TABLE dbo.Machines
ADD CONSTRAINT DF_Machines_CycleTime DEFAULT (60) FOR DefaultCycleTimeSeconds;
GO

ALTER TABLE dbo.Products
DROP CONSTRAINT DF_Products_CycleTime;
GO

ALTER TABLE dbo.Products
ALTER COLUMN CycleTimeSeconds DECIMAL(18, 4) NOT NULL;
GO

ALTER TABLE dbo.Products
ADD CONSTRAINT DF_Products_CycleTime DEFAULT (60) FOR CycleTimeSeconds;
GO

ALTER TABLE dbo.ProductionRuns
ALTER COLUMN CycleTimeSecondsOverride DECIMAL(18, 4) NULL;
GO

-- 1. Kiểm tra dữ liệu hiện có trong ProductionRuns & HourlyProductions
SELECT TOP 20 * FROM ProductionRuns ORDER BY ProductionDate DESC, Id DESC;
SELECT TOP 20 * FROM HourlyProductions ORDER BY Id DESC;

-- 2. Thêm lệnh sản xuất mẫu trong tháng 11/2026 để báo cáo Tuần & Tháng có số liệu đa dạng
-- Giả sử EmployeeId 1, 2, 3, 4; MachineId 1, 2, 3, 4; ProductId 1, 2, 3; ShiftId 1 đã tồn tại
INSERT INTO ProductionRuns
    (ProductionDate, ShiftId, EmployeeId, MachineId, ProductId, RequiredQuantity, ManualShiftTarget, StartAt, EndAt)
VALUES
    ('2026-11-25', 1, 1, 1, 1, 480, NULL, '2026-11-25 07:30:00', '2026-11-25 19:30:00'),
    ('2026-11-27', 1, 2, 2, 2, 600, NULL, '2026-11-27 07:30:00', '2026-11-27 19:30:00'),
    ('2026-11-28', 1, 4, 4, 1, 200, NULL, '2026-11-28 07:30:00', '2026-11-28 19:30:00');

-- 3. Thêm sản lượng thực tế vào HourlyProductions cho các lệnh trên
-- Thay @Run25, @Run27, @Run28 bằng Id thực tế vừa sinh ra nếu cần
DECLARE @Run25 INT = (SELECT TOP 1 Id FROM dbo.ProductionRuns WHERE ProductionDate = '2026-11-25' AND EmployeeId = 1 ORDER BY Id DESC);
DECLARE @Run27 INT = (SELECT TOP 1 Id FROM dbo.ProductionRuns WHERE ProductionDate = '2026-11-27' AND EmployeeId = 2 ORDER BY Id DESC);
DECLARE @Run28 INT = (SELECT TOP 1 Id FROM dbo.ProductionRuns WHERE ProductionDate = '2026-11-28' AND EmployeeId = 4 ORDER BY Id DESC);

IF @Run25 IS NOT NULL
    INSERT INTO dbo.HourlyProductions
        (ProductionRunId, StartAt, EndAt, PlannedQuantity, ActualQuantity, IsBreak, IsManuallyAdjusted, CreatedAt)
    VALUES
        (@Run25, '2026-11-25 07:30:00', '2026-11-25 08:30:00', 40, 420, 0, 0, SYSDATETIME());

IF @Run27 IS NOT NULL
    INSERT INTO dbo.HourlyProductions
        (ProductionRunId, StartAt, EndAt, PlannedQuantity, ActualQuantity, IsBreak, IsManuallyAdjusted, CreatedAt)
    VALUES
        (@Run27, '2026-11-27 07:30:00', '2026-11-27 08:30:00', 50, 510, 0, 0, SYSDATETIME());

IF @Run28 IS NOT NULL
    INSERT INTO dbo.HourlyProductions
        (ProductionRunId, StartAt, EndAt, PlannedQuantity, ActualQuantity, IsBreak, IsManuallyAdjusted, CreatedAt)
    VALUES
        (@Run28, '2026-11-28 07:30:00', '2026-11-28 08:30:00', 20, 150, 0, 0, SYSDATETIME());

SELECT TOP 10 * FROM dbo.HourlyProductions ORDER BY Id DESC;