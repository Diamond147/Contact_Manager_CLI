using Domain.Entities.Contact;
using System.Diagnostics.Contracts;

namespace Application.Services.Interfaces
{
    //IContactService is the  business logic/use‑case orchestration and service contract exposed to callers(UI, controllers, CLI). 
    public interface IContactService
    {
        Contact Add(string firstName, string lastName, string email, string phone);
        bool Remove(Guid id);
        Contact? Get(Guid id);
        IEnumerable<Contact> ListAll();
        IEnumerable<Contact> Search(string query);
    }
}