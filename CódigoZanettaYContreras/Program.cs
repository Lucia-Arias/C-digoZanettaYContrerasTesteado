using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace CUIL
{
    internal class Extraccion_dni
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("=====================================");
                Console.WriteLine(" Bienvenido al sistema de consulta de CUIL");
                Console.WriteLine("=====================================");

                string nombreUsuario;
                while (true)
                {
                    Console.Write("Ingrese su nombre y apellido: ");
                    nombreUsuario = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(nombreUsuario))
                    {
                        Console.WriteLine("⚠️ El nombre no puede estar vacío. Intente de nuevo.\n");
                    }
                    else if (nombreUsuario.Any(char.IsDigit))
                    {
                        Console.WriteLine("⚠️ El nombre no puede contener números. Intente de nuevo.\n");
                    }
                    else
                    {
                        break;
                    }
                }

                decimal tasaServicio = 550.50m;

                while (true)
                {
                    Console.Write($"\nHola {nombreUsuario}, ingrese el CUIL (NN-NNNNNNNN-N) o ingrese 0 para salir: ");
                    string cuil = Console.ReadLine();

                    if (cuil == "0")
                    {
                        Console.WriteLine($"\nGracias por usar el sistema, {nombreUsuario}.");
                        Console.WriteLine("Iniciando nueva sesión...\n");
                        break;
                    }

                    cuil = FormatoCuil(cuil);

                    string patron = @"^\d{2}-\d{8}-\d$";
                    bool esFormatoValido = Regex.IsMatch(cuil, patron);

                    if (esFormatoValido)
                    {
                        try
                        {
                            string dni = cuil.Substring(3, 8);
                            Console.WriteLine("\n✅ CUIL válido.");
                            Console.WriteLine($"CUIL ingresado: {cuil}");
                            Console.WriteLine($"DNI extraído: {dni}");
                            Console.WriteLine($"Costo de la consulta: ${tasaServicio}\n");
                        }
                        catch
                        {
                            Console.WriteLine("❌ Error al extraer el DNI. Verifique el formato e intente nuevamente.\n");
                        }
                    }
                    else
                    {
                        Console.WriteLine("❌ El formato del CUIL es inválido. Debe ser NN-NNNNNNNN-N (ej: 20-12345678-9)\n");
                    }
                }
            }
        }

        static string FormatoCuil(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Quitar cualquier carácter que no sea número
            input = Regex.Replace(input, @"[^\d]", "");

            // Si tiene menos de 11 dígitos, no se puede formatear
            if (input.Length < 11)
                return input;

            // Tomar los 11 primeros dígitos por seguridad
            input = input.Substring(0, 11);

            // Formatear como NN-NNNNNNNN-N
            return $"{input.Substring(0, 2)}-{input.Substring(2, 8)}-{input.Substring(10, 1)}";
        }
    }
}