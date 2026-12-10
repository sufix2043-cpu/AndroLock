using Android.App;
using Android.Content;

namespace WinLocker
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new[] { Intent.ActionBootCompleted, "android.intent.action.QUICKBOOT_POWERON" })]
    public class BootReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context? context, Intent? intent)
        {
            if (context == null) return;
            var lockIntent = new Intent(context, typeof(LockActivity));
            lockIntent.AddFlags(ActivityFlags.NewTask | ActivityFlags.SingleInstance);
            context.StartActivity(lockIntent);
            context.StartService(new Intent(context, typeof(WatchdogService)));
        }
    }
}