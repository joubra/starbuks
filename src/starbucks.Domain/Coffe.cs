using System;

namespace starbucks.Domain;

public class Coffe : BaseEnity //la calse coffe hereda las propiedades de la clase baseenity
{
    public required string Name { get; set; } //creando las propiedades de la clase cafe
    public string? Description { get; set; }// se agrega la palabra reservada requerid para aegurar que el campo no este vacio

    public Decimal Price { get; set; } // se agrega el signo ? como indicador que los campos admiten null
    public int CategoryId { get; set; }
    public string? Imagen { get; set; }

}
