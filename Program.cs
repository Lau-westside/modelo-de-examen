
List <Evento> eventos = new List<Evento>();

void CrearEvento()
{
    Evento evento = null;

    Console.WriteLine("Eliga el Tipo de Evento (1: Evento, 2: Conferencia, 3: Taller)");
    int opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            evento = new Evento();
            break;
        case 2:
            evento = new Conferencia();
            break;
        case 3:
            evento = new Taller();
            break;
    }
    //Crea el tipo de evento con preguntas especificas para cada tipo de evento
    Console.WriteLine("Ingrese el Nombre del Evento");
    evento.Nombre = Console.ReadLine();
    Console.WriteLine("Ingrese la Fecha del Evento (yyyy-MM-dd)");
    evento.fecha = DateTime.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese la Ubicacion del Evento");
    evento.ubicacion = Console.ReadLine();

    if (evento is Conferencia)
    {
        Console.WriteLine("Ingrese el Tema de la Conferencia");
        ((Conferencia)evento).Tema = Console.ReadLine();
    }
    else if (evento is Taller)
    {
        Console.WriteLine("Ingrese la Capacidad del Taller");
        ((Taller)evento).Capacidad = int.Parse(Console.ReadLine());
    }
    eventos.add(evento);
    Console.WriteLine("Evento Creado Exitosamente");

}

void ListarEventos()
{
    foreach (evento in eventos)
    {
        int i = 1;
        Console.WriteLine($"{i}. {evento.ObtenerDescripcion()}");
        i++;
    }
}

void BuscarEvento()
{
Console.WriteLine("Ingrese el Nombre del Evento a Buscar");
string nombreEvento = Console.ReadLine();

foreach (Evento evento in eventos)
{
    if(evento.Nombre.Contains(nombreEvento))
    {
        MostrarEvento(evento);
    }
}

void mostrarEvento(Evento evento)

 {
console.writelien(evento.ObtenerDescripcion());
foreach (var p in evento.Participantes)
console.writline(p.ObtenerNombreCompleto());
 }

 void AgregarParticipante()
 {
    console.writeline("Ingrese el Nombre del Evento al que desea agregar un Participante");
    string nombreEvento = console.readline();

    list <Evento> eventosEncontrados = new list <Evento>();
    foreach (Evento evento in eventos)
    {
        if(evento.Nombre.Contains(nombreEvento))
        {
            eventosEncontrados.add(evento);
        }
    }
 }

 void EventosHoy()
 {
    string fechaHoy = DateTime.Now.ToString("yyyy-MM-dd");
    foreach (Evento evento in eventos)
    {
        if (evento.fecha.ToString("yyyy-MM-dd") == fechaHoy)
        {
            MostrarEvento(evento);
        }
    }
 }

 void Menu()
 {
    
    Console.WriteLine("1. Crear Evento");
    Console.WriteLine("2. Listar Eventos");
    Console.WriteLine("3. Buscar Evento");
    Console.WriteLine("4. Agregar Participante a Evento");
    Console.WriteLine("5. Mostrar Eventos de Hoy");
    Console.WriteLine("6. Salir");
    Console.Write();
 }
 
MostrarMenu()
 {
    Console.WriteLine("Seleccione una opción:");
    int opcion = int.parse(Console.ReadLine());
    while (opcion != 6)
    {
        case 1:
            CrearEvento();
            break;
        case 2:
            ListarEventos();
            break;
        case 3:
            BuscarEvento();
            break;
        case 4:
            AgregarParticipante();
            break;
        case 5:
            EventosHoy();
            break;
        case 6:
            Console.WriteLine("Saliendo del programa...");
            return;
        default:
            Console.WriteLine("Opción inválida. Intente nuevamente.");
            break;
    }
    MostrarMenu();
    console.WriteLine("Seleccione una opción:");
    opcion = int.parse(Console.ReadLine());

 }