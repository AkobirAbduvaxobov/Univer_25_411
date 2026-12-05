using Contacts.Api.Models;

namespace Contacts.Api.Services;

public interface IContactService
{
    public Guid Add(Contact contact);
    public void Update(Guid id, Contact contact);
    public void Delete(Guid id);
    public List<Contact> GetAll();
    public Contact? GetById(Guid id);
}