using Android.App;
using Android.App.Admin;
using Android.Content;

namespace WinLocker
{
    [BroadcastReceiver(Permission = "android.permission.BIND_DEVICE_ADMIN", Exported = true)]
    [MetaData("android.app.device_admin", Resource = "@xml/device_admin")]
    public class AdminReceiver : DeviceAdminReceiver { }
}