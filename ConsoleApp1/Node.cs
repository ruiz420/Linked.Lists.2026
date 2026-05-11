namespace SimpleList;

public class Node<T> where T : notnull
{
    public Node(T data)
    {
        Data = data;
        Next = null;
    }

    public T Data { get; set; }
    public Node<T>? Next { get; set; }
}
