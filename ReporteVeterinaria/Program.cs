using System;

class Program
{
    static void Main()
    {
        string tipoMascota = "perro";
        int edad = 7;
        bool vacunado = false;
        string motivo = "cirugia";

        string etapa;
        if (edad <= 1)
            etapa = "Cachorro";
        else if (edad <= 6)
            etapa = "Joven";
        else
            etapa = "Adulto";

        string estadoVacunacion;
        if (!vacunado)
            estadoVacunacion = "ALERTA: vacunación urgente requerida";
        else
            estadoVacunacion = "Vacunación al día";

        double costoBase = 0;
        double descuento = 0;

        if (motivo == "consulta")
            costoBase = 50000;
        else if (motivo == "vacuna")
            costoBase = 80000;
        else if (motivo == "cirugia")
        {
            costoBase = 280000;
            descuento = 0.15;
        }

        double costoFinal = costoBase - (costoBase * descuento);

        Console.WriteLine("=== Reporte de Atención Veterinaria ===");
        Console.WriteLine($"Mascota: {tipoMascota} | Edad: {edad} años | Etapa: {etapa}");
        Console.WriteLine($"Estado de vacunación: {estadoVacunacion}");
       Console.WriteLine($"Motivo: {motivo} | Costo base: ${costoBase.ToString("N0").Replace(",", ".")}");
Console.WriteLine($"Descuento: {descuento * 100}% | Costo final: ${costoFinal.ToString("N0").Replace(",", ".")}");
        Console.WriteLine("Recomendación: Reposo por 5 días, evitar ejercicio intenso");
    }
}
