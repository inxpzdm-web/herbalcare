using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HerbalCareWeb.Pages;

public class Producto
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string ImagenUrl { get; set; } = string.Empty;
}

public class IndexModel : PageModel
{
    public List<Producto> ListaProductos { get; set; } = new();

    public void OnGet()
    {
        // Datos mock de los productos artesanales programados en C#
        ListaProductos = new List<Producto>
        {
            new Producto
            {
                Nombre = "Jabón de Avena y Miel",
                Descripcion = "Exfoliante suave ideal para pieles sensibles. Nutre y calma la irritación.",
                Precio = 85.00m,
                Categoria = "Jabones",
                ImagenUrl = "https://images.unsplash.com/photo-1607006342456-ba27aed1364f?q=80&w=400"
            },
            new Producto
            {
                Nombre = "Shampoo Sólido de Romero y Menta",
                Descripcion = "Estimula el crecimiento capilar y regula la grasa. Deja frescura total.",
                Precio = 140.00m,
                Categoria = "Shampoos",
                ImagenUrl = "https://images.unsplash.com/photo-1556229174-5e42a09e45af?q=80&w=400"
            },
            new Producto
            {
                Nombre = "Jabón de Lavanda y Arcilla",
                Descripcion = "Relajante natural que limpia impurezas profundamente y reduce el estrés.",
                Precio = 90.00m,
                Categoria = "Jabones",
                ImagenUrl = "https://images.unsplash.com/photo-1605264964528-06403738d6dc?q=80&w=400"
            },
            new Producto
            {
                Nombre = "Shampoo de Aloe Vera y Caléndula",
                Descripcion = "Máxima hidratación y brillo para cabello seco o maltratado.",
                Precio = 150.00m,
                Categoria = "Shampoos",
                ImagenUrl = "https://images.unsplash.com/photo-1481134984439-e4606c4293c0?q=80&w=400"
            }
        };
    }
}
