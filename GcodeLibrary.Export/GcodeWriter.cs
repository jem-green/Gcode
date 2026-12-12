using System;
using System.IO;
using GcodeLibrary;

namespace GcodeLibrary.Export
{
    public sealed class GcodeWriter
    {
        public void Write(GcodeDocument document, TextWriter output)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            foreach (Code code in document)
            {
                output.WriteLine(code.ToString());
            }
        }

        public void Write(GcodeDocument document, string filename)
        {
            if (filename == null)
            {
                throw new ArgumentNullException(nameof(filename));
            }

            using StreamWriter output = new StreamWriter(filename);
            Write(document, output);
        }

        public string ToText(GcodeDocument document)
        {
            using StringWriter output = new StringWriter();
            Write(document, output);
            return output.ToString();
        }
    }
}
