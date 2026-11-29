using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace UMADAccesos
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        /// <summary>
        /// Usa íconos claros en las barras del sistema, que quedan sobre el azul institucional de la barra superior.
        /// </summary>
        /// <author>Emmanuel Baltazar López</author>
        /// <date>29/11/2026</date>
        /// <version>1.0</version>
        /// <modification>29/11/2026</modification>
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            if (Window is not null && WindowCompat.GetInsetsController(Window, Window.DecorView) is WindowInsetsControllerCompat controlador)
            {
                controlador.AppearanceLightStatusBars = false;
                controlador.AppearanceLightNavigationBars = false;
            }
        }
    }
}
