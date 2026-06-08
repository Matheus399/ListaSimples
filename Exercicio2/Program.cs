ListaFuncionario lista = new ListaFuncionario();

int opcao;

do
{
    Console.WriteLine("\n===== MENU FUNCIONÁRIOS =====");
    Console.WriteLine("1 - Inserir no início");
    Console.WriteLine("2 - Inserir no fim");
    Console.WriteLine("3 - Buscar funcionário");
    Console.WriteLine("4 - Remover início");
    Console.WriteLine("5 - Remover fim");
    Console.WriteLine("6 - Mostrar funcionários");
    Console.WriteLine("0 - Sair");

    opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
        case 2:

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());

            Console.Write("Telefone: ");
            string telefone = Console.ReadLine();

            Console.Write("Salário: ");
            double salario = Convert.ToDouble(Console.ReadLine());

            Funcionario funcionario = new Funcionario(
                nome,
                idade,
                telefone,
                salario
            );

            if (opcao == 1)
                lista.inserirInicio(funcionario);
            else
                lista.inserirFim(funcionario);

            break;

        case 3:

            Console.Write("Digite o nome para buscar: ");
            string busca = Console.ReadLine();

            if (lista.buscarPorNome(busca))
                Console.WriteLine("Funcionário encontrado!");
            else
                Console.WriteLine("Funcionário não encontrado!");

            break;

        case 4:
            lista.removerInicio();
            Console.WriteLine("Primeiro funcionário removido.");
            break;

        case 5:
            lista.removerFim();
            Console.WriteLine("Último funcionário removido.");
            break;

        case 6:
            lista.percurso();
            break;

        case 0:
            Console.WriteLine("Encerrando...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

} while (opcao != 0);