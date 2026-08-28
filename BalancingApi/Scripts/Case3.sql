-- Task 1
CREATE TABLE Planning (
    PlanningId INT IDENTITY(1,1) PRIMARY KEY,
    RequestCode VARCHAR(100) NOT NULL UNIQUE,
    CandidateToken VARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Status VARCHAR(20) NOT NULL DEFAULT 'SUCCESS',
    
    CONSTRAINT CHK_Planning_Status CHECK (Status IN ('SUCCESS', 'FAILED', 'IDEMPOTENT'))
);

CREATE TABLE PlanningSlot (
    PlanningSlotId INT IDENTITY(1,1) PRIMARY KEY,
    PlanningId INT NOT NULL,
    SlotOrder INT NOT NULL,
    SlotName VARCHAR(50) NOT NULL,
    OriginalQuantity INT NOT NULL,
    BalancedQuantity INT NOT NULL,
    IsActive BIT NOT NULL,
    
    CONSTRAINT FK_PlanningSlot_Planning 
        FOREIGN KEY (PlanningId) REFERENCES Planning(PlanningId) ON DELETE CASCADE,
        
    CONSTRAINT CHK_PlanningSlot_OriginalQty CHECK (OriginalQuantity >= 0),
    CONSTRAINT CHK_PlanningSlot_BalancedQty CHECK (BalancedQuantity >= 0)
);

-- Task 2
-- Seed 1: Normal case (sample dari dokumen)
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-NORMAL-001', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (1, 1, 'Senin', 4, 4, 1), (1, 2, 'Selasa', 5, 5, 1), (1, 3, 'Rabu', 1, 4, 1),
    (1, 4, 'Kamis', 7, 5, 1), (1, 5, 'Jumat', 6, 5, 1), (1, 6, 'Sabtu', 4, 4, 1), (1, 7, 'Minggu', 0, 0, 0);

-- Seed 2: Semua slot 0
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-ALLZERO-002', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (2, 1, 'Senin', 0, 0, 0), (2, 2, 'Selasa', 0, 0, 0), (2, 3, 'Rabu', 0, 0, 0);

-- Seed 3: Hanya satu slot aktif
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-SINGLE-003', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (3, 1, 'Senin', 0, 0, 0), (3, 2, 'Selasa', 10, 10, 1), (3, 3, 'Rabu', 0, 0, 0);

-- Seed 4: Tie (nilai sama, prioritas ke slot lebih awal)
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-TIE-004', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (4, 1, 'Senin', 3, 3, 1), (4, 2, 'Selasa', 3, 2, 1), (4, 3, 'Rabu', 1, 2, 1);

-- Seed 5: Total bersisa (remainder > 0)
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-REMAINDER-005', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (5, 1, 'Senin', 5, 3, 1), (5, 2, 'Selasa', 3, 2, 1), (5, 3, 'Rabu', 2, 2, 1);

-- Seed 6: Nilai besar (test integer overflow protection)
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-LARGE-006', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (6, 1, 'Senin', 1000000000, 500000000, 1), (6, 2, 'Selasa', 1000000000, 500000000, 1);

-- Seed 7: Total habis dibagi (tidak ada remainder)
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-DIVISIBLE-007', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (7, 1, 'Senin', 2, 4, 1), (7, 2, 'Selasa', 4, 4, 1), (7, 3, 'Rabu', 6, 4, 1);

-- Seed 8: Sudah seimbang dari awal
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-BALANCED-008', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (8, 1, 'Senin', 5, 5, 1), (8, 2, 'Selasa', 5, 5, 1), (8, 3, 'Rabu', 5, 5, 1);

-- Seed 9: Banyak slot dengan variasi
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-MANY-009', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (9, 1, 'Slot-1', 10, 4, 1), (9, 2, 'Slot-2', 1, 3, 1), (9, 3, 'Slot-3', 5, 4, 1), (9, 4, 'Slot-4', 8, 4, 1), (9, 5, 'Slot-5', 0, 0, 0);

