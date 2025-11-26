using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class RazaDePerro
{
    public string Raza { get; set; }
    public string ImagenUrl { get; set; }

    public override string ToString()
    {
        return $"{Raza} -> {ImagenUrl}";
    }
}

class Program
{
    static HttpClient client = new HttpClient();
    static List<RazaDePerro> razasGuardadas = new List<RazaDePerro>();

    static async Task<JsonDocument?> GetDogBreedAsync(string breed)
    {
        try
        {
            var response = await client.GetAsync(
                $"https://dog.ceo/api/breed/{breed.ToLower()}/images/random");

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(json);
        }
        catch
        {
            return null;
        }
    }

    static async Task BuscarRaza()
    {
        Console.Write("Introduce la raza del perro: ");
        string raza = Console.ReadLine();

        var data = await GetDogBreedAsync(raza);

        if (data == null || data.RootElement.GetProperty("status").GetString() == "error")
        {
            Console.WriteLine("Raza no encontrada.");
            return;
        }

        string imageUrl = data.RootElement.GetProperty("message").GetString();

        Console.WriteLine($"\nRaza: {raza}");
        Console.WriteLine($"Imagen: {imageUrl}");

        Console.Write("\n¿Quieres guardarla en tu lista? (s/n): ");
        if (Console.ReadLine()?.ToLower() == "s")
        {
            razasGuardadas.Add(new RazaDePerro { Raza = raza, ImagenUrl = imageUrl });
            Console.WriteLine("Raza guardada.");
        }
    }

    static void ListarRazas()
    {
        Console.WriteLine("\n=== RAZAS GUARDADAS ===");

        if (razasGuardadas.Count == 0)
        {
            Console.WriteLine("No tienes razas guardadas todavía.");
            return;
        }

        for (int i = 0; i < razasGuardadas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {razasGuardadas[i]}");
        }
    }

    static async Task Main()
    {
        int opcion = 0;

        while (opcion != 3)
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Buscar raza de perro");
            Console.WriteLine("2. Listar razas guardadas");
            Console.WriteLine("3. Salir");

            Console.Write("Elige una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1: await BuscarRaza(); 
                break;

                case 2: ListarRazas(); 
                break;

                case 3: Console.WriteLine("Saliendo..."); 
                break;

                default: Console.WriteLine("Opción inválida."); 
                break;
            }
        }
    }
}