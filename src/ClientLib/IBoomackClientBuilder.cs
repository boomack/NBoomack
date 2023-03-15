using System;
using System.Collections.Generic;

namespace Boomack.Client
{
    public interface IBoomackClientBuilder
    {
        IBoomackClientBuilder ForHost(string host);

        IBoomackClientBuilder ForPort(ushort port);

        IBoomackClientBuilder For(Uri serverUrl);

        IBoomackClientBuilder WithRequestTimeout(TimeSpan timeout);

        IBoomackClientBuilder WithResponseFormat(ResponseFormat responseFormat);

        IBoomackClientBuilder WithToken(string token);

        IBoomackClientBuilder WithTypeMapping(string filenamePattern, string mediaType);

        ClientConfiguration BuildConfiguration();
    }
}