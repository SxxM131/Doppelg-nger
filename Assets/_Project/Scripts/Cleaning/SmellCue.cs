using UnityEngine;

namespace Doppelganger.Cleaning
{
    public enum SmellDirection
    {
        Front,
        FrontRight,
        Right,
        BackRight,
        Back,
        BackLeft,
        Left,
        FrontLeft
    }

    public enum SmellDistance
    {
        Beside,
        Close,
        Far
    }

    /// <summary>
    /// 시선 기준 8방위와 거리 단계. 기획서의 독백 규칙이다.
    /// </summary>
    public static class SmellCue
    {
        public static SmellDirection DirectionFromSignedAngle(float signedAngle)
        {
            int sector = Mathf.RoundToInt(signedAngle / 45f);
            if (sector >= 4 || sector <= -4)
                return SmellDirection.Back;

            if (sector < 0)
                sector += 8;

            return (SmellDirection)sector;
        }

        public static SmellDistance DistanceBand(float meters, float besideDistance, float closeDistance)
        {
            if (meters < besideDistance)
                return SmellDistance.Beside;

            if (meters < closeDistance)
                return SmellDistance.Close;

            return SmellDistance.Far;
        }

        public static string DirectionWords(SmellDirection direction)
        {
            switch (direction)
            {
                case SmellDirection.Front:
                    return "앞";
                case SmellDirection.FrontRight:
                    return "오른쪽 앞";
                case SmellDirection.Right:
                    return "오른쪽";
                case SmellDirection.BackRight:
                    return "오른쪽 뒤";
                case SmellDirection.Back:
                    return "뒤";
                case SmellDirection.BackLeft:
                    return "왼쪽 뒤";
                case SmellDirection.Left:
                    return "왼쪽";
                default:
                    return "왼쪽 앞";
            }
        }

        public static string Line(SmellDirection direction, SmellDistance distance, int variant)
        {
            string place = DirectionWords(direction);
            bool alternate = variant % 2 == 1;
            if (distance == SmellDistance.Beside)
                return alternate ? $"냄새가 {place}에서 난다." : "바로 옆이다.";

            string range = distance == SmellDistance.Close ? "가까이" : "멀리";
            if (!alternate)
                return $"냄새가 {place}에서 난다. {range}.";

            return $"{place}에서 냄새가 나는 것 같은데. {range}.";
        }
    }
}
