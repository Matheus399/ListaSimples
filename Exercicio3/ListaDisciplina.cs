public class ListaDisciplina
{
    public NoDisciplina inicio;

    public ListaDisciplina()
    {
        inicio = null;
    }

    public bool estaVazia()
    {
        return inicio == null;
    }

    public void inserirOrdenado(Disciplina disciplina)
    {
        NoDisciplina novo = new NoDisciplina(disciplina);

        if (estaVazia() ||
            string.Compare(disciplina.nome, inicio.disciplina.nome, true) < 0)
        {
            novo.prox = inicio;
            inicio = novo;
            return;
        }

        NoDisciplina atual = inicio;

        while (atual.prox != null &&
               string.Compare(atual.prox.disciplina.nome,
                              disciplina.nome,
                              true) < 0)
        {
            atual = atual.prox;
        }

        novo.prox = atual.prox;
        atual.prox = novo;
    }

    public bool buscar(string nome)
    {
        NoDisciplina atual = inicio;

        while (atual != null)
        {
            if (atual.disciplina.nome.ToLower() == nome.ToLower())
                return true;

            atual = atual.prox;
        }

        return false;
    }

    public void remover(string nome)
    {
        if (estaVazia())
            return;

        if (inicio.disciplina.nome.ToLower() == nome.ToLower())
        {
            inicio = inicio.prox;
            return;
        }

        NoDisciplina atual = inicio;

        while (atual.prox != null)
        {
            if (atual.prox.disciplina.nome.ToLower() == nome.ToLower())
            {
                atual.prox = atual.prox.prox;
                return;
            }

            atual = atual.prox;
        }
    }

    public void percurso()
    {
        NoDisciplina atual = inicio;

        while (atual != null)
        {
            Console.WriteLine("--------------------");
            Console.WriteLine("Nome: " + atual.disciplina.nome);
            Console.WriteLine("Período: " + atual.disciplina.periodo);
            Console.WriteLine("Carga Horária: " + atual.disciplina.cargaHoraria);
            Console.WriteLine("Professor: " + atual.disciplina.professorResponsavel);

            atual = atual.prox;
        }
    }
}