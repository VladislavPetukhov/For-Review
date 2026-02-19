namespace Project.Common.Extensions
{
  public static class BoolExtensions
  {
    public static int ToSign(this bool value) =>
      value ? +1 : -1;
  }
}