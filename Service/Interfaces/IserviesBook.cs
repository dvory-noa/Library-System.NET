using Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interfaces
{
    public interface IBookService: IServices<BookDto>
    {
		Task<List<BookDto>> GetByAuthor(int authorId);
		Task<List<BookDto>> GetByNumPages(int numPage1); 
	}
}

