# Anotaciones de Tp 8
*Utilicé funciones como concepto de C para poder usar una interfaz de opciones con switch*
**Buenas prácticas:**
*Usar el .toLower() para que reconozca tantos frases o descripciones que son comparadas asi estén en un mismo estado, todo en minuscula.*
*Obviamente hay cosas que ya no dependen de los Upper o Lower case, si no de las tildes, comas,etc.*
*Fuera de eso, tratar de usar el trim() para sacar espacios en el momento de comparar, ya que los espacios cuentan como caracteres.*

## Respecto a listas:
*Siempre se intuye que las listas a las cuales no le voy pasando nodos de otra lista o cargando de forma progresiva , apuntan a null al ser creados. Lo mismo cuando uso una clase instanciada auxiliar(sin new ni nada) para ir tomando todo lo agregado a un nodo creado dentro de una lista y usar esos valores para ser agregados o quitados de la lista actual.*

**Ej: Tarea tareaABuscar = null;**
**tareaAMover = T;**
**tareasRealizadas.Add(tareaAMover);**
**tareasPendientes.Remove(tareaAMover);**
