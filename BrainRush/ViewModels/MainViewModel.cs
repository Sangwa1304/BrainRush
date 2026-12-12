using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BrainRush.Data;
using BrainRush.Models;
using BrainRush.Services;

namespace BrainRush.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly GameDatabase _database;
    private readonly GameService _gameService;
    private CancellationTokenSource? _timerCts;
    private IReadOnlyList<Question> _questions = [];
    private int _questionIndex, _score, _correct, _secondsLeft = 30;
    private string _currentMode = "Quiz express", _currentQuestion = "", _feedback = "";
    private string _timerText = "00:30", _progressText = "1 / 10";
    private bool _isPlaying, _isFinished, _answerInProgress;
    private int _bestScore, _gamesPlayed;

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<string> Answers { get; } = [];
    public ObservableCollection<GameScore> RecentScores { get; } = [];

    public int BestScore { get => _bestScore; private set => Set(ref _bestScore, value); }
    public int GamesPlayed { get => _gamesPlayed; private set => Set(ref _gamesPlayed, value); }
    public string CurrentMode { get => _currentMode; private set => Set(ref _currentMode, value); }
    public string CurrentQuestion { get => _currentQuestion; private set => Set(ref _currentQuestion, value); }
    public string Feedback { get => _feedback; private set => Set(ref _feedback, value); }
    public string TimerText { get => _timerText; private set => Set(ref _timerText, value); }
    public string ProgressText { get => _progressText; private set => Set(ref _progressText, value); }
    public string ScoreText => $"Score : {_score} pts";
    public string FinalScoreText => $"{_score} points";
    public string ResultMessage => $"Tu as trouvé {_correct} bonne(s) réponse(s) sur {_questions.Count}.";
    public double Progress => _questions.Count == 0 ? 0 : (double)_questionIndex / _questions.Count;
    public bool IsPlaying { get => _isPlaying; private set => Set(ref _isPlaying, value); }
    public bool IsFinished { get => _isFinished; private set => Set(ref _isFinished, value); }

    public ICommand StartModeCommand { get; }
    public ICommand StartDailyCommand { get; }
    public ICommand AnswerCommand { get; }
    public ICommand ExitGameCommand { get; }
    public ICommand ReplayCommand { get; }
    public ICommand HomeCommand { get; }

    public MainViewModel(GameDatabase database, GameService gameService)
    {
        _database = database;
        _gameService = gameService;
        StartModeCommand = new Command<string>(mode => StartGame(mode));
        StartDailyCommand = new Command(() => StartGame("Quiz express"));
        AnswerCommand = new Command<string>(async answer => await AnswerAsync(answer));
        ExitGameCommand = new Command(StopToHome);
        ReplayCommand = new Command(() => StartGame(CurrentMode));
        HomeCommand = new Command(StopToHome);
    }

    public async Task LoadAsync()
    {
        BestScore = await _database.GetBestScoreAsync();
        GamesPlayed = await _database.GetGamesPlayedAsync();
        RecentScores.Clear();
        foreach (var score in await _database.GetRecentScoresAsync())
            RecentScores.Add(score);
    }

    private void StartGame(string? mode)
    {
        _timerCts?.Cancel();
        CurrentMode = string.IsNullOrWhiteSpace(mode) ? "Quiz express" : mode;
        _questions = _gameService.GetQuestions(CurrentMode);
        _questionIndex = 0;
        _score = 0;
        _correct = 0;
        _answerInProgress = false;
        IsFinished = false;
        IsPlaying = true;
        ShowQuestion();
        StartTimer();
        OnPropertyChanged(nameof(ScoreText));
    }

    private void ShowQuestion()
    {
        if (_questionIndex >= _questions.Count)
        {
            _ = FinishGameAsync();
            return;
        }

        var question = _questions[_questionIndex];
        _secondsLeft = 30;
        TimerText = "00:30";
        CurrentQuestion = question.Text;
        Answers.Clear();
        foreach (var choice in question.Choices) Answers.Add(choice);
        Feedback = "";
        ProgressText = $"{_questionIndex + 1} / {_questions.Count}";
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(ScoreText));
    }

    private async Task AnswerAsync(string? answer)
    {
        if (!IsPlaying || _answerInProgress || string.IsNullOrWhiteSpace(answer)) return;
        _answerInProgress = true;
        _timerCts?.Cancel();

        var question = _questions[_questionIndex];
        if (answer == question.Answer)
        {
            _correct++;
            _score += 100 + _secondsLeft * 2;
            Feedback = $"✓ Exact ! {question.Explanation}";
        }
        else
        {
            Feedback = $"✕ Pas tout à fait. {question.Explanation}";
        }

        OnPropertyChanged(nameof(ScoreText));
        await Task.Delay(850);
        if (!IsPlaying) return;

        _questionIndex++;
        if (_questionIndex >= _questions.Count)
        {
            await FinishGameAsync();
            return;
        }

        _answerInProgress = false;
        ShowQuestion();
        StartTimer();
    }

    private void StartTimer()
    {
        _timerCts?.Cancel();
        _timerCts = new CancellationTokenSource();
        var token = _timerCts.Token;
        _ = RunTimerAsync(token);
    }

    private async Task RunTimerAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && IsPlaying && !_answerInProgress)
            {
                await Task.Delay(1000, token);
                if (token.IsCancellationRequested) break;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!IsPlaying || _answerInProgress) return;
                    _secondsLeft--;
                    TimerText = $"00:{Math.Max(0, _secondsLeft):00}";
                    if (_secondsLeft <= 0)
                        _ = HandleTimeoutAsync();
                });
            }
        }
        catch (OperationCanceledException)
        {
            // The timer is intentionally cancelled when a response is submitted or the game ends.
        }
    }

    private async Task HandleTimeoutAsync()
    {
        if (!IsPlaying || _answerInProgress) return;
        _answerInProgress = true;
        _timerCts?.Cancel();
        Feedback = "⏱ Temps écoulé !";
        await Task.Delay(500);
        if (!IsPlaying) return;

        _questionIndex++;
        if (_questionIndex >= _questions.Count)
        {
            await FinishGameAsync();
            return;
        }

        _answerInProgress = false;
        ShowQuestion();
        StartTimer();
    }

    private async Task FinishGameAsync()
    {
        if (!IsPlaying) return;
        _timerCts?.Cancel();
        IsPlaying = false;
        IsFinished = true;
        await _database.SaveScoreAsync(new GameScore
        {
            Mode = CurrentMode,
            Points = _score,
            CorrectAnswers = _correct,
            TotalQuestions = _questions.Count,
            PlayedAt = DateTime.Now
        });
        await LoadAsync();
        OnPropertyChanged(nameof(FinalScoreText));
        OnPropertyChanged(nameof(ResultMessage));
    }

    private void StopToHome()
    {
        _timerCts?.Cancel();
        IsPlaying = false;
        IsFinished = false;
        _answerInProgress = false;
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        OnPropertyChanged(name);
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}