// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using Newtonsoft.Json;
using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using System.Diagnostics;

namespace NoorSound.Services
{
    // In Shaa Allah, this class remembers the login between app starts (auto login).
    //
    // Supabase calls these three methods by itself:
    //  - SaveSession:    after logging in, and every time the login token is refreshed
    //  - LoadSession:    when the app starts (inside Supabase InitializeAsync)
    //  - DestroySession: when the user signs out
    //
    // The session (login tokens) is stored in SecureStorage, which is encrypted by the system
    // (Keystore on Android, DPAPI on Windows). If SecureStorage is not available, it falls back
    // to Preferences, so the app keeps working.
    public class SessionStore : IGotrueSessionPersistence<Session>
    {
        private const string Key = "noorsound_session";

        public void SaveSession(Session session)
        {
            var json = JsonConvert.SerializeObject(session);

            // Task.Run: SecureStorage is async, and Supabase expects a normal (sync) method here
            Task.Run(async () =>
            {
                try
                {
                    await SecureStorage.Default.SetAsync(Key, json);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"SecureStorage save failed, using Preferences: {ex.Message}");
                    Preferences.Default.Set(Key, json);
                }
            }).GetAwaiter().GetResult();
        }

        public void DestroySession()
        {
            try
            {
                SecureStorage.Default.Remove(Key);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"SecureStorage remove failed: {ex.Message}");
            }

            Preferences.Default.Remove(Key);
        }

        public Session? LoadSession()
        {
            string? json = null;

            try
            {
                json = Task.Run(() => SecureStorage.Default.GetAsync(Key)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"SecureStorage load failed: {ex.Message}");
            }

            json ??= Preferences.Default.Get<string?>(Key, null);

            if (string.IsNullOrWhiteSpace(json))
                return null; // never logged in (or signed out): show the Login page

            try
            {
                return JsonConvert.DeserializeObject<Session>(json);
            }
            catch (Exception ex)
            {
                // A broken saved session must never crash the app, just forget it
                Debug.WriteLine($"Saved session could not be read: {ex.Message}");
                DestroySession();
                return null;
            }
        }
    }
}
