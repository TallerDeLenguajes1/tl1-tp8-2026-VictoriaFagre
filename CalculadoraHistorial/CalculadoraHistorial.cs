using System;
namespace CalculadoraHistorial;
public class Calculadora{
    private double dato;
    List<Operacion> historial = new List<Operacion>();

    //Propiedades
    public double Resultado
    {
        get => dato;
    }
    public IReadOnlyList<Operacion> Historial
    {
        get => historial.AsReadOnly();
    }
    //Métodos
    public void Sumar(double termino)
    {
        Operacion suma = new Operacion(dato,termino,TipoOperacion.Suma);
        historial.Add(suma);
        dato = suma.Resultado;
    }
    public void Restar(double termino)
    {
        Operacion resta = new Operacion(dato,termino,TipoOperacion.Suma);
        historial.Add(resta);
        dato = resta.Resultado;
    }
    public void Multiplicar(double termino)
    {
        Operacion multiplicar = new Operacion(dato,termino,TipoOperacion.Suma);
        historial.Add(multiplicar);
        dato = multiplicar.Resultado;
    }
    public void Dividir(double termino)
    {
        if (termino != 0)
        {
            Operacion dividir = new Operacion(dato,termino,TipoOperacion.Suma);
            historial.Add(dividir);
            dato = dividir.Resultado;
        }
        else
        {
            Console.WriteLine("No se puede dividir en 0");
        }
    }
    public void Limpiar()
    {
        Operacion limpiar = new Operacion(dato, 0, TipoOperacion.Limpiar);
        historial.Add(limpiar);
        dato = limpiar.Resultado;
    }

}
    





