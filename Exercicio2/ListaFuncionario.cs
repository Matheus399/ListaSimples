public class ListaFuncionario
{
    public NoFuncionario inicio;
    public NoFuncionario fim;

    public ListaFuncionario()
    {
        inicio = null;
        fim = null;
    }

    public bool estaVazia()
    {
        return inicio == null;
    }

    public void inserirInicio(Funcionario funcionario)
    {
        NoFuncionario novoNo = new NoFuncionario(funcionario);

        if (estaVazia())
        {
            inicio = novoNo;
            fim = novoNo;
        }
        else
        {
            novoNo.prox = inicio;
            inicio = novoNo;
        }
    }

    public void inserirFim(Funcionario funcionario)
    {
        NoFuncionario novoNo = new NoFuncionario(funcionario);

        if (estaVazia())
        {
            inicio = novoNo;
            fim = novoNo;
        }
        else
        {
            fim.prox = novoNo;
            fim = novoNo;
        }
    }

    public bool buscarPorNome(string nome)
    {
        NoFuncionario atual = inicio;

        while (atual != null)
        {
            if (atual.funcionario.nome.ToLower() == nome.ToLower())
                return true;

            atual = atual.prox;
        }

        return false;
    }

    public void removerInicio()
    {
        if (estaVazia())
            return;

        if (inicio == fim)
        {
            inicio = null;
            fim = null;
        }
        else
        {
            inicio = inicio.prox;
        }
    }

    public void removerFim()
    {
        if (estaVazia())
            return;

        if (inicio == fim)
        {
            inicio = null;
            fim = null;
        }
        else
        {
            NoFuncionario atual = inicio;

            while (atual.prox != fim)
            {
                atual = atual.prox;
            }

            atual.prox = null;
            fim = atual;
        }
    }

    public void percurso()
    {
        NoFuncionario atual = inicio;

        while (atual != null)
        {
            Console.WriteLine("----------------");
            Console.WriteLine("Nome: " + atual.funcionario.nome);
            Console.WriteLine("Idade: " + atual.funcionario.idade);
            Console.WriteLine("Telefone: " + atual.funcionario.telefone);
            Console.WriteLine("Salário: " + atual.funcionario.salario);

            atual = atual.prox;
        }
    }
}