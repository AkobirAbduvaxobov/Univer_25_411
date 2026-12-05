namespace Contacts.Api.Models;

public class Contact
{
    public Guid ContactId { get; set; }
    public string PhoneNumber { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }        
}
