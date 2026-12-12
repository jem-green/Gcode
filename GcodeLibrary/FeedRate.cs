using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class FeedRate : Word
    {
        public FeedRate()
        {
            _word = WordType.F;
            _address = -1;

        }
    }
}
