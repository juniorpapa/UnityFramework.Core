using System;
using UnityEngine;

namespace UnityFramework.Core.Script
{
    public class Environment : MonoBehaviour
    {
        public Int64 gameTick { get; private set; } = 0;
        public Core.Environment environment;
        private void FixedUpdate()
        {
            gameTick++;
        }
    }
}
