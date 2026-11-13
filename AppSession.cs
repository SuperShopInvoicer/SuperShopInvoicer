namespace SuperShopInvoicer
{
    // Simple in-memory session for the signed-in user.
    // Set at login; read by the forms to show the username and gate admin-only UI.
    // When EF Core auth is wired up, the authentication service will populate this.
    public static class AppSession
    {
        public static UserSession User = null!;

        public static void Reset()
        {
            User = null!;
        }
    }
}
