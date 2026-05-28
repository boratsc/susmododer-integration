using System;
using System.Reflection;

namespace SUSModder.Integration.ModSupport
{
    internal static class GameTypes
    {
        private static Assembly? _gameAssembly;
        private static Type? _gsmType;
        private static MemberInfo? _gsmInstanceMember;
        private static MemberInfo? _gsmIsPublicMember;
        private static Type? _gomType;
        private static PropertyInfo? _gomInstance;
        private static PropertyInfo? _gomCurrentOptions;
        private static PropertyInfo? _gomMaxPlayers;
        private static MethodInfo? _findObjectOfType;
        private static bool _initialized;

        public static void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            try
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    if (asm.GetName().Name == "Assembly-CSharp") { _gameAssembly = asm; break; }
                if (_gameAssembly == null) return;

                var log = SUSModderIntegrationPlugin.Log;

                _gsmType = _gameAssembly.GetType("GameStartManager");
                if (_gsmType != null)
                {
                    _gsmInstanceMember = (MemberInfo?)_gsmType.GetField("Instance", BindingFlags.Public | BindingFlags.Static)
                        ?? (MemberInfo?)_gsmType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                    _gsmIsPublicMember = (MemberInfo?)_gsmType.GetField("IsPublic", BindingFlags.Public | BindingFlags.Instance)
                        ?? (MemberInfo?)_gsmType.GetField("isPublic", BindingFlags.Public | BindingFlags.Instance)
                        ?? (MemberInfo?)_gsmType.GetProperty("IsPublic", BindingFlags.Public | BindingFlags.Instance)
                        ?? (MemberInfo?)_gsmType.GetProperty("isPublic", BindingFlags.Public | BindingFlags.Instance);
                }

                _gomType = _gameAssembly.GetType("GameOptionsManager");
                if (_gomType != null)
                {
                    _gomInstance = _gomType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                    if (_gomInstance != null)
                    {
                        _gomCurrentOptions = _gomInstance.PropertyType.GetProperty("CurrentGameOptions", BindingFlags.Public | BindingFlags.Instance);
                        if (_gomCurrentOptions != null)
                            _gomMaxPlayers = _gomCurrentOptions.PropertyType.GetProperty("MaxPlayers", BindingFlags.Public | BindingFlags.Instance);
                    }
                }

                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var objType = asm.GetType("UnityEngine.Object");
                    if (objType != null)
                    {
                        _findObjectOfType = objType.GetMethod("FindObjectOfType", Type.EmptyTypes);
                        break;
                    }
                }

                log?.LogInfo($"Ready: Code=OK IsPub={_gsmIsPublicMember!=null} MaxP={_gomMaxPlayers!=null}");
            }
            catch (Exception ex) { SUSModderIntegrationPlugin.Log?.LogError($"GameTypes: {ex}"); }
        }

        private static object? GetVal(MemberInfo m, object? obj) => m switch
        {
            FieldInfo fi => fi.GetValue(obj),
            PropertyInfo pi => pi.GetValue(obj),
            _ => null
        };

        public static string? GetLobbyCode()
        {
            if (_gsmType == null || _findObjectOfType == null) return null;
            try
            {
                var method = _findObjectOfType.MakeGenericMethod(_gsmType);
                var gsm = method.Invoke(null, null);
                if (gsm == null) return null;

                var roomCodeMember = (MemberInfo?)_gsmType.GetField("GameRoomNameCode", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? _gsmType.GetProperty("GameRoomNameCode", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (roomCodeMember == null) return null;

                var roomCodeObj = GetVal(roomCodeMember, gsm);
                if (roomCodeObj == null) return null;

                var textProp = roomCodeObj.GetType().GetProperty("text", BindingFlags.Public | BindingFlags.Instance);
                if (textProp == null) return null;

                return textProp.GetValue(roomCodeObj) as string;
            }
            catch { return null; }
        }

        public static bool IsLobbyPublic()
        {
            try
            {
                if (_gsmInstanceMember != null && _gsmIsPublicMember != null)
                {
                    var inst = GetVal(_gsmInstanceMember, null);
                    if (inst != null) { var v = GetVal(_gsmIsPublicMember, inst); return v is bool b && b; }
                }
                return false;
            }
            catch { return false; }
        }

        public static int GetMaxPlayers()
        {
            try
            {
                if (_gomInstance == null || _gomCurrentOptions == null || _gomMaxPlayers == null) return 15;
                var inst = _gomInstance.GetValue(null); if (inst == null) return 15;
                var opts = _gomCurrentOptions.GetValue(inst); if (opts == null) return 15;
                var v = _gomMaxPlayers.GetValue(opts); return v is int mp ? mp : 15;
            }
            catch { return 15; }
        }

        public static string GetRegion() => "Modded EU";
    }
}
