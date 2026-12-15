using System.Collections;
using System.Collections.Generic;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Presentation;
using CarMatch.UI;
using UnityEngine;

namespace CarMatch.Application
{
    public sealed class GameController : MonoBehaviour
    {
        private enum Phase { Loading, Playing, Resolving, Win, Lose, LoadError }

        [SerializeField] private BoardView board;
        [SerializeField] private HolderView holder;
        [SerializeField] private GameHud hud;

        private IReadOnlyList<LevelDefinition> levels;
        private int levelIndex;
        private LevelDefinition Level => levels[levelIndex];
        private PuzzleState state;
        private Phase phase;
        private int generation;

        private void OnEnable()
        {
            board.CarPressed += SelectCar;
            hud.Bind(Restart, Next);
            Restart();
        }

        private void OnDisable()
        {
            board.CarPressed -= SelectCar;
            hud.Unbind(Restart, Next);
            CancelPresentation();
        }

        private void CancelPresentation()
        {
            phase = Phase.Loading;
            generation++;
            // Mọi IEnumerator, kể cả của xe và khay, đều chạy trên controller này.
            StopAllCoroutines();
        }

        private void Restart()
        {
            CancelPresentation();
            if (levels == null)
                LoadLevels(LevelRepository.LoadAll());
            else
                StartLevel();
        }

        private void LoadLevels(LevelLoadResult result)
        {
            if (!result.Success)
            {
                levels = null;
                phase = Phase.LoadError;
                Debug.LogWarning(string.Join("\n", result.Errors));
                hud.ShowLoadError(result.Errors[0]);
                return;
            }

            // Repository đã kiểm tra toàn bộ tập màn và sắp theo order.
            levels = result.Levels;
            levelIndex = 0;
            StartLevel();
        }

        private void StartLevel()
        {
            state = PuzzleRules.CreateInitialState(Level);
            board.Build(Level, state);
            holder.ResetView(Level, state.HolderCarIds);
            hud.ShowLevel(levelIndex + 1, levels.Count);
            hud.ShowRemaining(state.RemainingCarIds.Count);
            PresentState();
        }

        private void Next()
        {
            if (phase != Phase.Win || levelIndex + 1 >= levels.Count)
                return;

            levelIndex++;
            Restart();
        }

        private void SelectCar(int id)
        {
            if (phase != Phase.Playing)
                return;

            MoveResult move = MoveResolver.TryApplyMove(Level, state, id);
            if (!move.Valid && move.Failure != MoveFailure.Blocked)
                return;

            state = move.ResultingState;
            phase = Phase.Resolving;
            StartCoroutine(Resolve(move, generation));
        }

        private IEnumerator Resolve(MoveResult move, int session)
        {
            CarView car = board.GetCar(move.SelectedCarId);
            if (move.Valid)
            {
                yield return car.Follow(move.Path);
                if (session != generation)
                    yield break;

                Vector3 exit = car.transform.position;
                board.RemoveCar(move.SelectedCarId);
                hud.ShowRemaining(state.RemainingCarIds.Count);
                yield return holder.Play(move, exit);
            }
            else
            {
                yield return car.Shake();
            }

            if (session == generation)
                PresentState();
        }

        private void PresentState()
        {
            switch (state.Status)
            {
                case GameStatus.Playing:
                    phase = Phase.Playing;
                    break;
                case GameStatus.Win:
                    phase = Phase.Win;
                    hud.ShowWin(levelIndex + 1, levels.Count);
                    break;
                case GameStatus.Lose:
                    phase = Phase.Lose;
                    hud.ShowLoss(state.LoseReason);
                    break;
            }
        }
    }
}
