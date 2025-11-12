using Application.Services.Interfaces;
using Domain.Entities.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Implementations
{
    public sealed class InMemoryContactRepository : IContactRepository
    {
        private readonly List<Contact> _contacts = new();

        public void Add(Contact contact)
        {
            if (contact is null) throw new ArgumentNullException(nameof(contact));
            _contacts.Add(contact);
        }

        public bool Remove(Guid id)
        {
            var existing = _contacts.FirstOrDefault(c => c.Id == id);
            if (existing is null) return false;
            _contacts.Remove(existing);
            return true;
        }

        public Contact? GetById(Guid id) => _contacts.FirstOrDefault(c => c.Id == id);

        public IEnumerable<Contact> GetAll() => _contacts.ToList();

        public IEnumerable<Contact> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Enumerable.Empty<Contact>();
            var q = query.Trim().ToLowerInvariant();
            return _contacts.Where(c =>
                c.FirstName.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                c.LastName.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                c.Email.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                c.Phone.Contains(q, StringComparison.InvariantCultureIgnoreCase));
        }
    }
}
