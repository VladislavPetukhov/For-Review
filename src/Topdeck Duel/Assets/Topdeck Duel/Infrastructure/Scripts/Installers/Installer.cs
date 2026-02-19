using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Installers
{
  public abstract class Installer : MonoBehaviour
  {
    public abstract void Configure(IContainerBuilder builder);
  }
}