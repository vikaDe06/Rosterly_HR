

CREATE DATABASE RosterlyHR;
GO

USE RosterlyHR;
GO


CREATE TABLE Departments (
    DepartmentId      INT IDENTITY(1,1) PRIMARY KEY,   -- the database numbers the rows 1, 2, 3...
    Name              NVARCHAR(100) NOT NULL UNIQUE,   -- two departments cannot have the same name
    Description       NVARCHAR(250) NULL,
    ManagerEmployeeId INT NULL,                         -- filled in after the employees exist
    IsActive          BIT NOT NULL DEFAULT 1           -- 1 = active, 0 = inactive
);

-- A staff member.
CREATE TABLE Employees (
    EmployeeId         INT IDENTITY(1,1) PRIMARY KEY,
    FirstName          NVARCHAR(50)  NOT NULL,
    LastName           NVARCHAR(50)  NOT NULL,
    Email              NVARCHAR(120) NOT NULL UNIQUE,
    JobTitle           NVARCHAR(100) NOT NULL,
    DepartmentId       INT NOT NULL REFERENCES Departments(DepartmentId),  -- must be a real department
    HireDate           DATE NOT NULL,
    MonthlySalary      DECIMAL(12,2) NOT NULL DEFAULT 0,
    AnnualLeaveBalance INT NOT NULL DEFAULT 30,
    Status             NVARCHAR(10) NOT NULL DEFAULT 'Pending'
                       CHECK (Status IN ('Pending', 'Active', 'Inactive'))
);
GO

-- Now the manager link can point to Employees.
ALTER TABLE Departments
    ADD CONSTRAINT FK_Departments_Manager
    FOREIGN KEY (ManagerEmployeeId) REFERENCES Employees(EmployeeId);
GO

-- A login account. Each employee has at most one login. HR admins have no employee row.
CREATE TABLE Users (
    UserId         INT IDENTITY(1,1) PRIMARY KEY,
    Username       NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash   NVARCHAR(200) NOT NULL,            -- never the password itself
    Role           NVARCHAR(10)  NOT NULL CHECK (Role IN ('HRAdmin', 'Employee')),
    EmployeeId     INT NULL REFERENCES Employees(EmployeeId),
    FailedAttempts INT NOT NULL DEFAULT 0,
    LockedUntil    DATETIME2 NULL                     -- empty unless the account is locked
);

-- Stops two login accounts from sharing one employee. Rows with no employee are ignored.
CREATE UNIQUE INDEX UX_Users_Employee ON Users(EmployeeId) WHERE EmployeeId IS NOT NULL;
GO

-- The HR admin profile. Linked to a Users row.
CREATE TABLE Admins (
    AdminId  INT IDENTITY(1,1) PRIMARY KEY,
    UserId   INT NOT NULL UNIQUE REFERENCES Users(UserId),
    FullName NVARCHAR(100) NOT NULL
);

-- A leave request from an employee.
CREATE TABLE LeaveRequests (
    LeaveRequestId    INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId        INT NOT NULL REFERENCES Employees(EmployeeId),
    LeaveType         NVARCHAR(10) NOT NULL CHECK (LeaveType IN ('Annual', 'Sick', 'Unpaid', 'Emergency')),
    StartDate         DATE NOT NULL,
    EndDate           DATE NOT NULL,
    WorkingDays       INT NOT NULL,
    Reason            NVARCHAR(250) NOT NULL,
    Status            NVARCHAR(10) NOT NULL DEFAULT 'Pending'
                      CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'Cancelled')),
    ReviewedByAdminId INT NULL REFERENCES Admins(AdminId),
    ReviewNote        NVARCHAR(250) NULL,
    CreatedAt         DATETIME2 NOT NULL DEFAULT GETDATE(),
    ReviewedAt        DATETIME2 NULL,
    CHECK (EndDate >= StartDate)                      -- the end cannot be before the start
);

-- One row per employee per day.
CREATE TABLE Attendance (
    AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL REFERENCES Employees(EmployeeId),
    WorkDate     DATE NOT NULL,
    CheckInTime  TIME NOT NULL,
    CheckOutTime TIME NULL,                           -- empty until the employee checks out
    UNIQUE (EmployeeId, WorkDate)                     -- only one row per person per day
);

-- One row per employee per month.
CREATE TABLE PayrollRecords (
    PayrollRecordId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId      INT NOT NULL REFERENCES Employees(EmployeeId),
    PayYear         INT NOT NULL,
    PayMonth        INT NOT NULL,
    BaseSalary      DECIMAL(12,2) NOT NULL,
    OvertimeHours   DECIMAL(9,4)  NOT NULL,
    OvertimePay     DECIMAL(12,2) NOT NULL,
    LateMinutes     INT NOT NULL,
    LateDeduction   DECIMAL(12,2) NOT NULL,
    NetSalary       DECIMAL(12,2) NOT NULL,
    CreatedAt       DATETIME2 NOT NULL DEFAULT GETDATE(),
    UNIQUE (EmployeeId, PayYear, PayMonth)            -- one payslip per person per month
);
GO

-- Sample departments. Their IDs are 1, 2, 3 and 4.
INSERT INTO Departments (Name, Description) VALUES
    ('Human Resources', 'Recruitment, leave and staff records'),
    ('Finance', 'Budgets, invoices and payroll funding'),
    ('Operations', 'Day-to-day site and delivery work'),
    ('Information Technology', 'Systems, accounts and user support');
GO

-- Sample employees. Their IDs are 1 to 8, in this order.
-- Job titles other than Priya's are placeholders. Replace them with real ones.
INSERT INTO Employees (FirstName, LastName, Email, JobTitle, DepartmentId, HireDate, MonthlySalary, AnnualLeaveBalance, Status) VALUES
    ('Amina',  'Al Mansoori', 'amina.almansoori@example.com', 'HR Officer',             1, '2021-03-12', 8000.00,  30, 'Active'),
    ('Rashid', 'Khan',        'rashid.khan@example.com',      'Finance Officer',        2, '2022-07-03', 7000.00,  30, 'Active'),
    ('Priya',  'Nair',        'priya.nair@example.com',       'Operations Assistant',   3, '2024-01-15', 7000.00,  28, 'Active'),
    ('Omar',   'Saeed',       'omar.saeed@example.com',       'Systems Administrator',  4, '2023-09-01', 10000.00, 30, 'Active'),
    ('Sara',   'Ahmed',       'sara.ahmed@example.com',       'Accounts Assistant',     2, '2024-09-18', 0.00,     30, 'Inactive'),
    ('Layla',  'Ibrahim',     'layla.ibrahim@example.com',    'HR Assistant',           1, '2025-02-10', 6000.00,  30, 'Active'),
    ('Ahmed',  'Youssef',     'ahmed.youssef@example.com',    'Site Supervisor',        3, '2025-05-05', 5416.67,  30, 'Active'),
    ('Fatima', 'Hassan',      'fatima.hassan@example.com',    'Support Engineer',       4, '2025-10-20', 7500.00,  30, 'Active');
GO

-- Each department's manager, as shown in your Departments screen.
UPDATE Departments SET ManagerEmployeeId = 1 WHERE DepartmentId = 1;
UPDATE Departments SET ManagerEmployeeId = 2 WHERE DepartmentId = 2;
UPDATE Departments SET ManagerEmployeeId = 3 WHERE DepartmentId = 3;
UPDATE Departments SET ManagerEmployeeId = 4 WHERE DepartmentId = 4;
GO