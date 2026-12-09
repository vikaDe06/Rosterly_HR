USE RosterlyHR;

INSERT INTO LeaveRequests (EmployeeId, LeaveType, StartDate, EndDate, WorkingDays, Reason, Status)
VALUES (3, 'Annual', '2026-12-07', '2026-12-08', 2, 'Family visit', 'Pending');

INSERT INTO Attendance (EmployeeId, WorkDate, CheckInTime, CheckOutTime)
VALUES (3, '2026-11-18', '09:20', '18:20');