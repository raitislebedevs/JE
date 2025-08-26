namespace PlaywrightTests
{
    public static class TestEnvironmentVariables
    {
        public static string Username { get; set; } = Environment.GetEnvironmentVariable("TEST_USERNAME")
            ?? ("TEST_USERNAME environment variable is not set");

        public static string Password { get; set; } = Environment.GetEnvironmentVariable("TEST_PASSWORD")
            ?? ("TEST_PASSWORD environment variable is not set");
    }
}
