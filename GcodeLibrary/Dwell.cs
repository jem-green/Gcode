using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class Dwell : Code
    {
        public Dwell()
            : base(WordType.G, 4)
        {
            AddParameter(new ParameterWord());
            AddParameter(new DwellSeconds());
        }

        public Dwell(int miliseconds)
            : base(WordType.G, 4)
        {
            AddParameter(new ParameterWord(miliseconds));
        }

        public Dwell(int miliseconds, int seconds)
            : base(WordType.G, 4)
        {
            AddParameter(new ParameterWord(miliseconds));
            AddParameter(new DwellSeconds(seconds));
        }

        public int Miliseconds
        {
            get => _parameters.TryGetValue(WordType.P, out Word parameter) ? (int)parameter.Value : 0;
            set => AddParameter(new ParameterWord(value));
        }

        public int Seconds
        {
            get => _parameters.TryGetValue(WordType.X, out Word parameter) ? (int)parameter.Value : 0;
            set => AddParameter(new DwellSeconds(value));
        }
    }
}
