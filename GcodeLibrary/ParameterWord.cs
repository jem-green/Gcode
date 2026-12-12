using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class ParameterWord : Word
    {
        public ParameterWord()  // Parameter
        {
            _word = WordType.P;
            _address = -1;
        }

        public ParameterWord(int parameter)  // Parameter
        {
            _word = WordType.P;
            _address = -1;
            _value = parameter;
        }

    }
}
