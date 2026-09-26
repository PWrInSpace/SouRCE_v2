namespace backend.Commands;

public interface ICommand
{
     string Trigger { get;}
     string Name { get;}
     string Description { get;}
     bool IsFinal { get;}
     LoraCommandValue? Value { get;}

}

