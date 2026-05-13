namespace Book.Shop.Domain.Entities;

public sealed class LibroAutor
{
    public Guid LibroId { get; set; }
    public Guid AutorId { get; set; }

    public Libro Libro { get; set; }
    public Autor Autor { get; set; }

    private LibroAutor(
        Guid libroId,
        Guid autorId
    )
    {
        LibroId = libroId;
        AutorId = autorId;
    }

    public static LibroAutor Create(
        Guid libroId,
        Guid autorId
    )
        => new(
            libroId,
            autorId
        );
}