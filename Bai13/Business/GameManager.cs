using Example13.Data;

namespace Example13.Business
{
    public class GameManager
    {
        private readonly SoundService _soundService;
        private readonly LevelManager _levelManager;
        private readonly EggManager _eggManager;
        private readonly HighScoreRepository _highScoreRepository;

        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }

        public GameManager(SoundService soundService, LevelManager levelManager, EggManager eggManager, HighScoreRepository highScoreRepository)
        {
            _soundService = soundService;
            _levelManager = levelManager;
            _eggManager = eggManager;
            _highScoreRepository = highScoreRepository;
            Score = 0;
            IsGameOver = false;
        }

        public void StartGame()
        {
            _soundService.PlayMenu();
            // Initialization logic (start the game)
        }

        public void UpdateGame()
        {
            // Update game logic
            if (_eggManager.IsBroken)
            {
                IsGameOver = true;
                _soundService.PlayGameOver();
            }
            else
            {
                Score += 10;  // Increment score for each successful egg catch
                _soundService.PlayScore();
            }
        }

        public void IncreaseScore(int points)
        {
            Score += points;
        }
    }
}
