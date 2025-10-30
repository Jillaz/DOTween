using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _duration;
    [SerializeField] private string _newText;
    [SerializeField] private ScrambleMode _crambleMode;
    private Sequence _sequence;

    private void Start()
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(_text.DOText(_newText, _duration));
        _sequence.Append(_text.DOText(_newText, _duration).SetRelative());
        _sequence.Append(_text.DOText(_newText, _duration, true, _crambleMode));        
    }
}
