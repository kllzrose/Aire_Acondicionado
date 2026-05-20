using Aire_Acondicionado;

internal class Program
{
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   INGRESO DE DATOS - NUEVO EQUIPO");
            Console.WriteLine("========================================");

            Console.Write(" Ingrese la Marca: ");
            string marca = Console.ReadLine();

            Console.Write(" Ingrese las Frigorías: ");
            int frigorias = 0;
            int.TryParse(Console.ReadLine(), out frigorias);

            Console.Write(" ¿Es un equipo Split? (S/N): ");
            bool isSplit = Console.ReadLine().Trim().ToUpper() == "S";

            Console.Write(" Ingrese el País de fabricación: ");
            string pais = Console.ReadLine();

            Console.Write(" ¿Es un equipo de Frío Solo? (S/N - 'N' significa Frío/Calor): ");
            bool isFrioSolo = Console.ReadLine().Trim().ToUpper() == "S";

            Console.WriteLine("========================================");
            Console.WriteLine(" Procesando datos y creando objeto...");

            AIRE miAire = new AIRE(marca, frigorias, isSplit, pais, isFrioSolo);

            Console.WriteLine(" ¡Equipo inicializado con éxito!");
            Console.WriteLine(" Presione cualquier tecla para abrir el Control Remoto...");
            Console.ReadKey();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine($" EQUIPO: {miAire.MODELO}");
                Console.WriteLine("========================================");
                Console.WriteLine("\n +-------------------------+");
                Console.WriteLine(" |     CONTROL REMOTO      |");

                if (miAire.Encendido)
                {
                    Console.WriteLine(" |        [ On ]           |");
                    Console.WriteLine($" |        {miAire.Temperatura}°C             |");
                }
                else
                {
                    Console.WriteLine(" |                         |");
                    Console.WriteLine(" |                         |");
                }
                Console.WriteLine(" +-------------------------+\n");

                Console.WriteLine(" OPCIONES:");
                Console.WriteLine(" 1. [POWER] Encender / Apagar");
                Console.WriteLine(" 2. [SUBIR] Temperatura al máximo");
                Console.WriteLine(" 3. [SUBIR] 'X' grados...");
                Console.WriteLine(" 4. [BAJAR] Temperatura al mínimo");
                Console.WriteLine(" 5. [BAJAR] 'X' grados...");
                Console.WriteLine(" 6. Salir del simulador");

                Console.Write("\n Presione un botón (1-6): ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        miAire.POWER();
                        break;
                    case "2":
                        miAire.SUBIR();
                        break;
                    case "3":
                        Console.Write(" Ingrese la cantidad de grados a SUBIR: ");
                        if (int.TryParse(Console.ReadLine(), out int gradosSubir))
                        {
                            miAire.SUBIR(gradosSubir);
                        }
                        break;
                    case "4":
                        miAire.BAJAR();
                        break;
                    case "5":
                        Console.Write(" Ingrese la cantidad de grados a BAJAR: ");
                        if (int.TryParse(Console.ReadLine(), out int gradosBajar))
                        {
                            miAire.BAJAR(gradosBajar);
                        }
                        break;
                    case "6":
                        Console.WriteLine(" Apagando simulador...");
                        return;
                    default:
                        break;
                }
            }
        }
    }
