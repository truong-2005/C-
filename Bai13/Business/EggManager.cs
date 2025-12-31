namespace Example13.Business
{
    public class EggManager
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public bool IsBroken { get; private set; }

        public void Fall(int speed)
        {
            Y += speed;
        }

        public void Break()
        {
            IsBroken = true;
        }

        public void Reset()
        {
            X = 0;  // Reset X position
            Y = 0;  // Reset Y position
            IsBroken = false;
        }
    }
}
