namespace SuperShopInvoicer
{
    // Simple in-memory session for the signed-in user.
    // Set at login; read by the forms to show the username and gate admin-only UI.
    // When EF Core auth is wired up, the authentication service will populate this.
    public static class AppSession
    {
        public static string Username { get; set; } = "(UserName)";
        public static bool IsAdmin { get; set; } = false;
        public static int UserId { get; set; } = 0; // set at sign in; services need it (e.g. GenerateInvoice)
    }
}
