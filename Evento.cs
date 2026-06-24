public class Evento
{

 public string Nombre {get; set;}
 public DateTime fecha {get; set;} 
 public string ubicacion {get; set;}
 public List<Participante> Participantes {get; set;} = new();
 public virtual string ObtenerDescripcion()
{
    return $"{Nombre} El Dia {fecha} En {ubicacion}";
}
public virtual bool InscribirParticipante(Participante p)
{
    Participantes.Add(p);
    return $"El participante {p.ObtenerNombreCompleto()} se ha inscrito al evento {Nombre}";