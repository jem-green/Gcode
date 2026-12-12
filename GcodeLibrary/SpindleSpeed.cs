using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class SpindleSpeed : Word
    {
        public SpindleSpeed()  // Speed
        {
            _word = WordType.S;
            _address = -1;
        }

        public SpindleSpeed(int speed)  // Parameter
        {
            _word = WordType.S;
            _address = -1;
            _value = speed;
        }

        public int Speed
        {
            get
            {
                return ((int)_value);
            }
            set
            {
                _value = value;
            }
        }
    }
}
