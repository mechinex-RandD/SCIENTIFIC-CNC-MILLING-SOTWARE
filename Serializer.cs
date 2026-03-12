using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace HSMAdvisorDatabase
{
	// Token: 0x02000004 RID: 4
	public class Serializer
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002064 File Offset: 0x00000264
		private static void RemoveEmptyDescendants(XDocument XmlDoc)
		{
			(from e in XmlDoc.Descendants()
			where string.IsNullOrEmpty(e.Value) && e.Parent != null
			select e).Remove<XElement>();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		public static T FromXML<T>(string xml, bool FixRoot = true)
		{
			XDocument xdocument = XDocument.Parse(xml);
			if (FixRoot)
			{
				xdocument.Root.Name = typeof(T).Name;
			}
			return (T)((object)new XmlSerializer(typeof(T)).Deserialize(xdocument.Root.CreateReader()));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020F4 File Offset: 0x000002F4
		public static string ToXML<T>(T ent, string Encoding = "UTF-8")
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			string result;
			using (StringWriter stringWriter = new StringWriterWithEncoding(Encoding.GetEncoding(Encoding)))
			{
				xmlSerializer.Serialize(stringWriter, ent);
				result = stringWriter.ToString();
			}
			return result;
		}
	}
}
