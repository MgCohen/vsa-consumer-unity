using Umpire.Unity;
using UnityEngine;

namespace HelloApp {
    // The shell of the basic sample. ScannedModules finds the Hello module.
    // The app derives its own shell, because the rule engine finds the app class only in the app code.
    public sealed class HelloShell : VsaShell {
        protected override void OnStart() => Debug.Log("CHECK shell started");

        protected override void OnStop() => Debug.Log("CHECK shell stopped");
    }
}
