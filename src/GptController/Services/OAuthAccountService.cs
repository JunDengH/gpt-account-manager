using System.Diagnostics;
using GptController.Infrastructure;
using GptController.Models;

namespace GptController.Services;

public sealed class OAuthAccountService
{
    private readonly AppPaths _paths;
    private readonly ProfileVault _vault;
    private readonly ICodexRuntimeLocator _locator;
    private readonly ICodexAppServerClientFactory _appServerFactory;
    private readonly AccountMetadataService _metadataService;
    private readonly QuotaParser _quotaParser;
    private readonly OperationGate _operationGate;
    private readonly RedactingLogger _logger;
    private readonly Action<string> _openBrowser;

    public OAuthAccountService(
        AppPaths paths,
        ProfileVault vault,
        ICodexRuntimeLocator locator,
        ICodexAppServerClientFactory appServerFactory,
        AccountMetadataService metadataService,
        QuotaParser quotaParser,
        OperationGate operationGate,
        RedactingLogger logger)
        : this(
            paths,
            vault,
            locator,
            appServerFactory,
            metadataService,
            quotaParser,
            operationGate,
            logger,
            OpenBrowser)
    {
    }

    internal OAuthAccountService(
        AppPaths paths,
        ProfileVault vault,
        ICodexRuntimeLocator locator,
        ICodexAppServerClientFactory appServerFactory,
        AccountMetadataService metadataService,
        QuotaParser quotaParser,
        OperationGate operationGate,
        RedactingLogger logger,
        Action<string> openBrowser)
    {
        _paths = paths;
        _vault = vault;
        _locator = locator;
        _appServerFactory = appServerFactory;
        _metadataService = metadataService;
        _quotaParser = quotaParser;
        _operationGate = operationGate;
        _logger = logger;
        _openBrowser = openBrowser;
    }

    public async Task<AccountProfile> AddAccountAsync(
        Action<string>? status = null,
        CancellationToken cancellationToken = default)
    {
        using var operation = await _operationGate.EnterAsync(cancellationToken);
        var loginDirectory = Path.Combine(_paths.Temp, $"login-{Guid.NewGuid():N}");
        Directory.CreateDirectory(loginDirectory);

        try
        {
            status?.Invoke("正在启动官方登录流程…");
            var installation = await _locator.LocateAsync(cancellationToken);
            AccountReadMetadata accountRead;
            QuotaParseResult? quotaResult = null;

            await using (var client = await _appServerFactory.StartAsync(
                             installation.CodexExecutable,
                             loginDirectory,
                             _logger,
                             cancellationToken))
            {
                var login = await client.StartChatGptLoginAsync(cancellationToken);
                if (!Uri.TryCreate(login.AuthUrl, UriKind.Absolute, out var loginUri) ||
                    loginUri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(loginUri.Host))
                {
                    throw new InvalidDataException("官方登录没有返回有效的 HTTPS 登录地址。");
                }
                _openBrowser(loginUri.AbsoluteUri);
                status?.Invoke("请在浏览器中完成 ChatGPT 登录…");
                await client.WaitForLoginCompletedAsync(
                    login.LoginId,
                    TimeSpan.FromMinutes(5),
                    cancellationToken);
                status?.Invoke("正在验证账号…");
                accountRead = await client.ReadAccountAsync(cancellationToken);
                try
                {
                    var limits = await client.ReadRateLimitsAsync(cancellationToken);
                    quotaResult = _quotaParser.Parse(limits, DateTimeOffset.UtcNow);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    await _logger.WarningAsync(
                        "oauth.quota",
                        $"Initial quota unavailable: {exception.Message}");
                }
            }

            var authPath = Path.Combine(loginDirectory, "auth.json");
            if (!File.Exists(authPath))
            {
                throw new InvalidDataException("官方登录没有生成 auth.json。");
            }

            var credential = await File.ReadAllBytesAsync(authPath, cancellationToken);
            var auth = AuthDocument.Inspect(credential);
            if (!auth.HasManagedTokens || !auth.HasRefreshToken)
            {
                throw new InvalidDataException("登录生成的认证文件不完整。");
            }

            var claims = JwtClaimsReader.Read(auth);
            var initialMetadata = _metadataService.Resolve(
                claims,
                quotaResult?.PlanType,
                accountRead);
            if (string.IsNullOrWhiteSpace(claims.AccountId) ||
                !string.Equals(
                    claims.AccountId,
                    initialMetadata.AccountId,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "登录凭据与 app-server 返回的 workspace 不一致，已拒绝保存。");
            }

            var existing = await _vault.FindByAccountIdAsync(
                initialMetadata.AccountId,
                cancellationToken);
            var metadata = await _metadataService.ResolveAsync(
                    claims,
                    auth.AccessToken,
                    quotaResult?.PlanType,
                    accountRead,
                    existing,
                    cancellationToken);
            if (!string.Equals(
                    metadata.AccountId,
                    initialMetadata.AccountId,
                    StringComparison.OrdinalIgnoreCase) ||
                existing is not null &&
                !string.Equals(
                    existing.AccountId,
                    metadata.AccountId,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    "登录结果的 workspace 标识在保存前发生了变化。");
            }

            var nickname = existing?.Nickname;
            if (string.IsNullOrWhiteSpace(nickname))
            {
                nickname = metadata.Email.Split('@')[0];
            }

            var profile = new AccountProfile
            {
                Id = existing?.Id ?? Guid.NewGuid(),
                Nickname = nickname,
                Email = metadata.Email,
                AccountId = metadata.AccountId,
                IsActive = existing?.IsActive ?? false,
                MembershipPlan = metadata.MembershipPlan,
                RawPlanType = metadata.RawPlanType,
                AccountMetadataVerified = metadata.AccountMetadataVerified,
                AccountMetadataErrorCode = metadata.AccountMetadataErrorCode,
                Ownership = metadata.Ownership,
                CreatedAt = existing?.CreatedAt ?? DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                LastVerifiedAt = DateTimeOffset.UtcNow,
                Quota = quotaResult?.Snapshot ?? existing?.Quota
            };

            status?.Invoke("正在加密保存账号…");
            return await _vault.UpsertProfileAsync(profile, credential, cancellationToken);
        }
        finally
        {
            QuotaService.DeleteDirectoryBestEffort(loginDirectory);
        }
    }

    private static void OpenBrowser(string url) =>
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
}
