Public class Taller : Evento 
{
    public int Capacidad{get; set;}
    public override string ObtenerDescripcion()
    {
        return $"{base.ObtenerDescripcion()} La Capacidad es {Capacidad}";
    }

   public override bool InscribirParticipante(Participante p)
   {
    if(Participantes.Count < Capacidad)
    {
        Participantes.Add(p);
        return base.InscribirParticipante(p);
    }
    else
    {
        console.WriteLine($"El participante {p.ObtenerNombreCompleto()} no se ha inscrito al evento {Nombre} porque se ha alcanzado la capacidad maxima");
        return false ;
    }
   }   
}
      