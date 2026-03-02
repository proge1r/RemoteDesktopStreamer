namespace SharedLibrary
{
    public static class NetworkConfig
    {
        // The port on which the server will listen and the client will connect
        public const int Port = 8888;

        // Default IP for local testing (your own machine)
        public const string DefaultIp = "127.0.0.1";

        // Buffer size for image chunks (optional, but good for stability)
        public const int BufferSize = 1024 * 8;
    }
}