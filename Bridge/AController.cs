using System;

namespace Bridge
{
	public abstract class AController : IDisposable
	{
		protected internal bool _isReload = false;

		protected internal abstract void Update();
		protected internal abstract void OnInput(uint key, bool isUpNow);

		public abstract void Dispose();
	}
}
