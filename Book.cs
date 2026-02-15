using System.Diagnostics.Contracts;

namespace LibDB; 

public class Book
{
    public int Id {get; set;}
    public string Title {get; set;} = null!;
    public Author Author {get; set;} = null!;
    public Guid AuthorId {get; set;}
    public int PublishYear {get; set;} 
    public string ISBN {get; set;} = null!; 
    public Genre Genre {get; set;} = null!; 
    public Guid GenreId {get; set;} 
    public int QuantityInStock {get; set;}
}