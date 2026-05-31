//Control de sistema de ventas de entradas

Random rnd = new Random();

int cantSol = 0;
float dineroSol = 0;
int cantSombra = 0;
float dineroSombra = 0;
int cantPreferencial = 0;
float dineroPreferencial = 0;
int localidadOpcion = 0;
int cantEntradas = 0;
string nombreLocalidad = "";
float precioEntrada = 0;

string continuar = "S";

Console.WriteLine("--- SISTEMA DE CONTROL DE VENTAS ---");
Console.WriteLine("Partido: Costa Rica vs México (Estadio Nacional)\n");

while (continuar.Trim().ToUpper() == "S")  //Trimeamos el espacio y convertimos a mayuscula para evitar errores de tipeo

{
    


    // 1. Lectura de datos básicos
    Console.Write("Ingrese la cédula del comprador: ");
    string cedula = Console.ReadLine();

    Console.Write("Ingrese el nombre del comprador: ");
    string nombre = Console.ReadLine();

    // 2. Lectura y validación de la Localidad
    while (true)
    {
        Console.WriteLine("\nLocalidades disponibles:");
        Console.WriteLine("1 - Sol Norte/Sur");
        Console.WriteLine("2 - Sombra Este/Oeste");
        Console.WriteLine("3 - Preferencial");
        Console.Write("Seleccione la localidad (1, 2 o 3): ");

        if (int.TryParse(Console.ReadLine(), out localidadOpcion) && (localidadOpcion >= 1 && localidadOpcion <= 3))
        {
            break; // Dato válido, sale del ciclo de validación
        }
        Console.WriteLine("[Error] Opción inválida. Debe elegir 1, 2 o 3.");
    }

    // 3. Lectura y validación de la cantidad de entradas (Máximo 4)
    
    while (true)
    {
        Console.Write("Ingrese la cantidad de entradas (Máximo 4): ");
        if (int.TryParse(Console.ReadLine(), out cantEntradas) && (cantEntradas >= 1 && cantEntradas <= 4))
        {
            break; // Dato válido
        }
        Console.WriteLine("[Error] Un cliente solo puede comprar entre 1 y 4 entradas.");
    }

    // 4. Procesamiento de datos según la localidad elegida y actualización de estadísticas
    switch (localidadOpcion)
    {
        case 1:
            nombreLocalidad = "Sol Norte/Sur";
            precioEntrada = 10500;
            cantSol += cantEntradas;
            dineroSol += (cantEntradas * precioEntrada);
            break;

        case 2:
            nombreLocalidad = "Sombra Este/Oeste";
            precioEntrada = 20500;
            cantSombra += cantEntradas;
            dineroSombra += (cantEntradas * precioEntrada);
            break;

        case 3:
            nombreLocalidad = "Preferencial";
            precioEntrada = 25500;
            cantPreferencial += cantEntradas;
            dineroPreferencial += (cantEntradas * precioEntrada);
            break;
    }

    // 5. Cálculos financieros de la venta actual
    float subtotal = cantEntradas * precioEntrada;
    float cargosServicio = cantEntradas * 1000;
    float totalPagar = subtotal + cargosServicio;

    // Número entero entre 0 y 100000  NOTA: Es la primera vez que lo uso
    int numero = rnd.Next(0, 100000);
    Console.WriteLine("Entero aleatorio: " + numero);

    // 6. Despliegue del desglose de la venta actual
    Console.WriteLine("\n========================================");
    Console.WriteLine("          DETALLE DE LA FACTURA          ");
    Console.WriteLine("========================================");
    Console.WriteLine($"Número de Factura:    {numero}");
    Console.WriteLine($"Cédula:               {cedula}");
    Console.WriteLine($"Nombre Comprador:     {nombre}");
    Console.WriteLine($"Localidad:            {nombreLocalidad}");
    Console.WriteLine($"Cantidad de Entradas: {cantEntradas}");
    Console.WriteLine($"Subtotal:             {subtotal} colones");
    Console.WriteLine($"Cargos por Servicio:  {cargosServicio} colones");
    Console.WriteLine($"Total a pagar:        {totalPagar} colones");
    Console.WriteLine("========================================\n");

    // Preguntar al usuario si desea continuar registrando ventas
    Console.Write("¿Desea ingresar otra venta? (S/N): ");
    continuar = Console.ReadLine();
}

// 7. Despliegue de Estadísticas Finales (Fuera del ciclo principal)
Console.WriteLine("\n########################################");
Console.WriteLine("          ESTADÍSTICAS GENERALES         ");
Console.WriteLine("########################################");
Console.WriteLine($"Cantidad Entradas Localidad Sol Norte/Sur:       {cantSol}");
Console.WriteLine($"Acumulado Dinero Localidad Sol Norte/Sur:       {dineroSol} colones");
Console.WriteLine("----------------------------------------");
Console.WriteLine($"Cantidad Entradas Localidad Sombra Este/Oeste:   {cantSombra}");
Console.WriteLine($"Acumulado Dinero Localidad Sombra Este/Oeste:   {dineroSombra} colones");
Console.WriteLine("----------------------------------------");
Console.WriteLine($"Cantidad Entradas Localidad Preferencial:       {cantPreferencial}");
Console.WriteLine($"Acumulado Dinero Localidad Preferencial:       {dineroPreferencial} colones");
Console.WriteLine("########################################");

Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();










