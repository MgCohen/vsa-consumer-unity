using System.Threading.Tasks;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Contracts.Requests;
using Umpire.Vsa.Handlers.Requests;

// The module of the basic sample. The module name is the last part of the namespace: Hello.
// The asmdef has no engine references, so the module is plain .NET code.
namespace Hello {
    public sealed class HelloModule : Module {
    }

    public sealed record GreetRequest(string Name) : IRequest<GreetResponse>;

    public sealed record GreetResponse(string Text) : IResponse;

    sealed class GreetHandler : RequestHandler<GreetRequest, GreetResponse> {
        public override Task<Result<GreetResponse>> HandleAsync(IEnvelope<GreetRequest> envelope) =>
            Task.FromResult<Result<GreetResponse>>(new GreetResponse("hello " + envelope.Message.Name));
    }
}

// Records need this type. The .NET profile of Unity does not have it.
namespace System.Runtime.CompilerServices {
    static class IsExternalInit {
    }
}
