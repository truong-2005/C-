namespace Example13.Business
{
    public class LevelManager
    {
        public int CurrentLevel { get; private set; }

        public LevelManager()
        {
            CurrentLevel = 1; // Start from level 1
        }

        public void InitializeLevel()
        {
            // Level initialization logic
            CurrentLevel = 1;
        }

        public void UpdateLevel()
        {
            if (CurrentLevel < 3)
            {
                CurrentLevel++;
            }
        }
    }
}
