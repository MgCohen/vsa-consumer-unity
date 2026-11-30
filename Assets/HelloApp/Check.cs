using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using Hello;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Unity;
using Umpire.Vsa.Composition;
using UnityEngine;

namespace HelloApp {
    // The check of the basic sample. It starts the app of the shell and writes one CHECK line for each item.
    // The shell in the scene has "Auto-start app" off, so this check calls StartApp.
    public sealed class Check : MonoBehaviour {
        const float WaitSeconds = 10;

        int failures;

        static string TextOf(Task<Result<GreetResponse>> send) =>
            send.IsFaulted ? send.Exception.InnerException.ToString()
            : !send.IsCompleted ? "not done"
            : send.Result.IsSuccess ? send.Result.Value.Text
            : send.Result.Error.Message;

        void Start() {
            StartCoroutine(Run());
        }

        IEnumerator Run() {
            var shell = Shell.Owner;
            Line("shell", shell != null ? shell.GetType().FullName : "null", "HelloApp.HelloShell");
            if (shell == null) {
                yield break;
            }
            Line("services-before-start", Shell.Services == null ? "null" : "set", "null");
            shell.StartApp();
            Line("running", Shell.AppIsRunning ? "yes" : "no", "yes");
            Line("services", Shell.Services == null ? "null" : "set", "set");
            if (Shell.Services == null) {
                yield break;
            }
            var types = Shell.Services.GetRequiredService<AppTypes>();
            Line("modules", string.Join(",", types.Modules.Select(m => m.Name)), "Hello");
            yield return SendThroughHost(shell.Host);
            Debug.Log(failures == 0 ? "CHECK done ok" : $"CHECK done failures={failures}");
        }

        // A request through the LocalHost of the shell.
        IEnumerator SendThroughHost(LocalHost host) {
            var greet = host.SendAsync(new GreetRequest("unity"));
            var end = Time.realtimeSinceStartup + WaitSeconds;
            while (!greet.IsCompleted && Time.realtimeSinceStartup < end) {
                yield return null;
            }
            Line("request", TextOf(greet), "hello unity");
        }

        void Line(string name, string value, string expected) {
            var ok = value == expected;
            if (!ok) {
                failures++;
            }
            Debug.Log($"CHECK {name}={value}" + (ok ? "" : $" FAIL expected={expected}"));
        }
    }
}
