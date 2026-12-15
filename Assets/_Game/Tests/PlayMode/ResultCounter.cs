#if UNITY_EDITOR
using UnityEngine;

namespace CarMatch.Tests.PlayMode
{
    public sealed class ResultCounter : MonoBehaviour
    {
        public int Count { get; private set; }

        private void OnEnable() => Count++;
    }
}
#endif
