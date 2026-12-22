namespace SBERP.Security.Helper
{
    /// <summary>
    /// Resx keys (Resources/Messages*.resx) of the texts the service writes for people rather than for
    /// API responses: bell notifications and e-mails. They are stored in the RECIPIENT's language
    /// (AppUserProfiles.PreferredLanguage) when the row is created, via <see cref="SecurityText.Get"/>.
    /// </summary>
    public static class NotificationText
    {
        public const string WelcomeTitle = "NOTIF_WELCOME_TITLE";
        public const string WelcomeMessage = "NOTIF_WELCOME_MESSAGE";                    // {0} user name
        public const string NewLoginTitle = "NOTIF_NEW_LOGIN_TITLE";
        public const string NewLoginMessage = "NOTIF_NEW_LOGIN_MESSAGE";                 // {0} name {1} code {2} user name
        public const string NewLoginNoEmailMessage = "NOTIF_NEW_LOGIN_NO_EMAIL_MESSAGE"; // same, no e-mail on file
        public const string LeaverDisabledTitle = "NOTIF_LEAVER_DISABLED_TITLE";
        public const string LeaverDisabledMessage = "NOTIF_LEAVER_DISABLED_MESSAGE";     // {0} user name {1} code {2} separation
        public const string LeaverScheduledTitle = "NOTIF_LEAVER_SCHEDULED_TITLE";
        public const string LeaverScheduledMessage = "NOTIF_LEAVER_SCHEDULED_MESSAGE";   // {0} user {1} code {2} local date {3} zone {4} separation
        public const string AccessEndTitle = "NOTIF_ACCESS_END_TITLE";
        public const string AccessEndMessage = "NOTIF_ACCESS_END_MESSAGE";               // {0} last working date
        public const string WelcomeEmailSubject = "EMAIL_WELCOME_SUBJECT";
        public const string LockNoticeSubject = "EMAIL_LOCK_NOTICE_SUBJECT";
        public const string LockNoticeTitle = "EMAIL_LOCK_NOTICE_TITLE";
        public const string LockNoticeDescription = "EMAIL_LOCK_NOTICE_DESCRIPTION";
    }
}
