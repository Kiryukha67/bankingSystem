using System.Xml;
using System.Xml.Serialization;

namespace BankingSystem.Repositories;

public class XmlRepository<T> : FileRepository<T> where T : class, IEntity
{
    private static readonly XmlSerializer Serializer = new(typeof(List<T>));

    public XmlRepository(string path) : base(path)
    {
        LoadData();
    }

    protected override List<T> Deserialize(string text)
    {
        using StringReader reader = new(text);
        return (List<T>?)Serializer.Deserialize(reader)
            ?? throw new InvalidDataException("Очікується список рахунків.");
    }

    protected override string Serialize(List<T> items)
    {
        using StringWriter writer = new();
        using XmlWriter xml = XmlWriter.Create(writer, new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true });
        Serializer.Serialize(xml, items);
        xml.Flush();
        return writer.ToString();
    }
}

