
using CalculadoraHistorial;
public class Operacion
{
    private double resultadoAnterior; //Almacena el resultado previo al cálculo actual
    private double nuevoValor; //El valor con el que se opera sobre resultadoAnterior
    private TipoOperacion operacion; 

    public Operacion(double anterior, double nuevo, TipoOperacion op)
    {
        resultadoAnterior = anterior;
        nuevoValor = nuevo;
        operacion = op;
    }

    //Propiedad pública para acceder al nuevo valor utilizado en la operación
    public double NuevoValor
    {
        get=> nuevoValor;
    }

    public double Resultado
    {
        //La lógica para calcular o devolver el resultado
        get{
            switch (operacion)
            {
                case TipoOperacion.Suma:
                    return resultadoAnterior+nuevoValor;
                case TipoOperacion.Resta:
                    return resultadoAnterior-nuevoValor;
                case TipoOperacion.Multiplicacion:
                    return resultadoAnterior*nuevoValor;
                case TipoOperacion.Division:
                    if(nuevoValor != 0) return resultadoAnterior/nuevoValor;
                    else return resultadoAnterior; //en el peor de los casos retorna el resultadoAnterior
                    //por no haber hecho la operación
                case TipoOperacion.Limpiar:
                    return 0;
                default: 
                    return resultadoAnterior;
            }
        }
    }

    //constructor u otros métodos necesarios para inicializar y gestionar la operación
}

public enum TipoOperacion
{
    Suma,
    Resta,
    Multiplicacion,
    Division,
    Limpiar //representa la acción de borrar el resultado actual o el historial
}