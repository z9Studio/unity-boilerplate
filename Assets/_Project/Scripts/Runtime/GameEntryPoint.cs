using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;

namespace Game
{
    public sealed class GameEntryPoint : IAsyncStartable
    {
        public async UniTask StartAsync(CancellationToken cancellation = default)
        {
            // Load the first screen here, e.g. Addressables.LoadSceneAsync("Home").ToUniTask(cancellationToken: cancellation).
            await UniTask.Yield(cancellation);
            Debug.Log("[Game] Started");
        }
    }
}
