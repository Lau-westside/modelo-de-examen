Public class Conferencia : Evento
{
    public string Tema {get; set;}
    public override string ObtenerDescripcion()
  {
    
    return{base.ObtenerDescripcion()} + $" El Tema es {Tema}";
    
  }
}