namespace WebApplication1.Models
{
    public class CustomerDto
    {
        public int CustomerID { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string? PersonType { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CompanyName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Territory { get; set; }
    }

    public class CustomerSearchDto
    {
        public string? SearchTerm { get; set; }
        public string? PersonType { get; set; }
        public string? Territory { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}