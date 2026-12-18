# Rosterly_HR

A desktop HR and payroll system for small organisations. It helps HR staff manage employees, departments, leave, attendance and payroll in one place, and it gives each employee access to their own records.

Built with C# on .NET (Windows Forms) and Microsoft SQL Server Express LocalDB.

[![CI](https://github.com/vikaDe06/Rosterly_HR/actions/workflows/ci.yml/badge.svg)](https://github.com/vikaDe06/Rosterly_HR/actions/workflows/ci.yml)

## Users and roles

| Role | Who | What they can do |
|---|---|---|
| New applicant | Someone without an account | Create an account, which waits for HR approval |
| HR administrator | HR staff | Manage the whole system (see below) |
| Employee | Any approved staff member | View and update their own records only |

## Use cases

### New applicant

- **Sign up:** enter name, username, email, job title, department and password. The account is created as Pending.
- **Log in:** refused until HR approves the account, with a clear message.

### HR administrator

- **Log in and log out:** access the HR menu.
- **Manage employees:** add an employee, edit details, change the status, and deactivate an employee. Records are never deleted.
- **Approve accounts:** activate a pending sign-up after a salary is set.
- **Import employees:** load a list of employees from a CSV file saved from Excel. Every row is checked first, and any error is shown with its row number. Nothing is saved if a row fails.
- **Manage departments:** add, rename and deactivate departments. A department with active staff cannot be deactivated. Each department shows its manager and active headcount.
- **Review leave:** see all leave requests, filter by status, approve (the balance is deducted) or reject with a reason.
- **View attendance:** see check-in, check-out, hours worked, late minutes and overtime, by employee and by month.
- **Run payroll:** pay all active employees for a chosen month. Anyone already paid is skipped.
- **View payroll:** see each payslip for a month.

### Employee

- **Log in and log out:** access the employee menu.
- **View own details:** read-only details, with a note to contact HR for changes.
- **Request leave:** choose type, start date and end date. Working days are calculated (weekends excluded), and the request is refused if it overlaps another request or exceeds the annual balance.
- **Check in and check out:** once per day. Late minutes and overtime are shown.
- **View own attendance:** the current month's history.
- **View own payslips:** pay for each month.

## Main features

- **Role-based menus:** each user sees only the screens for their role.
- **Secure login:** passwords are stored as salted hashes. An account locks for 15 minutes after three failed attempts.
- **Business rules in one place:** working days, late minutes, overtime, hourly rate and leave limits follow the design.
- **Data checks:** required fields, valid email, valid dates and positive salaries are checked before saving.
- **Safe saving:** multi-step changes (leave approval, payroll, sign-up, CSV import) are saved together, or not at all.
- **Clear messages:** every action shows a result or a reason for refusal.

## Program structure

The solution has two projects and a database folder.

**`Rosterly_HR`: the application**

| Folder | What it contains |
|---|---|
| Forms | Login, sign-up and main window |
| Views | The screens for HR and employees (employees, departments, leave, attendance, payroll) |
| Services | The business rules and database work for each area |
| Models | The data classes (employee, department, leave request, attendance, payslip, user) |
| Data | Database connection and demo data |
| Security | Password hashing |

**`Rosterly_HR_test`: the unit tests**

Checks the business rules and the security code.

**`Database`: the SQL script**

Creates the `RosterlyHR` database, its seven tables and the sample data.

## Database

Seven tables: `Departments`, `Employees`, `Users`, `Admins`, `LeaveRequests`, `Attendance` and `PayrollRecords`. Each table stores one kind of record, and they are linked by keys so that, for example, a leave request always belongs to a real employee.

## Continuous integration

Each change pushed to GitHub is built and tested automatically. The badge at the top of this page shows the latest result.

## Known limitations

- Access rules are applied in the screens. The services do not yet check the caller's role.
- Imported employees do not receive a login automatically.
- Leave balances are not reset each year.
- Public holidays are not excluded from leave days.
- Payroll pays the full salary and does not reduce pay for unpaid absence.
- Payslips are shown on screen. PDF export is not included.

#
