using Repository.Entities;
using System.ComponentModel.DataAnnotations.Schema;

public class Book
{
    public int Id { get; set; }
    public string? imageUrl { get; set; }
    public string Name { get; set; } = string.Empty;
    public int NumPages { get; set; }
    public DateTime? Date { get; set; }
    public bool? IsReturn { get; set; }
    public int AuthorId { get; set; }

    [ForeignKey("AuthorId")]
    public Author? Author { get; set; }

    //[ForeignKey("LendId")]
    //public Lend lend { get; set; }
}