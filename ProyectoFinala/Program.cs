using System;



using System.Collections.Generic;



using System.Linq;



using System.Threading;



namespace ConsoleApp1



{



    internal class Program



    {



        static void Main(string[] args)



        {



            Console.Title = "Simulación del Sistema Contra Incendios - Edificio";



            Edificio edificio = new Edificio("Edificio Central", 4);



            edificio.PanelCentral.InicializarSensores();



            bool salir = false;



            while (!salir)



            {



                Console.Clear();



                Console.ForegroundColor = ConsoleColor.Cyan;



                Console.WriteLine("=== MENÚ DEL SISTEMA CONTRA INCENDIOS ===");



                Console.ResetColor();



                Console.WriteLine("1. Ver estado del edificio");



                Console.WriteLine("2. Iniciar monitoreo en tiempo real");



                Console.WriteLine("3. Activar alarma manualmente");



                Console.WriteLine("4. Reiniciar sistema");



                Console.WriteLine("5. Salir");



                Console.Write("\nSeleccione una opción: ");



                string opcion = Console.ReadLine();



                switch (opcion)



                {



                    case "1":



                        edificio.DibujarEdificio();



                        Console.WriteLine("\nPresione una tecla para volver al menú...");



                        Console.ReadKey();



                        break;







                    case "2":



                        IniciarMonitoreo(edificio);



                        break;







                    case "3":



                        ActivarAlarmaManual(edificio);



                        break;







                    case "4":



                        edificio.PanelCentral.ReiniciarSistema();



                        Console.WriteLine("\n Sistema reiniciado correctamente.");



                        Thread.Sleep(1500);



                        break;







                    case "5":



                        salir = true;



                        Console.WriteLine("\nSaliendo del sistema...");



                        Thread.Sleep(1000);



                        break;



                    default:



                        Console.ForegroundColor = ConsoleColor.Yellow;



                        Console.WriteLine("\n Opción no válida. Intente de nuevo.");



                        Console.ResetColor();



                        Thread.Sleep(1000);



                        break;



                }



            }



        }



        static void IniciarMonitoreo(Edificio edificio)



        {



            Console.Clear();



            Console.WriteLine("=== MONITOREO EN TIEMPO REAL ===");



            Console.WriteLine("Presione ESC para detener o 'M' para volver al menú...\n");



            bool continuar = true;



            while (continuar)



            {



                if (Console.KeyAvailable)



                {



                    var key = Console.ReadKey(true).Key;



                    if (key == ConsoleKey.Escape || key == ConsoleKey.M)



                        break;



                }



                edificio.PanelCentral.Monitorear();



                Thread.Sleep(2000);



            }



            Console.ForegroundColor = ConsoleColor.Yellow;



            Console.WriteLine("\nMonitoreo detenido. Regresando al menú principal...");



            Console.ResetColor();



            Thread.Sleep(1500);



        }



        static void ActivarAlarmaManual(Edificio edificio)



        {



            Console.Clear();



            Console.WriteLine("=== ACTIVAR ALARMA MANUAL ===");



            Console.Write($"Ingrese el número de piso (1 - {edificio.Pisos}): ");



            if (int.TryParse(Console.ReadLine(), out int piso) && piso >= 1 && piso <= edificio.Pisos)



            {



                edificio.PanelCentral.AlertaManual(piso);



            }



            else



            {



                Console.ForegroundColor = ConsoleColor.Yellow;



                Console.WriteLine(" Piso inválido.");



                Console.ResetColor();



            }



            Console.WriteLine("\nPresione una tecla para volver al menú...");



            Console.ReadKey();



        }



    }



    class Edificio



    {



        public string Nombre { get; set; }



        public int Pisos { get; set; }



        public PanelCentral PanelCentral { get; set; }



        public Edificio(string nombre, int pisos)



        {



            Nombre = nombre;



            Pisos = pisos;



            PanelCentral = new PanelCentral(this);



        }



        public void DibujarEdificio()



