namespace CodeCrafters.Redis.Classes;

using System;
using System.Collections.Generic;

public class SearchableQueue<T>
{
    private readonly LinkedList<T> _list = new ();

    /// Enqueue item at the end
    public void Enqueue(T item) => _list.AddLast(item);

    /// Dequeue first item (FIFO)
    public T Dequeue()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty.");

        T value = _list.First!.Value;
        _list.RemoveFirst();
        return value;
    }

    /// Dequeue first item matching a predicate
    public T? DequeueWhere(Func<T, bool> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        LinkedListNode<T>? node = _list.First;
        while (node != null)
        {
            if (predicate(node.Value))
            {
                T value = node.Value;
                _list.Remove(node);
                return value;
            }
            node = node.Next;
        }

        return default;
    }

    /// Peek first item without removing
    public T Peek()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        return _list.First!.Value;
    }

    public int Count => _list.Count;
    
    /// Remove all items matching a predicate (no return)
    public int RemoveAllWhere(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        int removedCount = 0;
        LinkedListNode<T>? node = _list.First;

        while (node != null)
        {
            LinkedListNode<T>? nextNode = node.Next; // store next before removal
            if (predicate(node.Value))
            {
                _list.Remove(node);
                removedCount++;
            }
            node = nextNode;
        }

        return removedCount; // number of items removed
    }
}
