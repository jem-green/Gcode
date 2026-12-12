namespace GcodeLibrary
{
    public sealed class DwellSeconds : Word
    {
        public DwellSeconds()
        {
            _word = WordType.X;
            _address = -1;
        }

        public DwellSeconds(int seconds)
        {
            _word = WordType.X;
            _address = -1;
            _value = seconds;
        }

        public int Seconds
        {
            get => (int)_value;
            set => _value = value;
        }
    }
}
