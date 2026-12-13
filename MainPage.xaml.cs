
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using static Microsoft.Maui.ApplicationModel.Permissions;

//EL REPARTDIDOR NO RECORRE ESA DISTANCIA puesto que es una distanica en linea recta no es en las calles con curvas o avenidas mas trafico.

namespace PM23_60851
{
    public partial class MainPage : ContentPage
    {

        //private readonly Location puntoUth = new Location(14.0723, -87.1921);
        private Location sucursalTegus = new Location(14.0723, -87.1921);
        private Location sucursalJuti = new Location(14.6667, -86.2167);
        private Location sucursalCata = new Location(14.8333, -85.8833);
        private Location miUbicacion = new Location(14.0723, -90.1921);

        public MainPage()
        {
            InitializeComponent();

            //Creamos el pin con su titulo y su posicion 
            var pinTegus = new Pin
            {
                Label = "Tegucugalpa", //titulo que aparece al tocar el pin
                Address = "Tegucigalpa MDC",// texto secundario
                Location = sucursalTegus,// donde se dibuja
                Type = PinType.Place// tipo de icono
            };

            var pinJuti = new Pin
            {
                Label = "Juticalpa", //titulo que aparece al tocar el pin
                Address = "Juticalpa",// texto secundario
                Location = sucursalJuti,// donde se dibuja
                Type = PinType.Place// tipo de icono
            };

            var pinCata = new Pin
            {
                Label = "Catacamas", //titulo que aparece al tocar el pin
                Address = "Catacamas",// texto secundario
                Location = sucursalCata,// donde se dibuja
                Type = PinType.Place// tipo de icono
            };


            Mapa.Pins.Add(pinTegus);
            Mapa.Pins.Add(pinJuti);
            Mapa.Pins.Add(pinCata);
            MirarPunto(5); //al abrir vemos un radio de 5km

        }

        //metodo que reutiliza los dos botones
        private void MirarPunto(double Kilometros)
        {
            //centro + radio = la zona que el mapa mostrara
            //radio chico = mas zoom. Radio grande se ve mas ciudad
            Mapa.MoveToRegion(MapSpan.FromCenterAndRadius(miUbicacion, Distance.FromKilometers(Kilometros)));
        }

        private void MiUbicacion()
        {

        }
        private void OnsucursalMasCercaClicked(object sender, EventArgs e)
        {
            double DistanciaMenor = 0.0;

            //Calcular distancia
            double distanciaTegus = Location.CalculateDistance(
                miUbicacion,
                sucursalTegus,
                DistanceUnits.Kilometers);

            var centroTegus = new Location(
                (miUbicacion.Latitude + sucursalTegus.Latitude) / 2,
                (miUbicacion.Longitude + sucursalTegus.Longitude) / 2);

            Mapa.MoveToRegion(MapSpan.FromCenterAndRadius(
                centroTegus,
                Distance.FromKilometers(Math.Max(distanciaTegus / 2, 1))));

            //Distancia a Juti
            double distanciaJuti = Location.CalculateDistance(
               miUbicacion,
               sucursalJuti,
               DistanceUnits.Kilometers);

            var centroJuti = new Location(
                (miUbicacion.Latitude + sucursalJuti.Latitude) / 2,
                (miUbicacion.Longitude + sucursalJuti.Longitude) / 2);

            Mapa.MoveToRegion(MapSpan.FromCenterAndRadius(
                centroJuti,
                Distance.FromKilometers(Math.Max(distanciaJuti / 2, 1))));


            //Distancia a Cata
            double distanciaCata = Location.CalculateDistance(
               miUbicacion,
               sucursalCata,
               DistanceUnits.Kilometers);

            var centroCata = new Location(
                (miUbicacion.Latitude + sucursalCata.Latitude) / 2,
                (miUbicacion.Longitude + sucursalCata.Longitude) / 2);

            Mapa.MoveToRegion(MapSpan.FromCenterAndRadius(
                centroCata,
                Distance.FromKilometers(Math.Max(distanciaCata / 2, 1))));


            if (distanciaTegus < distanciaJuti && distanciaTegus < distanciaCata)
            {
                DistanciaMenor = distanciaTegus;
                lblEstado.Text += $"\nSucursal más cercana: Tegucigalpa a {distanciaTegus:F2} km";
            }
            else if (distanciaJuti < distanciaTegus && distanciaJuti < distanciaCata)
            {
                DistanciaMenor = distanciaJuti;
                lblEstado.Text += $"\nSucursal más cercana: Juticalpa  a {distanciaJuti:F2} km";

            }
            else if (distanciaCata < distanciaTegus && distanciaCata < distanciaJuti)
            {
                DistanciaMenor = distanciaCata;
                lblEstado.Text += $"\nSucursal más cercana: Catacamas a {distanciaCata:F2} km";
            }

            if (DistanciaMenor <= 25)
            {
                lblEstado.Text += "\nEntrega Gratis.";

            }
            else if (DistanciaMenor > 100)
            {
                lblEstado.Text += "\n Fuera de cobertura (<100km)";
            }
        }
        private void OnAcercarClicked(object sender, EventArgs e) => MirarPunto(1);

        private void OnAlejarClicked(object sender, EventArgs e) => MirarPunto(10);

        private async void OnObtenerCoordenadasClicked(object? sender, EventArgs e)
        {
            //Si algo falla la aplicacion muestra un mensaje en vez de cerrarse
            try
            {
                //Paso 1:Vamos a pedir el permis al usuario (aparece el cuadro "Permitir o no")
                var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                //si no digo que si avisamos y salimos del metodo return
                if (permiso != PermissionStatus.Granted)
                {
                    lblEstado.Text = "Sin permiso de ubicacion.";
                    return;
                }


                //Paso 2: vamos a preparar el pedido al GPS
                //Medium: precicison media de nuestra ubicacion y eso gasta menos bateria.
                //10 segundos = tiempo maximo que esperamos respuesta si pasan los 10 segundo ahi finaliza
                var peticion = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));


                //Paso 3: Pedir ubicacion, Puede devolver un valor null si no hay señal
                Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

                if (ubicacion == null)
                {
                    lblEstado.Text = "no se pudo Leer el gps. Intenta de nuevo";
                    return;
                }

                //Paso 4: vamos a mostrar los numeros Latitud y longitud 
                //usando :F5 para solo usar 5 decimales
                //  \n que es un salto de linea

                lblEstado.Text = $"Latitud: {ubicacion.Latitude:F5}\nLongitud: {ubicacion.Longitude:F5}";


                // Centrar el mapa en la ubicación actual.
                Mapa.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        ubicacion,
                        Distance.FromKilometers(1)));

                //limpiar el pin y crearlo de nuevo en la nueva ubicacion
             

                Mapa.Pins.Add(new Pin
                {
                    Label = "Mi ubicación",
                    Location = ubicacion,
                    Type = PinType.Place
                });

                //acutalizo la varable mi ubicacion 
                miUbicacion = new Location(ubicacion.Latitude, ubicacion.Longitude);


            }

            catch (FeatureNotEnabledException)//El gps esta apagado
            {

                lblEstado.Text = "Activa el gps del telefono.";

            }
            catch (FeatureNotSupportedException)// El equipo no tiene gps
            {

                lblEstado.Text = "El equipo no tiene GPS.";

            }
            catch (PermissionException)//El usuario nego el permiso
            {

                lblEstado.Text = "Permiso denegado por el usuario.";

            }
            catch (Exception ex)
            {
                // Registrar la excepción original; JavaProxyThrowable suele ocultarla.
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                lblEstado.Text = $"Error: {ex.Message}";
            }
        }

    }
}