        {



            Console.Clear();



            Console.WriteLine($"=== {Nombre} ===");



            Console.WriteLine("Estado actual de sensores:\n");



            for (int i = Pisos; i >= 1; i--)



            {



                var datos = PanelCentral.ObtenerDatosPiso(i);



                string estado = datos.EnFuego ? " ALERTA" : " NORMAL";







                Console.ForegroundColor = datos.EnFuego ? ConsoleColor.Red : ConsoleColor.Green;



                Console.WriteLine($" Piso {i}: {estado} | Temp: {datos.Temperatura:0.0}°C | Humo: {datos.Humo:0.0}%");



                Console.ResetColor();



                Console.WriteLine(" ------------------------------------------------------");



            }



            Console.WriteLine(" Planta baja\n");



        }



    }



    class PanelCentral



    {



        private Edificio edificio;



        private Dictionary<int, PisoData> datosPorPiso = new Dictionary<int, PisoData>();



        private Random rnd = new Random();



        private const double TEMP_UMBRAL = 70.0;



        private const double HUMO_UMBRAL = 60.0;



        public PanelCentral(Edificio edificio)



        {



            this.edificio = edificio;



        }



        public void InicializarSensores()



        {



            for (int piso = 1; piso <= edificio.Pisos; piso++)



                datosPorPiso[piso] = new PisoData();



        }



        public void Monitorear()



        {



            Console.Clear();



            Console.WriteLine("=== MONITOREO EN TIEMPO REAL ===");



            Console.WriteLine("Presione 'M' para volver al menú.\n");







            for (int piso = edificio.Pisos; piso >= 1; piso--)
            {
                double temp = rnd.Next(20, 101);
                double humo = rnd.Next(0, 101);
                datosPorPiso[piso].Temperatura = temp;
                datosPorPiso[piso].Humo = humo;
                datosPorPiso[piso].EnFuego = (temp > TEMP_UMBRAL || humo > HUMO_UMBRAL);
                if (datosPorPiso[piso].EnFuego)
                    ActivarAlarma(piso, temp, humo);
                Console.ForegroundColor = datosPorPiso[piso].EnFuego ? ConsoleColor.Red : ConsoleColor.Green;
                Console.WriteLine($" Piso {piso}: Temp = {temp:0.0}°C | Humo = {humo:0.0}% " +
                 $"{(datosPorPiso[piso].EnFuego ? " FUEGO DETECTADO" : "Seguro")}");
                Console.ResetColor();
            }
            Console.WriteLine("\nSistema monitoreando edificio...");
        }
        private void ActivarAlarma(int piso, double temp, double humo)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n ALERTA: PISO {piso} EN RIESGO - Temp: {temp:0.0}°C | Humo: {humo:0.0}%");
            Console.ResetColor();
            LucesEstroboscopicas.Encender(piso);
            Sirena.Activar();
        }
        public void AlertaManual(int piso)
        {
            datosPorPiso[piso].EnFuego = true;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" ALERTA MANUAL ACTIVADA EN EL PISO {piso}");
            Console.ResetColor();
            LucesEstroboscopicas.Encender(piso);
            Sirena.Activar();
        }
        public void ReiniciarSistema()
        {
            foreach (var piso in datosPorPiso.Keys.ToList())
                datosPorPiso[piso] = new PisoData();
        }
        public PisoData ObtenerDatosPiso(int piso)
        {
            return datosPorPiso[piso];
        }
    }
    class PisoData
    {
        public double Temperatura { get; set; }
        public double Humo { get; set; }
        public bool EnFuego { get; set; }
    }
    static class LucesEstroboscopicas
    {
        public static void Encender(int piso)
        {
            Console.WriteLine($" Luces estroboscópicas encendidas en el piso {piso}.");
        }
    }
    static class Sirena
    {
        public static void Activar()
        {
            Console.WriteLine(" Sirena de alarma activada...");
            for (int i = 0; i < 2; i++)
            {
                Console.Beep(1000, 300);
                Console.Beep(800, 300);
            }
        }
    }
}