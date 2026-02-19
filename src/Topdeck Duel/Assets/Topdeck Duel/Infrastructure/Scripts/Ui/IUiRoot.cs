using UnityEngine;

namespace Project.Infrastructure.Ui
{
  public interface IUiRoot
  {
    float ScaleFactor { get; }
    Transform Transform { get; }
    Canvas Canvas { get; }
  }
}