public class Lista
{
    public No inicio;
    public No fim;

    public Lista()
    {
        inicio = null;
        fim = null;
    }

    public bool estaVazia()
    {
        return inicio == null;
    }

    public void inserirInicio(int valor)
    {
        No novoNo = new No(valor);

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

    public void inserirFim(int valor)
    {
        No novoNo = new No(valor);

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

    public bool buscar(int valor)
    {
        No atual = inicio;

        while (atual != null)
        {
            if (atual.valor == valor)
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
            No atual = inicio;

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
        No atual = inicio;

        while (atual != null)
        {
            Console.Write(atual.valor + " -> ");
            atual = atual.prox;
        }

        Console.WriteLine("NULL");
    }
}