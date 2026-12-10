using Android.App;
using Android.Content;
using Android.OS;
using System.Threading;

namespace WinLocker
{
    [Service(Enabled = true, Exported = false)]
    public class WatchdogService : Service
    {
        private Timer? _timer;

        public override IBinder? OnBind(Intent? intent) => null;

        public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
        {
            _timer = new Timer(_ =>
            {
                var lockIntent = new Intent(this, Java.Lang.Class.FromType(typeof(LockActivity)));
                lockIntent.AddFlags(ActivityFlags.NewTask);
                StartActivity(lockIntent);
            }, null, 0, 1000);
            return StartCommandResult.Sticky;
        }

        public override void OnDestroy()
        {
            _timer?.Dispose();
            StartService(new Intent(this, Java.Lang.Class.FromType(typeof(WatchdogService))));
            base.OnDestroy();
        }
    }
}
