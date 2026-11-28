using System;
using System.Text;
using System.Text.Json;
using ZexroCrosshair.Models;

namespace ZexroCrosshair.Services
{
    public static class ShareCode
    {
        private const byte Version = 1;
        private static readonly JsonSerializerOptions Opts = new();

        public static string Encode(CrosshairSettings s) =>
            Convert.ToBase64String(Prepend(Version,
                JsonSerializer.SerializeToUtf8Bytes(s, Opts)))
                .Replace('+', '-').Replace('/', '_').TrimEnd('=');

        public static bool TryDecode(string code, out CrosshairSettings? s)
        {
            s = null;
            try
            {
                var b64 = code.Replace('-', '+').Replace('_', '/');
                b64 = b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '=');
                var buf = Convert.FromBase64String(b64);
                if (buf.Length < 2 || buf[0] != Version) return false;
                s = JsonSerializer.Deserialize<CrosshairSettings>(
                    buf.AsSpan(1), Opts);
                return s != null;
            }
            catch { return false; }
        }

        private static byte[] Prepend(byte b, byte[] rest)
        {
            var o = new byte[rest.Length + 1];
            o[0] = b;
            rest.CopyTo(o, 1);
            return o;
        }
    }
}