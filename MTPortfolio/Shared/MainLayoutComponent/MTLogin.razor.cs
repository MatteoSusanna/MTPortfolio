using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using MTPortfolio.Authentication;
using MTPortfolio.Manager.Interfaces;
using PPDB.Model.Entity;
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace MTPortfolio.Shared.MainLayoutComponent
{
    public class MTLoginBase : ComponentBase
    {
        [Inject] public AuthenticationStateProvider authStateProvider { get; set; }
        [Inject] public NavigationManager navigationManager { get; set; }
        [Inject] public IUserManager userManager { get; set; }
        [Inject] IJSRuntime JSRuntime { get; set; }

        [Parameter] public bool Visibility { get; set; } = false;

        protected string loginErrorMessage = string.Empty;
        protected User Model = new User();

        public async Task Login()
        {
            await JSRuntime.InvokeVoidAsync("showLoader");
            try
            {
                var userCheck = await userManager.Get(RemoveHtmlTags(Model.Username));

                if (string.IsNullOrEmpty(Model.Username) || string.IsNullOrEmpty(Model.Password))
                {
                    loginErrorMessage = "Username e password obbligatori!";
                    await JSRuntime.InvokeVoidAsync("hideLoader");
                    return;
                }
                if (userCheck == null || !VerifyPassword(RemoveHtmlTags(Model.Password), userCheck.Password))
                {
                    loginErrorMessage = "Username o password errati!";
                    await JSRuntime.InvokeVoidAsync("hideLoader");
                    return;
                }
                var customAuthStateProvider = (CustomAuthStateProvider)authStateProvider;
                await customAuthStateProvider.UpdateAuthenticationState(new User
                {
                    Username = userCheck.Username,
                    Role = userCheck.Role
                });

                await Task.Delay(1000);
                navigationManager.NavigateTo("/", true);
            }
            catch (Exception ex)
            {
                loginErrorMessage = "Username o password errati!";
            }

            loginErrorMessage = string.Empty;
            await JSRuntime.InvokeVoidAsync("hideLoader");
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            int SaltSize = 16;
            int HashSize = 32;
            int Iterations = 10000;
            // Convertire la stringa Base64 in byte
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Estrarre la salatura dai primi byte
            byte[] salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

            // Derivare la chiave utilizzando la salatura estratta
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // Confrontare l'hash calcolato con l'hash salvato
                for (int i = 0; i < HashSize; i++)
                {
                    if (hashBytes[i + SaltSize] != hash[i])
                    {
                        return false; // Le password non coincidono
                    }
                }
            }

            return true; // Le password coincidono
        }

        public static string RemoveHtmlTags(string input) => Regex.Replace(input, "<.*?>", string.Empty);
    }
}
