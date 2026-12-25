//Variables globales del resumen: se acumulan durante toda la ejecucion del programa

int operaciones = 0; // Cuenta cuantas expediciones se han cobrado
double recaudacion = 0; // Suma de los totales finales de todas las expediciones
double importeMasCaro = 0;// Mayor total final registrado hasta ahora
string clienteMasCaro = "";//Responsable de esa expedicion mas cara
bool salir = false;// Bandera que controla el bucle del menu principal



string [] nombresExpediciones = {"El Santuario Olvidado", "El Templo del Tiempo", "La camara de los Sabios"};
double[] preciosExpediciones = {50, 55, 60};

string[] nombresExtras = {"Ayuda del explorador", "Tiempo adicional", "Reliquia del templo"};
double[] preciosExtras = {5, 8, 7};

string [] nombresModalidades = {"Estandar", "Especial"};
double[]  recargos = {0, 10};



int [,] informe = new int [3, 2];
List <string> historialNombres = new List<string>();
List <double> historialTotales = new List<double>();
Dictionary <int, string> justificantes = new Dictionary<int, string>();
string[] dias = {"Lunes", "Martes","Miercoles","Jueves","Viernes","Sabado","Domingo"};
bool[,] ocupadas = new bool[7, 3];


// Bucle del menú principal: se repite hasta que el usuario elige 0 (salir pasa a true)
while (salir == false)
{

Console.WriteLine("=========================");
Console.WriteLine("    EL CRONOMETRO ROTO   ");
Console.WriteLine("=========================");

Console.WriteLine("MENU PRINCIPAL");
Console.WriteLine("1.Nueva expedicion");
Console.WriteLine("2.Resumen de actividad");
Console.WriteLine($"3.Historial");
Console.WriteLine("4.Informe de actividad");
Console.WriteLine("5.Reservas");
Console.WriteLine("0.Salir");

Console.Write("¿Que opcion escogera?");
int opcion = int.Parse(Console.ReadLine());

// Según la opción: 1 = nueva expedición, 2 = resumen, 0 = salir
switch (opcion)
{
    case 1:
    // Pedir nombre del responsable: se repite mientras se deje vacío
    string Nombre = LeerTextoObligatorio("Nombre del participante:");

// Validar número de participantes: solo se acepta entre 2 y 6
    int numeroparticipantes = 0;
    while (numeroparticipantes < 2 || numeroparticipantes > 6)
    {
    Console.Write("Numero de participantes (2-6):");
    numeroparticipantes = int.Parse(Console.ReadLine());
    if (numeroparticipantes >= 2 && numeroparticipantes <= 6)
    {
        Console.WriteLine("Registro completado de los participantes");
    }
    else
    {
        Console.WriteLine("ERROR:Numero de participantes inconrrecto");
    }
    }

// Elegir expedición (1-3): se repite hasta que la opción sea válida
    int expedicion = 0;

    while(expedicion < 1 || expedicion > 3)
    {
    Console.WriteLine("==== ELIGE TU EXPEDICION ====");
    Console.WriteLine("1. El Santuario Olvidado - 50€ ");
    Console.WriteLine("2. El Templo del Tiempo - 55 € ");
    Console.WriteLine("3. La camara de los Sabios - 60€ ");

    Console.Write("Seleccione su expedicion:");
    expedicion = int.Parse(Console.ReadLine());

    if(expedicion >= 1 && expedicion <= 3)
    {
        Console.WriteLine("Expedicion elegida");
    }
    else
    {
        Console.WriteLine("ERROR: Se ha equivocado con la aventura");
    }
    }

// Variables de extras: las banderas evitan contratar el mismo extra dos veces
// cantidadExtra cuenta cuántos se han elegido y precioExtra acumula su coste
    bool ayudaElegida = false;
    bool tiempoElegido = false;
    bool reliquiaElegida = false;
    int cantidadExtra = 0;
    double precioExtra = 0;
    int opcionExtra = -1;

    
    
        Console.Write("Desea añadir una opcion extra para mejorar su aventura (SI /NO)");
        string respuestausuario = Console.ReadLine();

// Si el usuario quiere extras, se muestra el menú de extras hasta que escriba 0
    if (respuestausuario?.ToUpper() == "SI")
    {
        while(opcionExtra != 0)
        {
            Console.WriteLine("==== DESEA ELEGIR ALGUN EXTRA PARA SU AVENTURA ===");
            Console.WriteLine("1. Ayuda del explorador - 5€ ");
            Console.WriteLine("2. Tiempo adicional - 8€ ");
            Console.WriteLine("3. Reliquia del templo - 7€ ");
            Console.WriteLine("0.Terminar");

        Console.Write("Seleccione su extra:");
        opcionExtra = int.Parse(Console.ReadLine());
        switch (opcionExtra)
        {
            case 1:
            // Si ya está contratado se avisa; si no, se marca, se suma 1 al contador y su precio (5€)
            if (ayudaElegida)
            {
                Console.WriteLine("Ya has contratado este servicio");
            }
            else 
            {
                ayudaElegida = true;
                cantidadExtra++;
                precioExtra = precioExtra + 5;
                
            }
            break;
            
            case 2:
            // Igual que el anterior: tiempo adicional (8€), solo una vez
            if(tiempoElegido)
            {
                Console.WriteLine("Ya has contratado este servicio");
            }
            else
            {
                tiempoElegido = true;
                cantidadExtra++;
                precioExtra = precioExtra + 8;
            }
            break;

            case 3:
            // Igual que el anterior: reliquia del templo (7€), solo una vez
            if (reliquiaElegida)
            {
                Console.WriteLine("Ya has contratado este servicio");
            }
            else
            {
                reliquiaElegida = true;
                cantidadExtra++;
                precioExtra = precioExtra + 7;

            }
            break;

            case 0:
            // Termina la selección de extras (el while se corta porque opcionExtra vale 0)
            if (opcionExtra == 0)
            {
                Console.WriteLine("Has terminado de elegir extras");
            }
            break;

            default:
            // Cualquier otro número es inválido y no se añade ningún extra
            Console.WriteLine("Opcion invalida, no se asigna extra");
            break;
            }
            Console.WriteLine($"Extras elegidos: {cantidadExtra}");
            Console.WriteLine($"Importe: {precioExtra}");
            }
        
    } 
    else
    {
        Console.WriteLine("Pues vuestra aventura comenzara en breve");
    }   
    
    // Asignar el nombre y el precio base según la expedición elegida (50€, 55€ o 60€)
    double precioBase = 0 ;
    string nombreExpedicion = "";
    switch (expedicion)
    {
        case 1:
        Console.WriteLine("Expedicio elegido: El Santuario Olvidado");
        precioBase = 50;
        nombreExpedicion = "El Santuario Olvidado";
        Console.WriteLine($"Precio base: {precioBase}");
        break;

        case 2:
        Console.WriteLine("Expedicio elegido: El Templo del Tiempo");
        precioBase = 55;
        nombreExpedicion = "El Templo del Tiempo";
        Console.WriteLine($"Precio base: {precioBase}");
        break;

        case 3:
        Console.WriteLine("Expedicio elegido: La camara de los Sabios");
        precioBase = 60;
        nombreExpedicion = "La camara de los Sabios";
        Console.WriteLine($"Precio base: {precioBase}");
        break;
    }

// Elegir modalidad: Estándar (0€) o Especial (10€), se repite hasta que sea válida
    int modalidad = 0 ;
    double preciomodalidad = 0;

    Console.WriteLine("---- MODALIDADES ----");
    Console.WriteLine("1.Estandar - 0€");
    Console.WriteLine("2.Especial - 10€");

    
    while (modalidad < 1 || modalidad > 2)
    {
    Console.Write("¿Que modalidad desea hacer:");
    modalidad = int.Parse(Console.ReadLine());

        if (modalidad == 1)
        {
            preciomodalidad = 0;
        }
        else if (modalidad == 2)
        {
            preciomodalidad = 10;
        }
        else{
            Console.WriteLine("ERROR:modalidad no existen");
        }
    }

    // Subtotal = precio base + extras + modalidad
    double PrecioTotal = precioBase + precioExtra + preciomodalidad;

    // Subtotal = precio base + extras + modalidad
    double descuento = 0;
    if (PrecioTotal >= 70  )
    {
        descuento = PrecioTotal * 0.10;
    }
    double totalFinal = PrecioTotal - descuento;

// Mostrar el desglose del precio antes de cobrar
    Console.WriteLine("---- DESGLOSE ----");
    Console.WriteLine($"Precio base: {precioBase}€");
    Console.WriteLine($"Extras: {precioExtra}€");
    Console.WriteLine($"Modalidad: {preciomodalidad} €");
    Console.WriteLine($"Subtotal:{PrecioTotal} €");
    Console.WriteLine($"Descuento: {descuento} €");
    Console.WriteLine($"TOTAL FINAL: {totalFinal}€");
    Console.WriteLine();

// Cobro: se pide dinero hasta que cubra el total final
    double dineroEntregado = 0;
    while (dineroEntregado < totalFinal)
    {
        Console.WriteLine("Dinero entregado:");
        dineroEntregado = double.Parse(Console.ReadLine());

        if (dineroEntregado < totalFinal )
        {
            Console.WriteLine("ERROR: Falta dinero");
        }
    }
    double cambio = dineroEntregado - totalFinal;

// Actualizar las estadísticas del resumen (nº de operaciones, ingresos y expedición más cara)
    operaciones = operaciones + 1;
    recaudacion = recaudacion + totalFinal;

    if (totalFinal > importeMasCaro)
    {
        importeMasCaro = totalFinal;
        clienteMasCaro = Nombre;
    }
    
// Imprimir el recibo final con todos los datos de la operación
    Console.WriteLine("==== RECIBO ====");
    Console.WriteLine($"Operacion nº: {operaciones} ");
    Console.WriteLine($"Responsable: {Nombre}");
    Console.WriteLine($"Participantes: {numeroparticipantes}");
    Console.WriteLine($"Expedicion: {nombreExpedicion}");
    Console.WriteLine("Extras:");

// Listar los extras contratados; si no hay ninguno, se indica "Ninguno"
    if (cantidadExtra == 0)
    {
        Console.WriteLine("Ninguno");
    }
    if (ayudaElegida)
    {
        Console.WriteLine("Ayuda del explorador");
    }
    if (tiempoElegido)
    {
        Console.WriteLine("Tiempo adicional");
    }
    if (reliquiaElegida)
    {
        Console.WriteLine(" Reliquia elegida ");
    }

    if (modalidad == 1)
    {
        Console.WriteLine($"Modalidad: Estandar ");
    }
    else 
    {
        Console.WriteLine($"Modalidad: Especial ");
    }

        Console.WriteLine("--- DETALLES DEL PAGO ---");
        Console.WriteLine($"Subtotal: {PrecioTotal}€");
        Console.WriteLine($"Descuento: - {descuento}€");
        Console.WriteLine($"Total Final: {totalFinal}€");
        Console.WriteLine($"Dinero entregado: {dineroEntregado}€");
        Console.WriteLine($"Cambio: {cambio}€");

    break;

    case 2:
        Console.WriteLine("==== RESUMEN DE LA ACTIVIDAD ====");

    // Si aún no se ha cobrado ninguna expedición, no hay datos que mostrar
        if (operaciones == 0)
        {
            Console.WriteLine("Todavia no hay actividad");
        }
        else
        {
        // Precio medio = ingresos totales / número de expediciones
            double precioMedio = recaudacion / operaciones;

            Console.WriteLine($"Expediciones realizadas: {operaciones} ");
            Console.WriteLine($"Ingresos totales: {recaudacion} €");
            Console.WriteLine($"Precio medio: {precioMedio} €");
            Console.WriteLine ($"Expedicion mas cara: {importeMasCaro} €");
            Console.WriteLine($"Cliente de la expedicion mas cara: {clienteMasCaro}");
        }
    break;

     case 3:
        //Bucle que muestra cuantas salas hay disponibles de cada dia de la semana
        Console.WriteLine("Historial pendiente");
    break;

    case 5:
        for (int d = 0; d < dias.Length; d++)
            {
                Console.WriteLine($"{dias[d]}: {ContarLibres(ocupadas, d)} salas disponibles");
            }
        
        int diaReserva = LeerOpcion("Dia (1 = Lunes, 2 = Martes, 3 = Miercoles, 4 = Jueves, 5 = Viernes, 6 = Sabado, 7 = Domingo):", 1, 7) - 1;
        int salaReservada = ElegirExpedicion(nombresExpediciones, preciosExpediciones);
        Reservar(ocupadas, diaReserva, salaReservada);

    break;

    case 4:
        MostrarInforme(informe, nombresExpediciones, nombresModalidades);
    break;

    case 0:
    // Poner salir a true para que el while termine, y mostrar el resumen final
    salir = true;
    Console.WriteLine("Gracias por visitar El Cronometro Roto");

    Console.WriteLine("Operaciones realizadas: " + operaciones);
    Console.WriteLine("Ingresos totales: " + recaudacion + "€");
    break;

    default:
    // Si la opción no es 0, 1 ni 2, se avisa y el menú se vuelve a mostrar
    Console.WriteLine("Opción de menú inválida.");
    break;

    }
}

