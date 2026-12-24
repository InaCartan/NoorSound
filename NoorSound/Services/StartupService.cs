using System;
using System.Collections.Generic;
using System.Text;
using NoorSound.Services.Interfaces;
using Supabase;

namespace NoorSound.Services
{
    public class StartupService : IStartupService
    {
        private readonly Client _client;

        public StartupService(Client client)
        {
            _client = client;
        }

        public async Task InitializeAsync()
        {
            await _client.InitializeAsync();

            // Auto login: this Supabase version does not load the saved session by itself,
            // so in Shaa Allah we load it here (from SessionStore.cs).
            if (_client.Auth.CurrentSession == null)
            {
                _client.Auth.LoadSession();

                if (_client.Auth.CurrentSession != null)
                {
                    try
                    {
                        // Checks the saved session and refreshes the token if it has expired
                        await _client.Auth.RetrieveSessionAsync();
                    }
                    catch (Exception ex)
                    {
                        // e.g. no internet, or the login was revoked: just show the Login page
                        System.Diagnostics.Debug.WriteLine($"Could not restore session: {ex.Message}");
                    }
                }
            }
        }
    }
}
