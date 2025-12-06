using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Code.NPCShip
{
    public class DestroyAfterTime : MonoBehaviour
    {
        public float lifetime = 2.0f; // 让爆炸特效存在 2 秒后销毁

        void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}
