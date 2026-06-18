using System;
using System.Collections.Generic;
using ToDo;

Random aleatorio = new Random(); // Creo la referencia al objeto
int N = aleatorio.Next(1,5); // El objeto genera el número

List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();

int opcion;
bool validoMenu;
do
{
    do{
        Console.WriteLine("----------------MENÚ INTERACTIVO-----------------");
        Console.WriteLine("||ELEGIR UNA OPCIÓN||:");
        Console.WriteLine("1: Crear Tareas");
        Console.WriteLine("2: Mover a tareas realizadas");
        Console.WriteLine("3: Buscar tareas por descripción");
        Console.WriteLine("4: Mostrar tareas");
        Console.WriteLine("5: Salir del programa");

        string opcionAux = Console.ReadLine();
        validoMenu = int.TryParse(opcionAux,out opcion);
    }while(!validoMenu || opcion < 1 || opcion > 5);

    switch (opcion)
    {
        case 1:
            crearTarea();
        break;
        case 2:
            moverTarea();
        break;
        case 3:
            buscarTarea();
        break;
        case 4:
            mostrarTarea();
        break;
    }


} while (opcion != 5);

void crearTarea()
{
    Console.WriteLine("Cantidad de tareas aleatorias generadas: "+N);
    
    for (int i = 0; i < N; i++)
    {
        Tarea tarea = new Tarea();
        tarea.TareaID = i+1;
        Console.WriteLine($"Ingrese una descripción para la tarea {i+1}:");
        tarea.Descripcion = Console.ReadLine();

        int duracion;
        bool validoDuracion;
        do
        {
            Console.WriteLine($"Ingrese una duración válida de la tarea {i+1} (10-100):");
            string duracAux = Console.ReadLine();
            validoDuracion = int.TryParse(duracAux, out duracion);
        } while (!validoDuracion || duracion < 10 || duracion > 100);
        
        tarea.Duracion = duracion;
        tareasPendientes.Add(tarea);    
    }    
}


// List<Tarea> tareasRealizadas = new List<Tarea>();

void moverTarea()
{
    int id;
    string idAux;
    bool validoId;
    do
    {
        Console.WriteLine("Ingrese el id de la tarea a quitar:");
        idAux = Console.ReadLine();
        
        validoId = int.TryParse(idAux,out id);

    } while (!validoId || id < 1 || id > N);

    //siempre por defecto esta en nulo, hasta que encuentra su tarea
    Tarea tareaAMover = null;

    //Es como el buscar nodo, una vez encontrado deja de buscar
    foreach (Tarea T in tareasPendientes)
    {
        if (T.TareaID == id)
        {
            tareaAMover = T;
            break;
        }
    }

    if (tareaAMover != null)
    {
        tareasRealizadas.Add(tareaAMover);
        tareasPendientes.Remove(tareaAMover);
        Console.WriteLine($"¡La tarea {id} se movió con éxito!");
    }
}



void buscarTarea()
{
    Console.WriteLine("Ingrese una descripción para ser buscada:");
    string descrip = Console.ReadLine();
    Tarea tareaABuscar = null;
    foreach (Tarea T in tareasPendientes)
    {
        // ToLower y Trim para que la búsqueda no falle por mayúsculas o espacios
        if (T.Descripcion.Trim().ToLower() == descrip.Trim().ToLower())
        {
            tareaABuscar = T;
            break;
        }
    }

    if (tareaABuscar != null)
    {
        Console.WriteLine($"La tarea: ''{tareaABuscar.Descripcion}''¡se encontró con éxito!");
    }
}

void mostrarTarea()
{
    if (tareasPendientes.Count == 0) Console.WriteLine("Ninguna.");
    foreach (Tarea T in tareasPendientes)
    {
        Console.WriteLine($"Tarea pendiente: ID:[{T.TareaID}] - Descripción: {T.Descripcion} - Duración: {T.Duracion} min");
    }

    if (tareasRealizadas.Count == 0) Console.WriteLine("Ninguna.");
    foreach (Tarea T in tareasRealizadas)
    {
        Console.WriteLine($"Tarea realizada: ID:[{T.TareaID}] - Descripción: {T.Descripcion} - Duración:{T.Duracion} min");
    }
}