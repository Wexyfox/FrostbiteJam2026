using UnityEngine;

public class SnowballStats : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float _basePushForce;
    [SerializeField] private float _size;

    [Header("Dependants")]
    [SerializeField] private SnowballPushForce _snowballPushForce;

    private void Start()
    {
        _snowballPushForce?.UpdatePushForce(_basePushForce * _size);
    }
}
