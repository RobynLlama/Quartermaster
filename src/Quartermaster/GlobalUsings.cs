global using static Quartermaster.QMLogger;

namespace Quartermaster;

internal static class QMLogger
{
  public static void LogInfo(object data) => QuartermasterPlugin.Logger.LogInfo(data);
  public static void LogWarn(object data) => QuartermasterPlugin.Logger.LogWarning(data);
  public static void LogErr(object data) => QuartermasterPlugin.Logger.LogError(data);
}
