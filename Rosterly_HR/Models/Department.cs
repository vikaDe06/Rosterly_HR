namespace Rosterly_HR.Models
{
    
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ManagerEmployeeId { get; set; }
        public bool IsActive { get; set; }
    }
}