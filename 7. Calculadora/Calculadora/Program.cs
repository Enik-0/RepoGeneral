namespace Calculadora
{
    using Funciones;
    internal class Program
    {
        static void Main(string[] args)
        {
            string menuOpciones;
            int opcion;
            bool banderaSalida = false;
            bool operandosCargados = false;
            float primeroOperando = 0;
            float segundoOperando = 0;
            float resultado;

            menuOpciones = "1. Ingresar operandos\n2. Sumar\n3. Restar\n4. Multiplicar\n5.Dividir\n6. Ecuacion Cuadratica\n7. Salir\nElija una opcion: ";
            do
            {
                opcion = Ingresos.PedirEntero(menuOpciones, 1, 7);

                if (opcion >= 2 && opcion <= 5 && !operandosCargados)
                {
                    Console.WriteLine("Error: primero debe elegir la opción 1 para ingresar los operandos.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        primeroOperando = Ingresos.PedirFlotante("Ingrese el primero numero: ", -10000, 10000);
                        segundoOperando = Ingresos.PedirFlotante("Ingrese el segundo numero: ", -10000, 10000);
                        operandosCargados = true;
                        break;
                    case 2:
                        resultado = Operaciones.Sumar(primeroOperando, segundoOperando);
                        Console.WriteLine($"El resultado de la suma es: {resultado}");
                        break;
                    case 3:
                        resultado = Operaciones.Restar(primeroOperando, segundoOperando);
                        Console.WriteLine($"El resultado de la resta es: {resultado}");
                        break;
                    case 4:
                        resultado = Operaciones.Multiplicar(primeroOperando, segundoOperando);
                        Console.WriteLine($"El resultado de la multiplicacion es: {resultado}");
                        break;
                    case 5:
                        if (segundoOperando != 0)
                        {
                        resultado = Operaciones.Dividir(primeroOperando, segundoOperando);
                        Console.WriteLine($"El resultado de la division es: {resultado}");
                        }
                        else
                        {
                        Console.WriteLine("Error: No se puede dividir por cero");
                        }
                        break;
                    case 6:
                        float a = Ingresos.PedirFlotante("Ingrese el coeficiente a: ", -1000,1000);
                        float b = Ingresos.PedirFlotante("Ingrese el coeficiente b: ", -1000, 1000);
                        float c = Ingresos.PedirFlotante("Ingrese el coeficiente c: ", -1000, 1000);
                        double x1 = 0, x2 = 0;
                        double discriminante;

                        discriminante = (Math.Pow(b, 2) - 4 * a * c);

                        if (discriminante < 0)
                        {
                            // 2 soluciones
                        }
                        else
                        {
                            if(discriminante == 0)
                            {
                                // 1 solucion
                            }
                            else
                            {
                                // ninguna solucion
                            }

                        }

                    case 7:
                        banderaSalida = true;
                        break;
                }




            } while (banderaSalida == false);
        }
    }
}
