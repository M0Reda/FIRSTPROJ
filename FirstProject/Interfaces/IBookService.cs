using FirstProject.Models;

namespace FirstProject.Interfaces
{
    public interface IBookService
    {
        IEnumerable<Book> GetAll();     // Contract for Endpoint 1
        Book GetById(int id);           // Contract for Endpoint 2
        void Add(Book book);            // Contract for Endpoint 3
    }
}