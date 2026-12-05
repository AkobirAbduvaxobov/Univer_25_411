using Contacts.Api.Models;
using System.Text.Json;

namespace Contacts.Api.Services;

public class ContactService : IContactService
{
    private readonly string filePath;
    private List<Contact> Contacts;

    public ContactService()
    {
        filePath = Directory.GetCurrentDirectory();
        filePath = Path.Combine(filePath, "Data", "Contacts.json");
        CheckFile();
        Contacts = GetFromFile();
    }

    public Guid Add(Contact contact)
    {
        contact.ContactId = Guid.NewGuid();
        contact.CreatedAt = DateTime.Now;
        contact.UpdatedAt = DateTime.Now;

        Contacts.Add(contact);
        Save();
        return contact.ContactId;
    }

    public void Delete(Guid id)
    {
        var contact = Contacts.FirstOrDefault(c => c.ContactId == id);
        if(contact == null)
        {
            return;
        }

        Contacts.Remove(contact);
        Save();
    }

    public List<Contact> GetAll()
    {
        return GetFromFile();
    }

    public Contact? GetById(Guid id)
    {
        var contact = Contacts.FirstOrDefault(c => c.ContactId == id);
        return contact;
    }

    public void Update(Guid id, Contact contact)
    {
        var oldContact = Contacts.FirstOrDefault(c => c.ContactId == id);
        if (oldContact == null)
        {
            return;
        }

        oldContact.UpdatedAt = DateTime.Now;
        oldContact.Name = contact.Name;
        oldContact.PhoneNumber = contact.PhoneNumber;
        Save();

    }


    private void Save() // Sync
    {
        var json = JsonSerializer.Serialize(Contacts);
        File.WriteAllText(filePath, json);
    }

    private List<Contact> GetFromFile()
    {
        var data = File.ReadAllText(filePath);
        if(string.IsNullOrWhiteSpace(data))
        {
            return new List<Contact>();
        }
        var contacts = JsonSerializer.Deserialize<List<Contact>>(data);
        return contacts;
    }

    private void CheckFile()
    {
        if (!File.Exists(filePath))
        {
            var fS = File.Create(filePath);
            fS.Close();
        }
    }
}
