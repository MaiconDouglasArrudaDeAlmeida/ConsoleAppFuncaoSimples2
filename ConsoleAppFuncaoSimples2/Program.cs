internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Digite o raio do circulo");
        double raio = Convert.ToDouble(Console.ReadLine());
        double area = CalcularAreaCirculo(raio);
        Console.WriteLine("A area do circulo e: " + area);
    }

    private static double CalcularAreaCirculo(double raio) // double: Recomendado para armazenar valores decimais precisos.Metodo para calcular a area do circulo

    {   
        return Math.PI * Math.Pow(raio, 2);   // Math.PI: Fornece o valor de \(\pi \) com alta precisão (\(\approx 3,14159\)).
                                              // Math.Pow(raio, 2): Eleva o raio ao quadrado.
    }
}