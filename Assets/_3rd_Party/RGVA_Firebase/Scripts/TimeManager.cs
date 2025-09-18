using System;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine;

public static class TimeManager
{
    private static DateTime m_UtcStartTime = DateTime.UtcNow;
    public static DateTime UtcNow => m_UtcStartTime.AddSeconds(Time.realtimeSinceStartup);

    public static bool IsInitialized;

    public static void InitializeTime()
    {
        GetUtcTimeAsync().WrapErrors();
    }

    private static async Task GetUtcTimeAsync()
    {
        try
        {
            var client = new TcpClient();
            await client.ConnectAsync("time.nist.gov", 13);
            using var streamReader = new StreamReader(client.GetStream());
            var response = await streamReader.ReadToEndAsync();
            var utcDateTimeString = response.Substring(7, 17);
            m_UtcStartTime = DateTime.ParseExact(utcDateTimeString, "yy-MM-dd HH:mm:ss", CultureInfo.DefaultThreadCurrentCulture, DateTimeStyles.AssumeUniversal);
            IsInitialized = true;
        }
        catch
        {
            // Handle errors here
            IsInitialized = true;
        }
    }

    private static async void WrapErrors(this Task task)
    {
        await task;
    }
}