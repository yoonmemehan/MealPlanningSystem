-- Ensure WalletBalance column exists (required by TblUser EF model)
IF COL_LENGTH('dbo.TblUsers', 'WalletBalance') IS NULL
BEGIN
    ALTER TABLE dbo.TblUsers ADD WalletBalance DECIMAL(18, 2) NOT NULL CONSTRAINT DF_TblUsers_WalletBalance DEFAULT (0);
END
GO

-- Default seed accounts for Admin, Kitchen, Employee, and External Customer
-- Default password for all accounts: Password123!
-- Note: AccountSecurity.Verify accepts SHA-256 hex and upgrades it automatically on first login.

DECLARE @DefaultHash NVARCHAR(255) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Password123!'), 2);

IF NOT EXISTS (SELECT 1 FROM dbo.TblUsers WHERE Email = 'admin@canteen.com')
BEGIN
    INSERT INTO dbo.TblUsers (FullName, Email, PasswordHash, Phone, Role, EmployeeId, Department, IsActive, CreatedAt)
    VALUES (N'System Admin', N'admin@canteen.com', @DefaultHash, N'0910000001', N'ADMIN', NULL, N'Management', 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblUsers WHERE Email = 'kitchen@canteen.com')
BEGIN
    INSERT INTO dbo.TblUsers (FullName, Email, PasswordHash, Phone, Role, EmployeeId, Department, IsActive, CreatedAt)
    VALUES (N'Kitchen Staff', N'kitchen@canteen.com', @DefaultHash, N'0910000002', N'KITCHEN', NULL, N'Kitchen', 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblUsers WHERE Email = 'emp001@canteen.com')
BEGIN
    INSERT INTO dbo.TblUsers (FullName, Email, PasswordHash, Phone, Role, EmployeeId, Department, IsActive, CreatedAt)
    VALUES (N'Employee One', N'emp001@canteen.com', @DefaultHash, N'0910000003', N'EMPLOYEE', N'EMP001', N'IT', 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblUsers WHERE Email = 'customer@canteen.com')
BEGIN
    INSERT INTO dbo.TblUsers (FullName, Email, PasswordHash, Phone, Role, EmployeeId, Department, IsActive, CreatedAt)
    VALUES (N'External Customer', N'customer@canteen.com', @DefaultHash, N'0910000004', N'CUSTOMER', NULL, NULL, 1, GETDATE());
END
GO
