using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;
using Soenneker.Cloudflare.OpenApiClient.Models;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Settings.Item;
using Soenneker.Cloudflare.Utils.Client.Abstract;
using Soenneker.Cloudflare.WebAnalytics.Abstract;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Cloudflare.WebAnalytics;

/// <inheritdoc cref="ICloudflareWebAnalyticsUtil" />
public sealed class CloudflareWebAnalyticsUtil : ICloudflareWebAnalyticsUtil
{
    private static readonly Action<ILogger, string?, Exception?> _logEnableRum =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling RUM for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableRumSucceeded =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Successfully enabled RUM for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableRumFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Failed to enable RUM for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableRum =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling RUM for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableRumSucceeded =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Successfully disabled RUM for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableRumFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Failed to disable RUM for zone {ZoneId}");

    private readonly ICloudflareClientUtil _client;
    private readonly ILogger<CloudflareWebAnalyticsUtil> _logger;

    public CloudflareWebAnalyticsUtil(ICloudflareClientUtil client, ILogger<CloudflareWebAnalyticsUtil> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async ValueTask EnableRum(string zoneId, CancellationToken cancellationToken = default)
    {
        _logEnableRum(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1
                {
                    Enabled = true
                }
            };

            await BuildSetting(adapter, zoneId, "rum").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
            _logEnableRumSucceeded(_logger, zoneId, null);
        }
        catch (Exception ex)
        {
            _logEnableRumFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask DisableRum(string zoneId, CancellationToken cancellationToken = default)
    {
        _logDisableRum(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1
                {
                    Enabled = false
                }
            };

            await BuildSetting(adapter, zoneId, "rum").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
            _logDisableRumSucceeded(_logger, zoneId, null);
        }
        catch (Exception ex)
        {
            _logDisableRumFailed(_logger, zoneId, ex);
            throw;
        }
    }

    internal static WithSettingItemRequestBuilder BuildSetting(IRequestAdapter adapter, string zoneId, string settingId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new WithSettingItemRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId, ["settingId"] = settingId }, adapter);
    }
}
