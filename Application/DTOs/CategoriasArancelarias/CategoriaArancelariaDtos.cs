namespace Application.DTOs.CategoriasArancelarias;

// Transporta los datos de consulta de CategoriaArancelaria hacia las vistas y servicios consumidores.
public class CategoriaArancelariaSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;

    public decimal PorcentajeArancel { get; set; }
    public bool AplicaITBIS { get; set; }

    public decimal PorcentajeITBIS { get; set; }
    public bool AplicaImpuestoSelectivo { get; set; }

    public bool Activa { get; set; } = true;

    public bool EstaEnUso { get; set; }
    public decimal PorcentajeImpuestoSelectivo { get; set; }
}

// Recibe los datos necesarios para crear un registro de CategoriaArancelaria desde la capa web.
public class CategoriaArancelariaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PorcentajeArancel { get; set; }
    public bool AplicaITBIS { get; set; }
    public decimal PorcentajeITBIS { get; set; }
    public bool AplicaImpuestoSelectivo { get; set; }
    public decimal PorcentajeImpuestoSelectivo { get; set; }
    public bool Activa { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de CategoriaArancelaria..
public class CategoriaArancelariaEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PorcentajeArancel { get; set; }
    public bool AplicaITBIS { get; set; }
    public decimal PorcentajeITBIS { get; set; }
    public bool AplicaImpuestoSelectivo { get; set; }
    public decimal PorcentajeImpuestoSelectivo { get; set; }
    public bool Activa { get; set; }

    public bool EstaEnUso { get; set; }
}
