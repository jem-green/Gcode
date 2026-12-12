using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class RotaryAxisC : Word
    {
        public RotaryAxisC()
        {
            _word = WordType.C;
            _address = -1;

        }
        public RotaryAxisC(double angle)
        {
            _word = WordType.C;
            _address = -1;
            _value = angle;

        }
        public double Angle
        {
            get
            {
                return ((double)_value);
            }
            set
            {
                _value = value;
            }
        }
    }
}
