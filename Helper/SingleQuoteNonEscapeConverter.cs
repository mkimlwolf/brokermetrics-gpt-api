using Microsoft.SemanticKernel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace BrokerMetrics.Gpt.Api.Helper
{
    public class SingleQuoteNonEscapeConverter: JsonConverter<string>
    {

        readonly static Lazy<JavaScriptEncoder> Encoder = new (() =>
        {
            var encoderSettings = new TextEncoderSettings();
            encoderSettings.AllowRange(UnicodeRanges.BasicLatin);
            encoderSettings.AllowCharacters('\u0027');
            return JavaScriptEncoder.Create(encoderSettings);
        });
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.GetString();
        }
        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            var encoder = Encoder.Value;
            using var textWriter = new StringWriter();

            textWriter.Write("\"");
            foreach (var (startIndex, characterCount, final) in value.SplitIndices('\''))
            {
                encoder.Encode(textWriter, value, startIndex, characterCount);
                if (!final)
                    textWriter.Write('\'');
            }
            textWriter.Write("\"");
            writer.WriteRawValue(textWriter.ToString(), true);
        }

    }


    public static class StringExtensions
    {
        public static IEnumerable<(int startIndex, int characterCount, bool final)> SplitIndices(this string value, char separator)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));
            int index = 0;
            int nextIndex;
            while ((nextIndex = value.IndexOf(separator, index)) >= 0)
            {
                yield return (index, nextIndex - index, false);
                index = nextIndex + 1;
            }
            yield return (index, value.Length - index, true);
        }
    }
}
