using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ReadMoreBooks.Models;

[Table("BookInventory")]
[Index(nameof(ISBN), IsUnique = true)]
public class Book
{
    [Key]
    public int BookCode { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required, StringLength(13, MinimumLength = 10)]
    public string ISBN { get; set; } = null!;

    [Column("BookPrice", TypeName = "decimal(8,2)")]
    public decimal Price { get; set; }

    public int NumberOfPages { get; set; }
    public int PublicationYear { get; set; }
    public bool IsInStock { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