-- Seed 10: Edge case - dua slot aktif dengan total ganjil
INSERT INTO Planning (RequestCode, CandidateToken, Status) VALUES ('REQ-ODD-010', 'VEH-JERRY_CODE', 'SUCCESS');
INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive) VALUES
    (10, 1, 'Senin', 7, 4, 1), (10, 2, 'Selasa', 2, 3, 1), (10, 3, 'Rabu', 0, 0, 0);

-- Task 3
SELECT 
    p.PlanningId,
    SUM(ps.OriginalQuantity) AS OriginalTotal,
    SUM(ps.BalancedQuantity) AS BalancedTotal,
    CASE 
        WHEN SUM(ps.OriginalQuantity) = SUM(ps.BalancedQuantity) THEN CAST(1 AS BIT) 
        ELSE CAST(0 AS BIT) 
    END AS IsTotalValid
FROM Planning p
INNER JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
GROUP BY p.PlanningId
ORDER BY p.PlanningId

-- Task 4
SELECT 
    p.RequestCode,
    p.CreatedAt,
    SUM(CAST(ps.IsActive AS INT)) AS ActiveSlotCount,
    SUM(ps.OriginalQuantity) AS OriginalTotal,
    SUM(ps.BalancedQuantity) AS BalancedTotal,
    p.Status
FROM Planning p
INNER JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
GROUP BY p.PlanningId, p.RequestCode, p.CreatedAt, p.Status
ORDER BY p.CreatedAt DESC;

-- Task 5
-- Slot nonaktif dengan BalancedQuantity > 0
SELECT p.PlanningId, p.RequestCode, 'NONACTIVE_SLOT_HAS_QTY' AS AnomalyType
FROM Planning p
INNER JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
WHERE ps.IsActive = 0 AND ps.BalancedQuantity > 0

UNION ALL

-- Total tidak sama
SELECT p.PlanningId, p.RequestCode, 'TOTAL_MISMATCH' AS AnomalyType
FROM Planning p
INNER JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
GROUP BY p.PlanningId, p.RequestCode
HAVING SUM(ps.OriginalQuantity) <> SUM(ps.BalancedQuantity)

UNION ALL

-- Detail slot tidak lengkap (Asumsi: minimal harus ada 7 slot per planning)
SELECT p.PlanningId, p.RequestCode, 'INCOMPLETE_SLOTS' AS AnomalyType
FROM Planning p
LEFT JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
GROUP BY p.PlanningId, p.RequestCode
HAVING COUNT(ps.PlanningSlotId) < 7

UNION ALL

-- RequestCode ganda (duplikat)
SELECT p.PlanningId, p.RequestCode, 'DUPLICATE_REQUEST_CODE' AS AnomalyType
FROM Planning p
GROUP BY p.RequestCode, p.PlanningId
HAVING COUNT(*) > 1;

-- Task 6
SELECT TOP 3
    p.PlanningId,
    p.RequestCode,
    ps.SlotOrder,
    ps.SlotName,
    ps.OriginalQuantity,
    ps.BalancedQuantity,
    ABS(ps.OriginalQuantity - ps.BalancedQuantity) AS AbsoluteChange
FROM Planning p
INNER JOIN PlanningSlot ps ON p.PlanningId = ps.PlanningId
ORDER BY 
    AbsoluteChange DESC,
    ps.SlotOrder ASC;

-- Task 7
BEGIN TRANSACTION;

BEGIN TRY
    INSERT INTO Planning (RequestCode, CandidateToken, Status)
    VALUES ('REQ-ATOMIC-001', 'VEH-JERRY_CODE', 'SUCCESS');
    
    DECLARE @NewPlanningId INT = SCOPE_IDENTITY();
    
    INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive)
    VALUES 
        (@NewPlanningId, 1, 'Senin', 10, 5, 1),
        (@NewPlanningId, 2, 'Selasa', 10, 5, 1);
        
    COMMIT TRANSACTION;
    PRINT 'Data berhasil disimpan secara atomik.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Terjadi error: ' + ERROR_MESSAGE();
END CATCH;

-- Task 8
-- Buat table baru untuk melacak versi proses
CREATE TABLE RebalanceRun (
    RebalanceRunId INT IDENTITY(1,1) PRIMARY KEY,
    PlanningId INT NOT NULL,
    RunNumber INT NOT NULL,
    RunAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_RebalanceRun_Planning FOREIGN KEY (PlanningId) REFERENCES Planning(PlanningId)
);

