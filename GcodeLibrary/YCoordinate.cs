using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class YCoordinate : Word
    {
        public YCoordinate()
        {
            _word = WordType.Y;
            _address = -1;

        }
        public YCoordinate(double coordinate)
        {
            _word = WordType.Y;
            _address = -1;
            _value = coordinate;

        }
        public double Coordinate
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
