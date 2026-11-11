namespace backend.Commands;

public interface ICommand
{
     string Trigger { get;}
     string Description { get;}
     string? CommandType { get;}
     bool IsFinal { get;}
     object Value { get;}
}

public interface ICommand<out T> : ICommand
{
    new T Value { get; }
}
