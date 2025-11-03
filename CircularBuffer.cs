public class CircularBuffer<T>
{
    private readonly Queue<T> _queue;
    private readonly int _capacity;

    public CircularBuffer(int capacity)
    {
        _capacity = capacity;
        _queue = new Queue<T>(capacity);
    }

    public T Read() => _queue.Dequeue();

    public void Write(T value)
    {
        if (_queue.Count == _capacity)
            throw new InvalidOperationException("Buffer is full");
        _queue.Enqueue(value);
    }

    public void Overwrite(T value)
    {
        if (_queue.Count < _capacity)
        {
            _queue.Enqueue(value);
        }
        else
        {
            _queue.Dequeue();
            _queue.Enqueue(value);
        }
    }

    public void Clear() => _queue.Clear();
}