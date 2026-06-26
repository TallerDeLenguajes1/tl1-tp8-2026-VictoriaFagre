
using System;
using CalculadoraHistorial;

Calculadora miCalculadora = new Calculadora();
string pregu;
do
{
    bool valido;
    double num;
    string aux;
    do
    {
        Console.WriteLine("Ingrese un número para realizar operaciones:");
        aux = Console.ReadLine();

        valido = double.TryParse(aux ,out num);
    } while (!valido);

    int opcion; 
    do
    {
        Console.WriteLine("----------------MENÚ INTERACTIVO-----------------");
        Console.WriteLine("||ELEGIR UNA OPCIÓN||:");
        Console.WriteLine("1: Sumar");
        Console.WriteLine("2: Resta");
        Console.WriteLine("3: Multiplicar");
        Console.WriteLine("4: Dividir");
        Console.WriteLine("5: Mostrar historial");

        aux = Console.ReadLine();
        
        valido = int.TryParse(aux, out opcion);
    }while(!valido);

    int i = 0;
    switch (opcion)
    {
        case 1:
            miCalculadora.Sumar(num);
        break;

        case 2:
            miCalculadora.Restar(num);
        break;

        case 3:
            miCalculadora.Multiplicar(num);
        break;

        case 4:
            miCalculadora.Dividir(num);
        break;

        case 5:
            foreach (Operacion op in miCalculadora.Historial){Console.WriteLine($"Operacion{i++}:"+op.Resultado);}
        break;
    }

    Console.WriteLine("¿Quiere seguir haciendo operaciones?");
    pregu = Console.ReadLine();

}while(pregu == "si" || pregu == "Si");


//no sirve de nada poner un if ya que ya terminó de operar y pregu = si
Console.WriteLine($"Resultado de operaciones acumuladas: {miCalculadora.Resultado}");
miCalculadora.Limpiar();