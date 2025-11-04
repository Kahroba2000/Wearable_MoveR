using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace MoveR_Wearable
{
    public partial class Map : Form
    {
        private bool isPageLoaded = false;

        public Map()
        {
            InitializeComponent();
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            await Map_WebView.EnsureCoreWebView2Async(null);
            Map_WebView.NavigationCompleted += Map_WebView_NavigationCompleted;
            LoadInitialMap();
        }

        private void Map_WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            isPageLoaded = true;
        }

        private void LoadInitialMap()
        {
            string html = @"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css' />
                <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
            </head>
            <body style='margin:0'>
                <div id='map' style='width:100vw; height:100vh;'></div>
                <script>
                    var map = L.map('map').setView([0, 0], 2);
                    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                        maxZoom: 19
                    }).addTo(map);

                    var marker = L.marker([0, 0]).addTo(map);

                    window.updateLocation = function(lat, lng) {
                        console.log('Updating to: ' + lat + ', ' + lng);
                        map.setView([lat, lng], 13);
                        marker.setLatLng([lat, lng]);
                    };
                </script>
            </body>
            </html>";

            Map_WebView.NavigateToString(html);
        }

        public async void UpdateMapLocation(float latitude, float longitude)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateMapLocation(latitude, longitude)));
                return;
            }

            label1.Text = $"Latitude: {latitude}, Longitude: {longitude}";

            if (!isPageLoaded || Map_WebView.CoreWebView2 == null)
                return;

            // Check if updateLocation exists before calling it
            string checkFunction = "typeof window.updateLocation === 'function';";
            var result = await Map_WebView.ExecuteScriptAsync(checkFunction);

            if (result == "true")
            {
                string js = $@"
            window.updateLocation({latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 
                                  {longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)});";
                await Map_WebView.ExecuteScriptAsync(js);
            }
            else
            {
                //Console.WriteLine("updateLocation is not ready yet.");
            }
        }

    }
}