//-METODOS DE LECTURA---
static string LeerTextoObligatorio (string mensaje)
{
    string texto = "";
    while (texto.Trim() == "")
    {
     Console.Write(mensaje); 
     texto = Console.ReadLine() ?? "";

     if (texto.Trim() == "")
        {
            Console.WriteLine("NO se ha escrito nada");
        }  
    }
    return texto;

}

static int LeerOpcion (string mensaje, int minimo, int maximo)
{
    int opcion = minimo - 1 ;

    while (opcion < minimo || opcion > maximo)
    {
        Console.Write(mensaje);
        opcion = int.Parse(Console.ReadLine());

        if (opcion < minimo || opcion > maximo)
        {
            Console.WriteLine("ERROR: opción fuera de rango");
        }

    }
    return opcion;
}

static void MostrarMenu()
{
Console.WriteLine("=========================");
Console.WriteLine("    EL CRONOMETRO ROTO   ");
Console.WriteLine("=========================");

Console.WriteLine("MENU PRINCIPAL");
Console.WriteLine("1.Nueva expedicion");
Console.WriteLine("2.Resumen de actividad");
Console.WriteLine($"3.Historial");
Console.WriteLine("4.Informe de actividad");
Console.WriteLine("5.Reservas");
Console.WriteLine("0.Salir");

}

