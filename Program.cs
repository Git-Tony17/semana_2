using System.Text.Json;

class Program
{
    static void Main()
    {
        string rutaCsv = "estudiantes.csv";
        string rutaJson = "estudiantes.json";

        try
        {
            if (!File.Exists(rutaCsv))
            {
                Console.WriteLine("No se encontró el archivo estudiantes.csv.");
                return;
            }

            string[] lineas = File.ReadAllLines(rutaCsv);
            List<Estudiante> estudiantes = new List<Estudiante>();

            // Se inicia en 1 para omitir el encabezado del archivo CSV.
            for (int i = 1; i < lineas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lineas[i]))
                {
                    continue;
                }

                string[] datos = lineas[i].Split(',');

                Estudiante estudiante = new Estudiante
                {
                    Id = int.Parse(datos[0]),
                    Nombre = datos[1],
                    Carrera = datos[2]
                };

                estudiantes.Add(estudiante);
            }

            foreach (Estudiante estudiante in estudiantes)
            {
                Console.WriteLine($"{estudiante.Id} - {estudiante.Nombre} - {estudiante.Carrera}");
            }

            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string contenidoJson = JsonSerializer.Serialize(estudiantes, opciones);
            File.WriteAllText(rutaJson, contenidoJson);

            Console.WriteLine("Archivo estudiantes.json creado correctamente.");
        }
        catch (Exception error)
        {
            Console.WriteLine($"Ocurrió un error: {error.Message}");
        }
    }
}
