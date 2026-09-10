namespace backend.Commands;

public class CommandDTO
{
    public string Trigger { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CommandType { get; set; }
    public string Device { get; set; }
    public string System { get; set; }
    public string Command { get; set; }
    public string? Payload { get; set; }
    public bool IsFinal { get; set; }
    public List<string> Views { get; set; } = [];

}

/*
 * w naszej nowej aplikacji komendy nie trzymają stanu o tym gdzie będą wyświetlane
 *
 * 1. komenda powinna trzymać informację tylko związane tylko z komendą, typu jej wartość, możliwy payload itp
 * wyświetlanie komend będzie organizowane za pomocą dodatkowego pliku nad którym będziemy dyskutować dopiero podczas najbliższych spotkań
 *
 * 2. nie wiem czy command type jest potrzebne, oceń i zdaję się na ciebie
 *
 * 3. fajnie aby podstawowy interfejs ICommand był generykiem, np w starej apce mamy jeszcze komendy które nie mają system value itp
 * wtedy te wartości które wysyłamy po lorze (system device value) robimy jako klase pomocniczą (być może nawet można zrobić jako statyczną w środku drugiej klasy)
 *
 * 4. zapoznaj się z serwisami w .net, na branchu sensors mikołaj to już ziamplementował ale generalnie fajnie jakby jeszcze zrobić i zarejestować serwis dla komend
 */
