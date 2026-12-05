using Contacts.Api.Models;
using Contacts.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Contacts.Api.Controllers;

[Route("api/contacts")]
[ApiController]
public class ContactsController : ControllerBase
{
    private readonly IContactService contactService;

    public ContactsController()
    {
        contactService = new ContactService();
    }

    [HttpGet("GetAll")]
    public List<Contact> GetAll()
    {
        var res = contactService.GetAll();
        return res;
    }

    [HttpGet("GetById")]
    public Contact? GetById(Guid id)
    {
        return contactService.GetById(id);
    }

    [HttpPost("Create")]
    public Guid Create(Contact contact)
    {
        return contactService.Add(contact);
    }

    [HttpDelete("Delete")]
    public void Delete(Guid id)
    {
        contactService.Delete(id);
    }

    [HttpPut("Update")]
    public void Update(Guid id, Contact contact)
    {
        contactService.Update(id, contact);
    }
}
