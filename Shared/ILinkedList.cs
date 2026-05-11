namespace Shared;

public interface ILinkedList<T> where T : notnull
{
    bool Contains(T data);
    void InsertAtBeginning(T data);
    void InsertAtEnding(T data);
    void InsertOrdered(T data);
    bool Remove(T data);
    void Reverse();
    void Sort();
    string ToString();
}
