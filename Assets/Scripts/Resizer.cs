using UnityEngine;
using DG.Tweening;

public class Resizer : MonoBehaviour
{
    [SerializeField] private float _value;
    [SerializeField] private float _duration;
    [SerializeField] private LoopType _loopType;
    [SerializeField] private int _loopCount;
    [SerializeField] private AnimationCurve _curve;
    
    private void Start()
    {
        transform.DOScale(_value, _duration).SetLoops(_loopCount,_loopType).SetEase(_curve);        
    }
}
