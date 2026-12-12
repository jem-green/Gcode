using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class RotaryAxisB : Word
    {
        public RotaryAxisB()
        {
            _word = WordType.B;
            _address = -1;

        }
        public RotaryAxisB(double angle)
        {
            _word = WordType.B;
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
