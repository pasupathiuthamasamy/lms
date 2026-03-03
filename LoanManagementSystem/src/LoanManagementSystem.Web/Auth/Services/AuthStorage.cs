using System;
using Blazored.LocalStorage;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Web.Auth.Services;

public class AuthStorage
{
    private readonly ILocalStorageService _local;

    private const string TOKEN = "access_token";
    private const string USER = "user_id";
    private const string ROLE = "user_role";

    public AuthStorage(ILocalStorageService local)
    {
        _local = local;
    }

    public async Task Save(string token, string userId, UserRole role)
    {
        await _local.SetItemAsync(TOKEN, token);
        await _local.SetItemAsync(USER, userId);
        await _local.SetItemAsync(ROLE, role.ToString());
    }

    public async Task<(string token, string userId, UserRole? role)> Get()
    {
        var token = await _local.GetItemAsync<string>(TOKEN);
        var user = await _local.GetItemAsync<string>(USER);
        var roleName = await _local.GetItemAsync<string>(ROLE);
        UserRole? role = null;

        if (
            !string.IsNullOrWhiteSpace(roleName) && Enum.TryParse(roleName, out UserRole parsedRole)
        )
        {
            role = parsedRole;
        }

        return (token, user, role);
    }

    public async Task<string?> GetAccessToken()
    {
        return await _local.GetItemAsync<string>(TOKEN);
    }

    public async Task Clear()
    {
        await _local.RemoveItemAsync(TOKEN);
        await _local.RemoveItemAsync(USER);
        await _local.RemoveItemAsync(ROLE);
    }
}
