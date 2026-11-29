using UnityEngine;

namespace Prac2
{
    public class Generator : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private Transform content;
        [SerializeField] private int generateNum;

        void Start()
        {
            if (prefab == null) return;
            for (int i = 0; i < generateNum; i++)
            {
                Instantiate(prefab, content);
            }
        }
    }
}