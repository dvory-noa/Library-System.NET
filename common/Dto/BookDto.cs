using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Dto
{
    public class BookDto
    {
        public int? Id { get;set; }
        public string Name { get; set; }
        public byte[]? image { get; set; }
        public IFormFile? ImageFile { get; set; }
        public int NumPages { get; set; }
        public int AuthorId { get; set; }
        public string ?AuthorName { get; set; }
        
        public DateTime? Date { get; set; }
        public bool? IsReturn { get; set; }
    }
}