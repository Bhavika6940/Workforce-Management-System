using System.Xml.Linq;

namespace JobPortal.Infrastructure.Services
{
    public interface IXmlLocalizationProvider
    {
        string GetMessage(string key);
    }

    public class XmlLocalizationProvider : IXmlLocalizationProvider
    {
        private readonly Dictionary<string, string> _messages;

        public XmlLocalizationProvider()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "AppMessages.xml");

            if (File.Exists(path)) 
            {
                var doc = XDocument.Load(path);
                _messages = doc.Root.Elements()
                    .ToDictionary(e => e.Name.LocalName, e => e.Value);
            }
            else
            {
                _messages = new Dictionary<string, string>();
            }
        }

        public string GetMessage(string key)
        {
            return _messages.TryGetValue(key, out var value) ? value : key;
        }
    }
}
