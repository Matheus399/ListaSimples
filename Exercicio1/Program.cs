Lista lista = new Lista();

int opcao;

do
{
  Console.WriteLine("1 - Inserir Início");
Console.WriteLine("2 - Inserir Fim");
Console.WriteLine("3 - Buscar");
Console.WriteLine("4 - Remover Início");
Console.WriteLine("5 - Remover Fim");
Console.WriteLine("6 - Mostrar Lista");
Console.WriteLine("0 - Sair");

    opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
{
    case 1:
        Console.Write("Valor: ");
        lista.inserirInicio(Convert.ToInt32(Console.ReadLine()));
        break;

    case 2:
        Console.Write("Valor: ");
        lista.inserirFim(Convert.ToInt32(Console.ReadLine()));
        break;

    case 3:
        Console.Write("Valor para buscar: ");
        int busca = Convert.ToInt32(Console.ReadLine());

        if (lista.buscar(busca))
            Console.WriteLine("Encontrado!");
        else
            Console.WriteLine("Não encontrado!");

        break;

    case 4:
        lista.removerInicio();
        break;

    case 5:
        lista.removerFim();
        break;

    case 6:
        lista.percurso();
        break;
}

} while (opcao != 0);