using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.Graphics;

namespace WinLocker
{
    [Activity(Label = "Система", Theme = "@android:style/Theme.Black.NoTitleBar.Fullscreen",
              ExcludeFromRecents = true, LaunchMode = Android.Content.PM.LaunchMode.SingleInstance)]
    public class LockActivity : Activity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Window.AddFlags(WindowManagerFlags.KeepScreenOn | WindowManagerFlags.Fullscreen);

            var layout = new LinearLayout(this) { Orientation = Orientation.Vertical };
            layout.SetGravity(GravityFlags.Center);
            layout.SetBackgroundColor(Color.Black);

            var title = new TextView(this)
            {
                Text = "УСТРОЙСТВО ЗАБЛОКИРОВАНО",
                TextSize = 22,
                TextAlignment = TextAlignment.Center
            };
            title.SetTextColor(Color.Red);

            var code = new EditText(this) { Hint = "Введите код разблокировки" };
            code.SetTextColor(Color.White);

            var button = new Button(this) { Text = "Разблокировать" };
            button.Click += (s, e) =>
            {
                if (code.Text == "hgv2045")
                {
                    StopService(new Intent(this, Java.Lang.Class.FromType(typeof(WatchdogService))));
                    FinishAffinity();
                    Java.Lang.JavaSystem.Exit(0);
                }
            };

            layout.AddView(title);
            layout.AddView(code);
            layout.AddView(button);
            SetContentView(layout);
        }

        public override void OnBackPressed() { }

        protected override void OnPause()
        {
            base.OnPause();
            var intent = new Intent(this, Java.Lang.Class.FromType(typeof(LockActivity)));
            intent.AddFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
            StartActivity(intent);
        }
    }
}
