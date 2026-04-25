namespace ModularPlumbingSystem
{
    public class WaterValve
    {
        public string Name { get; private set; }
        public bool IsOpen { get; private set; }

        public WaterValve(string name)
        {
            Name = name;
            IsOpen = true;
        }
        public void Close() { IsOpen = false; }
        public void Open() { IsOpen = true; }

    }
}