static double LeerDinero(double totalApagar)
{
    double dinero = 0;

    while (dinero < totalApagar){
        Console.WriteLine($"Importe a pagar: {totalApagar}€. Introduzca el dinero:");
        dinero = double.Parse(Console.ReadLine());

    if(dinero < totalApagar)
        {
        Console.WriteLine($"ERROR: Faltan {totalApagar - dinero}€.");
            
        }
    }
    
    return dinero;
}

static int ElegirExpedicion (string [] nombreExpediciones, double[] preciosExpediciones)
{
    for (int i = 0; i < nombreExpediciones.Length; i++)
    {
        Console.WriteLine($"{i + 1}- {nombreExpediciones[i]}: {preciosExpediciones[i]}€");
        
    }
    int opcionElegida = LeerOpcion("Seleccione su expedicion:", 1, nombreExpediciones.Length);
    return opcionElegida - 1;

}

static List<int>GestionarExtras(string[] nombresExtras , double[] preciosExtras)
{
    List<int> seleccion = new List<int>();

    int opcion = -1;

    while(opcion != 0)
    {
        for (int i = 0; i < nombresExtras.Length; i++)
        {
            Console.WriteLine($"{i + 1} {nombresExtras[i]} {preciosExtras[i]} ");
        }
        Console.WriteLine("Pulse 0 para terminar");
        opcion= LeerOpcion("Selecione un extra:", 0, nombresExtras.Length);

    if (opcion >= 1 && opcion <= nombresExtras.Length)
        {
           int indice = opcion -  1;

        if (seleccion.Contains(indice))
            {
                seleccion.Remove(indice);
             Console.WriteLine($"Extra:{nombresExtras[indice]} eliminado");
            }
            else
            {
                seleccion.Add(indice);
            Console.WriteLine($"Extra:{nombresExtras[indice]} añadido");
            }
        }

        double totalExtras = 0;
        for (int i = 0; i < seleccion.Count; i++)
        {
            totalExtras += preciosExtras[seleccion[i]];
        }
        Console.WriteLine($"Extras seleccionados: {seleccion.Count}");
        Console.WriteLine($"Total provisional: {totalExtras}€");
    }
    return seleccion;
}

