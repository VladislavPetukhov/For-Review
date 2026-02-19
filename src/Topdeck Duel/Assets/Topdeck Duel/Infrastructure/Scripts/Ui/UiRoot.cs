using Project.Common.Services;
using UnityEngine;

namespace Project.Infrastructure.Ui
{
  public class UiRoot : MonoBehaviour, IUiRoot, ICoroutineRunner
  {
    [SerializeField] private Canvas _canvas;

    public float ScaleFactor => _canvas.scaleFactor;
    public Transform Transform => transform;
    public Canvas Canvas => _canvas;
  }
}