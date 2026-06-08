ListaDisciplina lista = new ListaDisciplina();

int opcao;

do
{
    Console.WriteLine("\n===== MENU DISCIPLINAS =====");
    Console.WriteLine("1 - Inserir disciplina ordenada por nome");
    Console.WriteLine("2 - Buscar disciplina por nome");
    Console.WriteLine("3 - Remover disciplina por nome");
    Console.WriteLine("4 - Mostrar disciplinas");
    Console.WriteLine("0 - Sair");

    opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Período: ");

int periodo;

while (!int.TryParse(Console.ReadLine(), out periodo))
{
    Console.WriteLine("Digite apenas números!");
    Console.Write("Período: ");
}

           Console.Write("Carga horária: ");

int cargaHoraria;

while (!int.TryParse(Console.ReadLine(), out cargaHoraria))
{
    Console.WriteLine("Digite apenas números!");
    Console.Write("Carga horária: ");
}

            Console.Write("Professor responsável: ");
            string professor = Console.ReadLine();

            Disciplina disciplina = new Disciplina(nome, periodo, cargaHoraria, professor);
            lista.inserirOrdenado(disciplina);

            Console.WriteLine("Disciplina inserida!");
            break;

        case 2:
            Console.Write("Nome para buscar: ");
            string busca = Console.ReadLine();

            if (lista.buscar(busca))
                Console.WriteLine("Disciplina encontrada!");
            else
                Console.WriteLine("Disciplina não encontrada!");
            break;

        case 3:
            Console.Write("Nome para remover: ");
            string remover = Console.ReadLine();

            lista.remover(remover);
            Console.WriteLine("Remoção realizada.");
            break;

        case 4:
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