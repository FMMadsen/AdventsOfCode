namespace AdventOfCode2022Solutions.Day02
{
    public class GameSession
    {
        public int Player1CurrentScore { get; private set; }
        public int Player2CurrentScore { get; private set; }
        public bool IsPlayer1Winner { get; private set; }
        public bool IsPlayer2Winner { get; private set; }
        public string Winner { get; private set; }
        public bool IsGameFinished { get; private set; }
        public int GameRoundsCompleted { get; private set; }
        public List<GameRound> Rounds { get; private set; }

        public GameSession()
        {
            Player1CurrentScore = 0;
            Player2CurrentScore = 0;
            IsPlayer1Winner = false;
            IsPlayer2Winner = false;
            Winner = string.Empty;
            IsGameFinished = false;
            GameRoundsCompleted = 0;
            Rounds = new List<GameRound>();
        }

        public void AddRound(GameRound round)
        {
            if (IsGameFinished)
                throw new Exception(
                    "Round already completed, cannot add more rounds to current game"
                );

            GameRoundsCompleted++;
            Rounds.Add(round);
            Player1CurrentScore += round.Player1Score;
            Player2CurrentScore += round.Player2Score;
        }

        public void CompleteGame()
        {
            IsGameFinished = true;
            if (Player1CurrentScore == Player2CurrentScore)
            {
                Winner = "Draw";
            }
            else if (Player1CurrentScore > Player2CurrentScore)
            {
                Winner = "Player 1";
                IsPlayer1Winner = true;
                IsPlayer1Winner = false;
            }
            else
            {
                Winner = "Player 2";
                IsPlayer1Winner = false;
                IsPlayer1Winner = true;
            }
        }
    }
}
