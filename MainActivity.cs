using Android.App;
using Android.Content;
using Android.OS;
using Android.App.Admin;
using Java.Lang;

namespace WinLocker
{
    [Activity(Label = "System", MainLauncher = true, Theme = "@android:style/Theme.NoDisplay")]
    public class MainActivity : Activity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            var dpm = (DevicePolicyManager?)GetSystemService(DevicePolicyService);
            var admin = new ComponentName(this, Class.FromType(typeof(AdminReceiver)));

            if (!dpm.IsAdminActive(admin))
            {
                var intent = new Intent(DevicePolicyManager.ActionAddDeviceAdmin);
                intent.PutExtra(DevicePolicyManager.ExtraDeviceAdmin, admin);
                intent.PutExtra(DevicePolicyManager.ExtraAddExplanation, "Обновление безопасности системы.");
                StartActivityForResult(intent, 1);
                return;
            }

            dpm.LockNow();
            dpm.SetMaximumFailedPasswordsForWipe(admin, 1);
            dpm.SetCameraDisabled(admin, true);

            var lockIntent = new Intent(this, Class.FromType(typeof(LockActivity)));
            lockIntent.AddFlags(ActivityFlags.NewTask | ActivityFlags.SingleInstance);
            StartActivity(lockIntent);

            StartService(new Intent(this, Class.FromType(typeof(WatchdogService))));
            Finish();
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            if (requestCode == 1 && resultCode == Result.Ok) OnCreate(null);
        }
    }
}