static string GenerarJustificante(int numOperacion, string nombreResponsable, string expedicion, List<int> extrasIndices,string[] nombresExtras,string modalidad, double totalFinal, double cambio)
{
    string justificante = "";

    justificante += $"--- JUSTIFICANTE Nº {numOperacion} ---\n";
    
    justificante += $"Responsable: {nombreResponsable}\n";
    
    justificante += $"Expedicion: {expedicion}\n";
    
    justificante += $"Modalidad: {modalidad}\n";
    
    justificante += $"Total: {totalFinal}\n";
    
    justificante += $"Cambio: {cambio}\n";

    justificante += $"Extra:\n";

    if (extrasIndices.Count == 0)
    {
        justificante += "NINGUNO\n";
    }
    else
    {
        for(int i = 0; i < extrasIndices.Count; i++)
        {
            justificante += $" {nombresExtras[extrasIndices[i]]}\n";
        }
    }

return justificante;
}

static double calcularTotal(double precioBase, double totalExtras, double precioModalidad)
{
    double subtotal = 0;
    double descuento = 0;
    subtotal = precioBase + totalExtras + precioModalidad;

    if (subtotal >= 70)
    {
        descuento = subtotal * 0.10;
    }
    
    double totalfinal = subtotal - descuento;
    return totalfinal;
}

