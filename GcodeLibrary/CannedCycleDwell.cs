using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class CannedCycleDwell : Word
    {
        public CannedCycleDwell()  // dwell time in canned cycles
        {
            _word = WordType.O;
            _address = -1;

        }

        public CannedCycleDwell(int dwell)  // dwell time in canned cycles
        {
            _word = WordType.O;
            _address = -1;
            _value = dwell;

        }

    }
}
