using Domain.Entities.Contact;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    //IContactRepository is the persistence/data‑access contract.
    public interface IContactRepository
    {
        void Add(Contact contact);
        bool Remove(Guid id);
        Contact? GetById(Guid id);
        IEnumerable<Contact> GetAll();
        IEnumerable<Contact> Search(string query);
    }
}
