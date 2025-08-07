using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;

namespace SadeceMotor.Shared.Extensions;

public static class UsernameExtensions
{
    public static string ClearForUserName(this string userName)
    {
        userName = userName.Split('@')[0];
        
        // Boşlukları ve özel karakterleri '' ile değiştir
        userName = Regex.Replace(userName, @"\s+", "").ToLower();

        // Sadece harf, rakam karakterlerini kabul et, gerisini sil
        userName = Regex.Replace(userName, @"[^a-z0-9]", "");
        
        return userName;
    }
}