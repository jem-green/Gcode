using System.Collections.Generic;
using ShapeLibrary;

namespace GcodeLibrary
{
    public class LinearMove : Code
    {
        public LinearMove(Point from, Point to)
            : base(WordType.G, 1)
        {
            AddChangedCoordinates(from, to);
        }

        public LinearMove(Line line)
            : this(line.From, line.To)
        {
        }

        public double X
        {
            get => GetCoordinate(WordType.X);
            set => SetCoordinate(new XCoordinate(value));
        }

        public double Y
        {
            get => GetCoordinate(WordType.Y);
            set => SetCoordinate(new YCoordinate(value));
        }

        public double Z
        {
            get => GetCoordinate(WordType.Z);
            set => SetCoordinate(new ZCoordinate(value));
        }

        private void AddChangedCoordinates(Point from, Point to)
        {
            if (from.X != to.X)
            {
                AddParameter(new XCoordinate(to.X));
            }
            if (from.Y != to.Y)
            {
                AddParameter(new YCoordinate(to.Y));
            }
            if (from.Z != to.Z)
            {
                AddParameter(new ZCoordinate(to.Z));
            }
        }

        private double GetCoordinate(WordType wordType)
        {
            return _parameters.TryGetValue(wordType, out Word parameter) ? parameter.Value : 0;
        }

        private void SetCoordinate(Word coordinate)
        {
            AddParameter(coordinate);
        }
    }
}
