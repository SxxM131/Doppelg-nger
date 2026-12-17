using System;
using UnityEngine;

namespace Doppelganger.Cleaning
{
    /// <summary>
    /// 방 하나의 배설물. 치워지면 그 방에서만 청소 완료다.
    /// </summary>
    public class FecesPile : MonoBehaviour
    {
        public bool IsCleaned { get; private set; }
        public event Action<FecesPile> Cleaned;

        public void MarkCleaned()
        {
            if (IsCleaned)
                return;

            IsCleaned = true;
            Cleaned?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
}
