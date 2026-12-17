using System;
using Doppelganger.Level;
using Doppelganger.Timer;
using UnityEngine;

namespace Doppelganger.GameFlow
{
    /// <summary>
    /// 방 진입과 출구 이동. 방마다 타이머와 출구 판정을 새로 시작한다.
    /// </summary>
    public class RoomSequence : MonoBehaviour
    {
        [SerializeField] RoomTimerSettings settings;

        RoomBuilder room;
        RoomTimer timer;
        ExitZone exitZone;
        RunProgress progress;
        int roomNumber = 1;
        bool finished;
        bool exitRequested;

        public event Action<int> RoomEntered;
        public int RoomNumber => roomNumber;
        public bool ExitRequested => exitRequested;
        public bool IsLastRoom => progress != null && progress.RoomCount > 0
            ? progress.IsLast
            : roomNumber >= settings.RoomCount;

        void Awake()
        {
            room = GetComponent<RoomBuilder>();
            timer = GetComponent<RoomTimer>();
            progress = GetComponent<RunProgress>();
        }

        void Start()
        {
            BindExit();
            timer.TryStart(roomNumber, settings.TimeLimitSeconds);
            RoomEntered?.Invoke(roomNumber);
        }

        void OnDestroy()
        {
            if (exitZone != null)
                exitZone.PlayerEntered -= HandleExitReached;
        }

        void BindExit()
        {
            if (exitZone != null)
                exitZone.PlayerEntered -= HandleExitReached;

            exitZone = room.Exit;
            if (exitZone != null)
                exitZone.PlayerEntered += HandleExitReached;
        }

        void HandleExitReached()
        {
            if (finished || exitRequested || !timer.IsRunning)
                return;

            exitRequested = true;
        }

        public void ClearExitRequest()
        {
            exitRequested = false;
        }

        public void RestartRoom()
        {
            if (finished)
                return;

            exitRequested = false;
            timer.Stop();
            room.PlacePlayerAtEntrance();
            room.Build();
            BindExit();
            timer.TryStart(roomNumber, settings.TimeLimitSeconds);
            RoomEntered?.Invoke(roomNumber);
        }

        public void AdvanceRoom()
        {
            if (finished || IsLastRoom)
                return;

            timer.Stop();
            if (progress != null && progress.RoomCount > 0)
                progress.Advance();
            else
                roomNumber++;

            if (progress != null && progress.RoomCount > 0)
                roomNumber = progress.RoomNumber;
            room.PlacePlayerAtEntrance();
            room.Build();
            BindExit();
            timer.TryStart(roomNumber, settings.TimeLimitSeconds);
            RoomEntered?.Invoke(roomNumber);
        }

        public void EnterEnding()
        {
            finished = true;
            exitRequested = false;
            timer.Stop();
        }
    }
}
