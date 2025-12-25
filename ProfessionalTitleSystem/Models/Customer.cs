namespace ProfessionalTitleSystem.Models
{
    public class Customer
    {
        public int id { get; set; }
        public string cName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
