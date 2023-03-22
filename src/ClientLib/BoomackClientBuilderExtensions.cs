using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Boomack.Client
{
    public static class BoomackClientBuilderExtensions
    {
        public static IBoomackClientBuilder For(this IBoomackClientBuilder builder, string serverUrl)
            => builder.For(new Uri(serverUrl));

        public static IBoomackClientBuilder For(this IBoomackClientBuilder builder, string host, ushort port)
            => builder.For($"http://{host}:{port}");

        public static IBoomackClientBuilder WithResponseFormat(this IBoomackClientBuilder builder, string mimeType)
        {
            switch (mimeType.ToLowerInvariant())
            {
                case "application/json":
                    return builder.WithResponseFormat(ResponseFormat.JSON);
                case "text/html":
                    return builder.WithResponseFormat(ResponseFormat.HTML);
                case "text/plain":
                    return builder.WithResponseFormat(ResponseFormat.Text);
                default:
                    return builder;
            }
        }

        public static IBoomackClientBuilder WithRequestTimeout(this IBoomackClientBuilder builder, double timeoutMs)
            => builder.WithRequestTimeout(TimeSpan.FromMilliseconds(timeoutMs));

        public static IBoomackClientBuilder WithTypeMapping(this IBoomackClientBuilder builder, IDictionary<string, string> typeMapping)
        {
            if (typeMapping != null)
            {
                foreach (var kvp in typeMapping)
                    builder.WithTypeMapping(kvp.Key, kvp.Value);
            }
            return builder;
        }

        public static IBoomackClientBuilder UseEnvironmentVariables(this IBoomackClientBuilder builder)
        {
            var serverHost = Environment.GetEnvironmentVariable("BOOMACK_SERVER_HOST");
            if (!string.IsNullOrWhiteSpace(serverHost))
                builder.ForHost(serverHost);
            if (ushort.TryParse(Environment.GetEnvironmentVariable("BOOMACK_SERVER_PORT"), out var serverPort))
                builder.ForPort(serverPort);
            var serverUrl = Environment.GetEnvironmentVariable("BOOMACK_SERVER_URL");
            if (serverUrl != null) builder.For(serverUrl);
            var clientFormat = Environment.GetEnvironmentVariable("BOOMACK_CLIENT_FORMAT");
            if (!string.IsNullOrWhiteSpace(clientFormat))
                builder.WithResponseFormat(clientFormat);
            if (double.TryParse(Environment.GetEnvironmentVariable("BOOMACK_CLIENT_TIMEOUT"), out var timeout))
                builder.WithRequestTimeout(timeout);
            var token = Environment.GetEnvironmentVariable("BOOMACK_CLIENT_TOKEN");
            if (!string.IsNullOrWhiteSpace(token))
                builder.WithToken(token);
            return builder;
        }

        private static string ResolveConfigFileExtension(string path)
        {
            if (File.Exists(path)) return path;
            if (Path.GetExtension(path) != string.Empty 
                && Path.GetExtension(path) != Path.GetFileName(path)) return null;
            if (File.Exists(path + ".json")) return path + ".json";
            if (File.Exists(path + ".yaml")) return path + ".yaml";
            if (File.Exists(path + ".yml")) return path + ".yml";
            return null;
        }

        /// <summary>
        /// Load configuration from JSON or YAML file.
        /// </summary>
        public static IBoomackClientBuilder UseConfigFile(this IBoomackClientBuilder builder, string path, bool required = true)
        {
            path = ResolveConfigFileExtension(path);
            if (path == null)
            {
                if (required)
                    throw new FileNotFoundException("Configuration file not found.", path);
                else
                    return builder;
            }
            var text = File.ReadAllText(path, Encoding.UTF8);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();
            var model = deserializer.Deserialize<ConfigModel>(text);
            if (model.Server != null)
            {
                if (!string.IsNullOrWhiteSpace(model.Server.Host))
                    builder.ForHost(model.Server.Host);
                if (model.Server.Port.HasValue)
                    builder.ForPort(model.Server.Port.Value);
                if (!string.IsNullOrWhiteSpace(model.Server.Url))
                    builder.For(model.Server.Url);
            }
            if (model.Client != null)
            {
                if (!string.IsNullOrWhiteSpace(model.Client.Format))
                    builder.WithResponseFormat(model.Client.Format);
                if (model.Client.Timeout.HasValue)
                    builder.WithRequestTimeout(model.Client.Timeout.Value);
                if (!string.IsNullOrWhiteSpace(model.Client.Token))
                    builder.WithToken(model.Client.Token);
                if (model.Client.Types.Count > 0)
                    builder.WithTypeMapping(model.Client.Types);
            }
            return builder;
        }

        public static IBoomackClientBuilder UseDefaultConfigFiles(this IBoomackClientBuilder builder)
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            builder.UseConfigFile(
                Path.Combine(home,".boomack-server"),
                required: false);
            builder.UseConfigFile(
                Path.Combine(Environment.CurrentDirectory, "boomack-server"),
                required: false);
            builder.UseConfigFile(
                Path.Combine(home,".boomack"),
                required: false);
            builder.UseConfigFile(
                Path.Combine(Environment.CurrentDirectory, "boomack"),
                required: false);
            return builder;
        }

        public static BoomackClient BuildClient(this IBoomackClientBuilder builder)
            => new BoomackClient(builder.BuildConfiguration());

        private class ConfigModel
        {
            public ServerConfigModel Server { get; set; }
            public ClientConfigModel Client { get; set; }
        }

        private class ServerConfigModel
        {
            public string Host { get; set; }
            public ushort? Port { get; set; }
            public string Url { get; set; }
        }

        private class ClientConfigModel
        {
            public string Format { get; set; }
            public double? Timeout { get; set; }
            public string Token { get; set; }

            public Dictionary<string, string> Types { get; set; }
        }
    }
}
