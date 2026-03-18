using TemperaturaAdapter;

public class Program
{
    static void Main()
    {
        SensorKelvin sensorKelvin = new SensorKelvin(89.7);

        KelvinAdapter kelvinAdapter = new KelvinAdapter(sensorKelvin);

        ISensorTemperatura sensor1 = kelvinAdapter;
        Console.WriteLine($"Sensor 1: {sensor1.obterCelsius():F1}°CE");
    }
}
