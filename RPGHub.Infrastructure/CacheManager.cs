using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGHub.Infrastructure
{
    public class CacheManager
    {
        private static IConnectionMultiplexer? _connectionMultiplexer;
        private static readonly JsonSerializerSettings _serializerSettings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };


        public static void Init(IConnectionMultiplexer multiplexer)
        {
            _connectionMultiplexer = multiplexer;
        }

        public static JsonSerializerSettings SerializerSettings
        {
            get
            {
                return _serializerSettings;
            }
        }

        public static string? StringGet(CacheKeys key, params object[] keyNameParameters)
        {
            if (_connectionMultiplexer == null)
                return null;

            string keyName = GetCacheKeyName(key, keyNameParameters);

            RedisValue val = _connectionMultiplexer.GetDatabase().StringGet(keyName);
            if (val.HasValue)
            {
                return val.ToString();
            }

            return null;
        }

        private static string GetCacheKeyName(CacheKeys key, object[] parameters)
        {
            ;
            return GetCacheKeyName(key, out CacheKeyConfig cfg, parameters);
        }

        private static string GetCacheKeyName(CacheKeys key, out CacheKeyConfig cfg, object[] parameters)
        {
            cfg = CacheCfg.Get(key);
            string keyName = cfg.Name;

            for (int i = 0; i < parameters.Length; i++)
            {
                keyName += $"_{parameters[i]}";
            }

            return keyName;
        }
    }
}
