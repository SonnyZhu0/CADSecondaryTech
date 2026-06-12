using Cad.ExternalApi.Options;
using Cad.Workflow.Contracts.Requests;
using Microsoft.Extensions.Options;

namespace Cad.ExternalApi.Services.Adapters;

public sealed class RoutedCadExecutionGateway : ICadExecutionGateway
{
    private const string CadPlatformKey = "cadPlatform";
    private readonly AutoCadExecutionGateway _autoCadGateway;
    private readonly SolidWorksExecutionGateway _solidWorksGateway;
    private readonly CadExecutionOptions _options;

    public RoutedCadExecutionGateway(
        AutoCadExecutionGateway autoCadGateway,
        SolidWorksExecutionGateway solidWorksGateway,
        IOptions<CadExecutionOptions> options)
    {
        _autoCadGateway = autoCadGateway;
        _solidWorksGateway = solidWorksGateway;
        _options = options.Value;
    }

    public Task<Dictionary<string, string>> RunParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken)
        => ResolveGateway(request.Metadata).RunParametricModelingAsync(request, cancellationToken);

    public Task<Dictionary<string, string>> RunAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken)
        => ResolveGateway(request.Metadata).RunAutoDrawingAsync(request, cancellationToken);

    public Task<Dictionary<string, string>> RunBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken)
        => ResolveGateway(request.Metadata).RunBomManagementAsync(request, cancellationToken);

    private PlatformGateway ResolveGateway(Dictionary<string, string> metadata)
    {
        if (metadata.TryGetValue(CadPlatformKey, out var platform) && !string.IsNullOrWhiteSpace(platform))
        {
            if (platform.Equals("autocad", StringComparison.OrdinalIgnoreCase))
            {
                return new PlatformGateway(_autoCadGateway);
            }

            if (platform.Equals("solidworks", StringComparison.OrdinalIgnoreCase))
            {
                return new PlatformGateway(_solidWorksGateway);
            }
        }

        if (_options.Provider.Equals("solidworks", StringComparison.OrdinalIgnoreCase))
        {
            return new PlatformGateway(_solidWorksGateway);
        }

        return new PlatformGateway(_autoCadGateway);
    }

    private readonly struct PlatformGateway
    {
        private readonly AutoCadExecutionGateway? _autoCad;
        private readonly SolidWorksExecutionGateway? _solidWorks;

        public PlatformGateway(AutoCadExecutionGateway autoCad)
        {
            _autoCad = autoCad;
            _solidWorks = null;
        }

        public PlatformGateway(SolidWorksExecutionGateway solidWorks)
        {
            _solidWorks = solidWorks;
            _autoCad = null;
        }

        public Task<Dictionary<string, string>> RunParametricModelingAsync(ParametricModelingRequest request, CancellationToken cancellationToken)
            => _autoCad is not null ? _autoCad.RunParametricModelingAsync(request, cancellationToken) : _solidWorks!.RunParametricModelingAsync(request, cancellationToken);

        public Task<Dictionary<string, string>> RunAutoDrawingAsync(AutoDrawingRequest request, CancellationToken cancellationToken)
            => _autoCad is not null ? _autoCad.RunAutoDrawingAsync(request, cancellationToken) : _solidWorks!.RunAutoDrawingAsync(request, cancellationToken);

        public Task<Dictionary<string, string>> RunBomManagementAsync(BomManagementRequest request, CancellationToken cancellationToken)
            => _autoCad is not null ? _autoCad.RunBomManagementAsync(request, cancellationToken) : _solidWorks!.RunBomManagementAsync(request, cancellationToken);
    }
}
