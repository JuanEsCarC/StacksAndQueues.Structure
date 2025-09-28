namespace StackUsingList;

public class StackUsingList <T>
{

    //Other options whitout constructor: private List<T> _elements = new List<T>() or private List<T> _elements = [];
    private List<T> _elements = null!;

    public StackUsingList() //Constructor
    {
        _elements = new List<T>();
    }

    public void Push (T item) => _elements.Add(item); //funtional notation

    public T Pop()
    {
        if (_elements.Count == 0)
        {
            throw new Exception("Stack is empty.");
        }
        var item = _elements[_elements.Count - 1];
        _elements.RemoveAt(_elements.Count - 1);
        return item;
    }

    public T Peek()
    {
        if (_elements.Count == 0)
        {
            throw new Exception("Stack is empty.");
        }
        return _elements[_elements.Count - 1];
    }   


}
