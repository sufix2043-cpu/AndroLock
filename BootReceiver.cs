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
            var lockIntent = new Intent(context, Java.Lang.Class.FromType(typeof(LockActivity)));
            lockIntent.AddFlags(ActivityFlags.NewTask);
            context.StartActivity(lockIntent);
            context.StartService(new Intent(context, Java.Lang.Class.FromType(typeof(WatchdogService))));
        }
    }
}
