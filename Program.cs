string continuar = "s";

while (continuar == "s")
{
    Console.Write("Qual é a largura? ");
    int largura = Convert.ToInt32(Console.ReadLine());

    Console.Write("Qual é a largura? ");
    int altura = Convert.ToInt32(Console.ReadLine());

    string preenchimento = "*";

    int contadorLinha = 0;
    while (contadorLinha < altura)
    {
        int  contadorColuna  = 0;
        while (contadorColuna < largura)
        {
            Console.Write(preenchimento);
            contadorColuna = contadorColuna + 1;
        }
        Console.WriteLine();
        contadorLinha = contadorLinha + 1;
    }

    Console.Write("Deseja executar novamente (s/n)? ");
    continuar = Console.ReadLine()!.ToLower();
}