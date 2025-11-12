using Application.Services.Interfaces;
using Domain.Entities.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Implementations
{
    public sealed class ContactService : IContactService
    {
        private readonly IContactRepository _repository;

        public ContactService(IContactRepository repository) =>
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public Contact Add(string firstName, string lastName, string email, string phone)
        {
            var contact = new Contact
            {
                FirstName = firstName?.Trim() ?? string.Empty,
                LastName = lastName?.Trim() ?? string.Empty,
                Email = email?.Trim() ?? string.Empty,
                Phone = phone?.Trim() ?? string.Empty
            };

            _repository.Add(contact);
            return contact;
        }

        public bool Remove(Guid id) => _repository.Remove(id);

        public Contact? Get(Guid id) => _repository.GetById(id);

        public IEnumerable<Contact> ListAll() => _repository.GetAll();

        public IEnumerable<Contact> Search(string query) => _repository.Search(query);
    }
}
