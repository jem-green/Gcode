using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace GcodeLibrary
{
    public class CircularInterpolationAnticlockwise : Code
    {
        public CircularInterpolationAnticlockwise()
            : base(WordType.G, 3)
        {
            AddParameter(new XCoordinate());
            AddParameter(new YCoordinate());
            AddParameter(new ZCoordinate());
            AddParameter(new Word(WordType.I));
            AddParameter(new Word(WordType.J));
            AddParameter(new Word(WordType.K));
            AddParameter(new ArcRadius());
        }
    }
}
