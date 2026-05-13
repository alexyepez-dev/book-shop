namespace Book.Shop.Domain.Entities;

public sealed class Libro
{
    public Guid LibroId { get; private set; }
    public string Titulo { get; private set; }
    public string Descripcion { get; private set; }
    public int Stock { get; private set; }

    public List<LibroAutor> LibroAutor { get; private set; }

    public Guid CategoriaId { get; private set; }
    public Categoria Categoria { get; private set; }

    private Libro(
        string titulo,
        string descripcion,
        Guid categoriaId
    )
    {
        Titulo = titulo;
        Descripcion = descripcion;
        LibroAutor = [];
        CategoriaId = categoriaId;
    }

    public static Libro Create(
        string titulo,
        string descripcion,
        Guid categoriaId
    )
        => new(
            titulo,
            descripcion,
            categoriaId
        );

    public void Update(
        string titulo,
        string descripcion,
        Guid categoriaId
    )
    {
        Titulo = titulo;
        Descripcion = descripcion;
        CategoriaId = categoriaId;
    }
}