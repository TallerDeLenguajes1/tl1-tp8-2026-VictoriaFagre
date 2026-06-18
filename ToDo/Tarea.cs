namespace ToDo;
public class Tarea{
    public int TareaID {get; set;}
    public string Descripcion {get;set;}
    public int Duracion{get;set;} //validar que esté entre 10 y 100
    //Puedes añadir un constructor y métodos auxiliares si los necesitas
}

//el parámetro T se sustituye por el tipo específico: string, int,etc.