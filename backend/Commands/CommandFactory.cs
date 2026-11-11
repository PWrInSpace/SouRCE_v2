namespace backend.Commands;
using backend.Configuration;

public class CommandFactory
{
    public ICommand Build(CommandDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Trigger))
        {
            throw new ArgumentException("Command trigger cannot be null or empty");
        }

        return new Command<LoraCommandValue>(dto, dto.Value ?? new LoraCommandValue());
    }
}
