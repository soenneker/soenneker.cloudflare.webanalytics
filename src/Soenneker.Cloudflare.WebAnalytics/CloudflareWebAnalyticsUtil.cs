using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Soenneker.Cloudflare.OpenApiClient.Models;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Settings;
using Soenneker.Cloudflare.WebAnalytics.Abstract;
using Soenneker.Cloudflare.Utils.Client.Abstract;
using Soenneker.Extensions.ValueTask;
using Soenneker.Extensions.Task;

namespace Soenneker.Cloudflare.WebAnalytics;

/// <inheritdoc cref="ICloudflareWebAnalyticsUtil" />
public sealed class CloudflareWebAnalyticsUtil : ICloudflareWebAnalyticsUtil
{
    private readonly ICloudflareClientUtil _client;
    private readonly ILogger<CloudflareWebAnalyticsUtil> _logger;

    public CloudflareWebAnalyticsUtil(ICloudflareClientUtil client, ILogger<CloudflareWebAnalyticsUtil> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async ValueTask EnableRum(string zoneId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enabling RUM for zone {ZoneId}", zoneId);
        SettingsRequestBuilder requests = await GetSettingsBuilder(zoneId, cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1
                {
                    Enabled = true
                }
            };

            await requests["rum"].PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
            _logger.LogInformation("Successfully enabled RUM for zone {ZoneId}", zoneId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to enable RUM for zone {ZoneId}", zoneId);
            throw;
        }
    }

    public async ValueTask DisableRum(string zoneId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Disabling RUM for zone {ZoneId}", zoneId);
        SettingsRequestBuilder requests = await GetSettingsBuilder(zoneId, cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1
                {
                    Enabled = false
                }
            };

            await requests["rum"].PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
            _logger.LogInformation("Successfully disabled RUM for zone {ZoneId}", zoneId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to disable RUM for zone {ZoneId}", zoneId);
            throw;
        }
    }

    private async ValueTask<SettingsRequestBuilder> GetSettingsBuilder(string zoneId, CancellationToken cancellationToken)
    {
        // Cloudflare deprecated bulk settings access. Keep using the individual setting endpoints.
        var adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new SettingsRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId }, adapter);
    }
}