-- Query untuk menampilkan HANYA hasil run terbaru untuk setiap Planning

WITH LatestRun AS (
    SELECT 
        PlanningId,
        RebalanceRunId,
        ROW_NUMBER() OVER(PARTITION BY PlanningId ORDER BY RunAt DESC) AS RowNum
    FROM RebalanceRun
)
SELECT 
    p.PlanningId,
    p.RequestCode,
    lr.RunNumber,
    ps.SlotOrder,
    ps.BalancedQuantity
FROM Planning p
INNER JOIN LatestRun lr ON p.PlanningId = lr.PlanningId AND lr.RowNum = 1
INNER JOIN PlanningSlot ps ON lr.RebalanceRunId = ps.RebalanceRunId
ORDER BY p.PlanningId, ps.SlotOrder;

-- Task 9
-- Index untuk pencarian RequestCode (Sudah otomatis dibuat karena UNIQUE constraint di Task 1)
CREATE UNIQUE INDEX IX_Planning_RequestCode ON Planning(RequestCode);

-- Index untuk sorting History (CreatedAt)
CREATE INDEX IX_Planning_CreatedAt ON Planning(CreatedAt DESC);

-- Index untuk filtering Status
CREATE INDEX IX_Planning_Status ON Planning(Status);

-- Index untuk Foreign Key (mempercepat JOIN)
CREATE INDEX IX_PlanningSlot_PlanningId ON PlanningSlot(PlanningId);

/*
PENJELASAN TRADE-OFF:
Manfaat (Read): Mempercepat query SELECT, WHERE, ORDER BY, dan JOIN.
Biaya (Write): Setiap kali ada INSERT/UPDATE/DELETE, SQL Server harus meng-update index sehingga dapat memperlambat operasi write dan memakan ruang disk tambahan.
*/

-- Task 10
-- Misalkan kita punya tabel lama seperti ini:
CREATE TABLE Planning_Legacy (
    PlanningId INT IDENTITY(1,1) PRIMARY KEY,
    RequestCode VARCHAR(100),
    SeninQty INT, SelasaQty INT, RabuQty INT, 
    KamisQty INT, JumatQty INT, SabtuQty INT, MingguQty INT
);
-- Script Migrasi
BEGIN TRANSACTION;
BEGIN TRY
    -- Insert Header dari tabel lama
    INSERT INTO Planning (RequestCode, CandidateToken, Status)
    SELECT RequestCode, 'VEH-JERRY_CODE', 'MIGRATED' FROM Planning_Legacy;

    -- Insert Detail menggunakan UNION ALL (Unpivot manual)
    INSERT INTO PlanningSlot (PlanningId, SlotOrder, SlotName, OriginalQuantity, BalancedQuantity, IsActive)
    SELECT p.PlanningId, 1, 'Senin', l.SeninQty, l.SeninQty, CASE WHEN l.SeninQty > 0 THEN 1 ELSE 0 END FROM Planning_Legacy l JOIN Planning p ON l.RequestCode = p.RequestCode
    UNION ALL
    SELECT p.PlanningId, 2, 'Selasa', l.SelasaQty, l.SelasaQty, CASE WHEN l.SelasaQty > 0 THEN 1 ELSE 0 END FROM Planning_Legacy l JOIN Planning p ON l.RequestCode = p.RequestCode
    -- (Lanjutkan untuk Rabu s/d Minggu)
    ;

    -- Validasi Pasca Migrasi
    DECLARE @LegacyCount INT = (SELECT COUNT(*) FROM Planning_Legacy);
    DECLARE @NewCount INT = (SELECT COUNT(DISTINCT PlanningId) FROM Planning);
    
    IF @LegacyCount <> @NewCount
        THROW 50000, 'Jumlah Planning tidak cocok setelah migrasi!', 1;

    COMMIT TRANSACTION;
    PRINT 'Migrasi berhasil.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Migrasi gagal: ' + ERROR_MESSAGE();
END CATCH;