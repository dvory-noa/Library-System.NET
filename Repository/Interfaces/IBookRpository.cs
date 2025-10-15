using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IBooKRepository:IRepository<Book>
    {
        Task<List<Book>> GetByAuthor(int authorId);
        Task<List<Book>> GetByNumPages(int numPages);
    }
}
