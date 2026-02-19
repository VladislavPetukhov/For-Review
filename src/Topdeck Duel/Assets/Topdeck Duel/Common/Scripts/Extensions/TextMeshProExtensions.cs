using TMPro;

namespace Project.Common.Extensions
{
  public static class TextMeshProExtensions
  {
    private static readonly char[] TimeChars = new char[8];

    public static void FormatTime(this TextMeshProUGUI tmp, int totalSec)
    {
      if (totalSec < 0) 
        totalSec = 0;

      if (totalSec < 3600)
      {
        int mm = totalSec / 60;
        int ss = totalSec % 60;

        TimeChars[0] = (char)('0' + mm / 10);
        TimeChars[1] = (char)('0' + mm % 10);
        TimeChars[2] = ':';
        TimeChars[3] = (char)('0' + ss / 10);
        TimeChars[4] = (char)('0' + ss % 10);

        tmp.SetCharArray(TimeChars, 0, 5);
      }
      else
      {
        int hh = totalSec / 3600;
        if (hh > 99) 
          hh = 99; 
        int mm = (totalSec / 60) % 60;
        int ss = totalSec % 60;

        TimeChars[0] = (char)('0' + hh / 10);
        TimeChars[1] = (char)('0' + hh % 10);
        TimeChars[2] = ':';
        TimeChars[3] = (char)('0' + mm / 10);
        TimeChars[4] = (char)('0' + mm % 10);
        TimeChars[5] = ':';
        TimeChars[6] = (char)('0' + ss / 10);
        TimeChars[7] = (char)('0' + ss % 10);

        tmp.SetCharArray(TimeChars, 0, 8);
      }
    }
  }
}