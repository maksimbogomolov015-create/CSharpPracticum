/* Запустить в SQL Server Management Studio (SSMS) от имени пользователя с правом CREATE DATABASE */
IF DB_ID(N'WorkshopAttendance') IS NULL CREATE DATABASE WorkshopAttendance;
GO
USE WorkshopAttendance;
GO
IF OBJECT_ID('dbo.Attendance','U') IS NULL
CREATE TABLE dbo.Attendance(
 AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
 EmployeeId INT NOT NULL,
 WorkDate DATE NOT NULL,
 TimeIn TIME(0) NULL,
 TimeOut TIME(0) NULL,
 Status NVARCHAR(30) NOT NULL,
 Note NVARCHAR(500) NULL,
 CreatedBy INT NULL,
 CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Attendance_CreatedAt DEFAULT SYSDATETIME()
);
GO
IF OBJECT_ID('dbo.Employees','U') IS NULL
CREATE TABLE dbo.Employees(
 EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
 LastName NVARCHAR(80) NOT NULL,
 FirstName NVARCHAR(80) NOT NULL,
 MiddleName NVARCHAR(80) NULL,
 Position NVARCHAR(100) NOT NULL,
 Phone NVARCHAR(30) NULL,
 IsActive BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT 1
);
GO
IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users(
 UserId INT IDENTITY(1,1) PRIMARY KEY,
 Login NVARCHAR(50) NOT NULL UNIQUE,
 PasswordHash CHAR(64) NOT NULL,
 Role NVARCHAR(30) NOT NULL CHECK(Role IN (N'Администратор',N'Механик',N'Пользователь')),
 EmployeeId INT NULL,
 IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
 CONSTRAINT FK_Users_Employees FOREIGN KEY(EmployeeId) REFERENCES dbo.Employees(EmployeeId)
);
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Employees)
BEGIN
 INSERT dbo.Employees(LastName,FirstName,MiddleName,Position,Phone) VALUES
 (N'Иванов',N'Иван',N'Петрович',N'Механик',N'+7 900 000-00-01'),
 (N'Смирнов',N'Алексей',N'Игоревич',N'Автоэлектрик',N'+7 900 000-00-02'),
 (N'Петрова',N'Мария',N'Сергеевна',N'Администратор',N'+7 900 000-00-03');
END;
GO
/* Пароль хранится как SHA-256. Начальный вход: admin / admin123 */
IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Login='admin')
 INSERT dbo.Users(Login,PasswordHash,Role) VALUES('admin',
 '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',N'Администратор');
GO
/* Демонстрационные учётные записи для проверки всех ролей.
   Пароль для mechanic и user: 123. Пользователь привязан к сотруднику Смирнову. */
IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Login='mechanic')
 INSERT dbo.Users(Login,PasswordHash,Role,EmployeeId)
 SELECT 'mechanic','a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3',N'Механик',EmployeeId
 FROM dbo.Employees WHERE LastName=N'Иванов';
IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Login='user')
 INSERT dbo.Users(Login,PasswordHash,Role,EmployeeId)
 SELECT 'user','a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3',N'Пользователь',EmployeeId
 FROM dbo.Employees WHERE LastName=N'Смирнов';
IF NOT EXISTS(SELECT 1 FROM dbo.Attendance)
 INSERT dbo.Attendance(EmployeeId,WorkDate,TimeIn,TimeOut,Status,Note)
 SELECT EmployeeId,CAST(GETDATE() AS DATE),'08:55','17:05',N'Присутствует',N'Пример записи' FROM dbo.Employees WHERE LastName=N'Иванов';
GO
