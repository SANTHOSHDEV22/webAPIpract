namespace webAPIpract.Model
{
    public class employeeModel
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Department { get; set; }
        public required string Email { get; set; }
        public required string SkillName { get; set; }
        public required string Gender { get; set; }
    }
}
