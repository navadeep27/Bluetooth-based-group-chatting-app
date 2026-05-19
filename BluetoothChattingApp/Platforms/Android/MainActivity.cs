using Android.App;
using Android.Bluetooth;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using System;

namespace BluetoothChattingApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        BluetoothAdapter bluetoothAdapter;
        BroadcastReceiver receiver;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // 1. Check permissions (Android 12+ requires BLUETOOTH_CONNECT + SCAN)
            if (CheckSelfPermission(Android.Manifest.Permission.BluetoothConnect) != Permission.Granted ||
                CheckSelfPermission(Android.Manifest.Permission.BluetoothScan) != Permission.Granted)
            {
                RequestPermissions(new string[]
                {
                    Android.Manifest.Permission.BluetoothConnect,
                    Android.Manifest.Permission.BluetoothScan
                }, 1);
            }
            else
            {
                StartBluetoothDiscovery();
            }
        }

        private void StartBluetoothDiscovery() 
            {
              bluetoothAdapter = BluetoothAdapter.DefaultAdapter;

              if (bluetoothAdapter == null)
              {

                Android.Widget.Toast.MakeText(this, "Bluetooth not supported", Android.Widget.ToastLength.Long).Show();
                return;

            }

              if (!bluetoothAdapter.IsEnabled)
              {
                bluetoothAdapter.Enable();
            }

            // Register for device found events
            receiver = new BluetoothReceiver();
            RegisterReceiver(receiver, new IntentFilter(BluetoothDevice.ActionFound));

            // Start discovering
            bluetoothAdapter.StartDiscovery();
            Android.Widget.Toast.MakeText(this, "Discovery started...", Android.Widget.ToastLength.Short).Show();

        }

        // Handle runtime permission result
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == 1 && grantResults.Length > 0 && grantResults[0] == Permission.Granted)
            {
                StartBluetoothDiscovery();
            }
            else
            {
                Android.Widget.Toast.MakeText(this, "Bluetooth permissions denied!", Android.Widget.ToastLength.Long).Show();
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (receiver != null)
            {
                UnregisterReceiver(receiver);
            }
        }

        // Inner class to handle discovered devices
        class BluetoothReceiver : BroadcastReceiver
        {
            public override void OnReceive(Context context, Intent intent)
            {
                if (intent.Action == BluetoothDevice.ActionFound)
                {
                    BluetoothDevice device = (BluetoothDevice)intent.GetParcelableExtra(BluetoothDevice.ExtraDevice);
                    Android.Widget.Toast.MakeText(context, $"Found: {device.Name} ({device.Address})", Android.Widget.ToastLength.Short).Show();
                }
            }
        }
    }
}
