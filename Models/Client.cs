namespace Veebipood.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int ContactInfoId { get; set; }
        public ContactInfo ContactInfo { get; set; }

        public int AddressId { get; set; }
        public Address Address { get; set; }

        public List<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
