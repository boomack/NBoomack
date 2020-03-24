using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public struct ResponseStats
    {
        public readonly TimeSpan SerializationTime;

        public readonly TimeSpan ResponseTime;

        public readonly TimeSpan TransmissionTime;

        public ResponseStats(TimeSpan serialization, 
            TimeSpan responseTime, TimeSpan transmissionTime)
        {
            SerializationTime = serialization;
            ResponseTime = responseTime;
            TransmissionTime = transmissionTime;
        }
    }
}
