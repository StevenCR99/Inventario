using System;
using System.Collections.Generic;

namespace test.Models;

public partial class Producto
{
    public int Id { get; set; }

    public string Producto1 { get; set; } = null!;

    public int Stock { get; set; }

    public decimal Precio { get; set; }
}