static int ElegirModalidad (string [] nombres, double [] recargos)
{
    for (int i = 0; i < nombres.Length; i++)
    {
        Console.WriteLine($"{i + 1}- {nombres[i]} {recargos[i]}");
    }

    int opcionElegida = LeerOpcion("Seleccione su modalidad:", 1, nombres.Length);

    return opcionElegida - 1 ;
}

static int ContarLibres (bool[,] ocupadas, int dia)
{
    int libres = 0;

    for (int i = 0; i < ocupadas.GetLength(1); i++)
    {
        if (!ocupadas [dia, i] )
        {
            libres++;
        }
    }
    return libres;

}

static void Reservar(bool[,] ocupadas, int dia, int sala)
{
    if (ocupadas [dia, sala] )
    {
        Console.WriteLine("Esa sala ya esta reservada ese dia");
    }
    else
    {
        ocupadas [dia, sala] = true;
        Console.WriteLine("Reserva realizada");
    }
}

static void MostrarInforme(int[,] informe, string[] expediciones, string[] modalidades)
{
    int totalSesion = 0;

    for(int f = 0; f < informe.GetLength(0); f++)
    {
        int totalFIla = 0;
        Console.WriteLine(expediciones[f]);

        for ( int h = 0; h < informe.GetLength(1); h++)
        {
            Console.WriteLine($"{modalidades [h]}: {informe [f, h]}");
            totalFIla += informe[f, h];
        }
        Console.WriteLine($"Total: {totalFIla}");
        totalSesion += totalFIla;
    }

    for (int c= 0; c < informe.GetLength(1); c++)
    {
        int totalColumna = 0;

        for (int f = 0; f < informe.GetLength(0); f++)
        {
            totalColumna += informe[f, c];
        }

        Console.WriteLine($"Total {modalidades[c]}: {totalColumna}");        
    }
    Console.WriteLine($"Total de la sesion: {totalSesion}");
}