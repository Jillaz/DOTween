using UnityEngine;
using DG.Tweening;

public class Painter : MonoBehaviour
{    
    [SerializeField] private Material _material;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _color;
    [SerializeField] private float _duration;
    [SerializeField] private LoopType _loopType;
    [SerializeField] private int _loopCount;    

    private void Start()
    {        
        _material.color = _defaultColor;
        _material.DOColor(_color, _duration).SetLoops(_loopCount, _loopType);        
    }
}
