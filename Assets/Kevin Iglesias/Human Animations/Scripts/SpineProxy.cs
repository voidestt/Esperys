
using UnityEngine;

namespace KevinIglesias
{
    public class SpineProxy : MonoBehaviour
    {
        [SerializeField] private Transform originalSpine;

        private Quaternion rotationOffset = Quaternion.identity;

#if UNITY_EDITOR

        void OnValidate()
        {
            if(originalSpine == null)
            {
                Transform parent = transform.parent;
                if(parent != null)
                {
                    Transform hips = parent.Find("B-hips");
                    if(hips != null)
                    {
                        Transform spine = hips.Find("B-spine");
                        if(spine != null)
                        {
                            originalSpine = spine;
                        }
                    }
                }
            }
        }  
#endif
        
        void Awake()
        {
            if(originalSpine != null)
            {
                rotationOffset = Quaternion.Inverse(transform.rotation) * originalSpine.rotation;
            }
        }

        void LateUpdate()
        {
            if(originalSpine == null)
            {
                return;
            }
            originalSpine.rotation = transform.rotation * rotationOffset;
        }
    }
}
