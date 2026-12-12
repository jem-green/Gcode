using System;
using System.Collections.Generic;
using System.Text;

namespace GcodeLibrary
{
    public class Code : Word
    {
        public Code()
        {
            _parameters = new Dictionary<WordType, Word>();
        }

        public Code(WordType word, int address)
        {
            _word = word;
            _address = address;
            _parameters = new Dictionary<WordType, Word>();
        }

        public void AddParameter(Word parameter)
        {
            if (parameter == null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }

            _parameters[parameter.Variable] = parameter;
        }

        public override string ToString()
        {
            StringBuilder code = new StringBuilder(_word.ToString());
            code.Append(_address);
            foreach (KeyValuePair<WordType, Word> parameter in _parameters)
            {
                code.Append(parameter.Value.ToString());
            }
            return (code.ToString());
        }
    }
}
