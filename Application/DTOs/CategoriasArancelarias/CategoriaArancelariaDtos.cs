namespace Application.DTOs.CategoriasArancelarias;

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
