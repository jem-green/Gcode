using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace GcodeLibrary
{
    /// <summary>
    /// Container
    /// </summary>
    public class GcodeDocument : IEnumerable<Code>
    {
        private static readonly Regex WordPattern = new Regex(
            @"(?<word>[A-Z])(?<value>[+-]?(?:\d+(?:\.\d*)?|\.\d+)(?:[Ee][+-]?\d+)?)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        List<Code> _codes;

        public GcodeDocument()
        {
            _codes = new List<Code>();
        }

        public int Count => _codes.Count;

        public Code this[int index]
        {
            get => _codes[index];
            set => _codes[index] = value;
        }

        public void Add(Code code)
        {
            if (code == null)
            {
                throw new ArgumentNullException(nameof(code));
            }

            _codes.Add(code);
        }

        public void Clear()
        {
            _codes.Clear();
        }

        public void Load(string filename)
        {
            Load("", filename);
        }

        public void Load(string path, string filename)
        {
            string filenamePath = Path.Combine(path, filename);
            using FileStream stream = new FileStream(filenamePath + ".gcode", FileMode.Open, FileAccess.Read);
            Load(stream);
        }

        public void Load(Stream file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            List<Code> parsedCodes = new List<Code>();
            using StreamReader reader = new StreamReader(file, Encoding.UTF8, true, 1024, true);
            string line;
            int lineNumber = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                string content = Regex.Replace(line, @"\([^)]*\)", string.Empty);
                int commentStart = content.IndexOf(';');
                if (commentStart >= 0)
                {
                    content = content.Substring(0, commentStart);
                }

                MatchCollection matches = WordPattern.Matches(content);
                if (matches.Count == 0)
                {
                    continue;
                }

                int commandIndex = -1;
                for (int i = 0; i < matches.Count; i++)
                {
                    char word = char.ToUpperInvariant(matches[i].Groups["word"].Value[0]);
                    if (word == 'G' || word == 'M')
                    {
                        commandIndex = i;
                        break;
                    }
                }

                if (commandIndex < 0 || !int.TryParse(matches[commandIndex].Groups["value"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int address))
                {
                    throw new FormatException($"Line {lineNumber} does not contain a valid G or M command.");
                }

                Word.WordType commandType = ParseWordType(matches[commandIndex].Groups["word"].Value[0]);
                Code code = new Code(commandType, address);
                for (int i = commandIndex + 1; i < matches.Count; i++)
                {
                    Word parameter = new Word(ParseWordType(matches[i].Groups["word"].Value[0]));
                    parameter.Value = double.Parse(matches[i].Groups["value"].Value, NumberStyles.Float, CultureInfo.InvariantCulture);
                    code.AddParameter(parameter);
                }

                parsedCodes.Add(code);
            }

            _codes = parsedCodes;
        }

        public void Save(string filename)
        {
            Save("", filename);
        }

        public void Save(string path, string filename)
        {
            string filenamePath = Path.Combine(path, filename);
            using FileStream stream = new FileStream(filenamePath + ".gcode", FileMode.Create, FileAccess.Write);
            Save(stream);
        }

        public void Save(Stream file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            using StreamWriter writer = new StreamWriter(file, Encoding.UTF8, 1024, true);
            writer.Write(ToString());
            writer.Flush();
        }

        public override string ToString()
        {
            StringBuilder gcode = new StringBuilder();
            foreach (Code code in _codes)
            {
                gcode.AppendLine(code.ToString());
            }
            return gcode.ToString();
        }

        public IEnumerator<Code> GetEnumerator() => _codes.GetEnumerator();

        private static Word.WordType ParseWordType(char value)
        {
            if (!Enum.TryParse(value.ToString(), true, out Word.WordType wordType))
            {
                throw new FormatException($"Unsupported G-code word '{value}'.");
            }

            return wordType;
        }

        IEnumerator IEnumerable.GetEnumerator() => _codes.GetEnumerator();
    }
}
