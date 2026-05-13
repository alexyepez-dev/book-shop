namespace Book.Shop.Domain.Entities;

public sealed class Autor
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public List<Libro> Libros { get; set; }
}