
const labels = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
let labelIndex = 0;
var markerStore  = {}
var map;
var GeoMarker;



var mapStyle = [
    {
        featureType: "all",
        elementType: "labels",
        stylers: [
            { visibility: "off" }
        ]
    }
];

var INTERVAL = 2000;

//Used to remember markers
var markerStore = {};

function initMap() {

    const center = { lat: 52.278989, lng: 6.901048 };

    map = new google.maps.Map(document.getElementById("map"), {
        zoom: 8,
        center: center,
        mapTypeId: 'satellite',
        zoomControl: true,
        mapTypeControl: false,
        scaleControl: false,
        streetViewControl: false,
        rotateControl: false,
        fullscreenControl: false
    });

    map.set('styles', mapStyle);

    map.addListener("click", () => {
        mapClicked();
    });

}


$(document).ready(function () {
    getMarkers();
    updateLocation();
});


function getMarkers() {

    var wasEmpty = Object.keys(markerStore).length == 0;

    $.get('/api/foxes', {}, function (res, resp) {

        for (var i = 0, len = res.length; i < len; i++) {

            let rxDevice = res[i];

            if (rxDevice.gps.hasFix) {
                if (markerStore.hasOwnProperty(rxDevice.device.id)) {
                    markerStore[rxDevice.device.id].setPosition(new google.maps.LatLng(rxDevice.gps.latitude, rxDevice.gps.longitude));
                } else {
                    let label = labels[labelIndex++ % labels.length];
                    var marker = new google.maps.Marker({
                        position: new google.maps.LatLng(rxDevice.gps.latitude, rxDevice.gps.longitude),
                        title: rxDevice.device.id,
                        map: map,
                        label: label
                        
                    });
                    marker.addListener("click", () => {
                        showDeviceData(label, rxDevice);
                    });
                    markerStore[rxDevice.device.id] = marker;
                }
            }
        }


        if (wasEmpty && Object.keys(markerStore).length != 0) {
            AddGeoMarkerAndAutoZoom();
        }

        window.setTimeout(getMarkers, INTERVAL);
    }, "json");
}


function AddGeoMarkerAndAutoZoom() {

    bounds = new google.maps.LatLngBounds();

    if (Object.keys(markerStore).length > 1) {
        for ([key, val] of Object.entries(markerStore)) {

            loc = new google.maps.LatLng(val.position.lat(), val.position.lng());
            bounds.extend(loc);
        }
    }
    else {
        item = Object.entries(markerStore)[0][1];
        loc = new google.maps.LatLng(item.position.lat(), item.position.lng());
        bounds.extend(loc);
    }

    map.fitBounds(bounds);
    map.panToBounds(bounds);

}


function updateLocation() {


    var GeoMarker = new GeolocationMarker();

    GeoMarker.setCircleOptions({ fillColor: '#808080' });

    google.maps.event.addListenerOnce(GeoMarker, 'position_changed', function () {
        //map.setCenter(this.getPosition());
        //map.fitBounds(this.getBounds());
    });

    google.maps.event.addListener(GeoMarker, 'geolocation_error', function (e) {
        alert('There was an error obtaining your position. Make sure you gave persmission to this website use your current location and reload the page. Message: ' + e.message);
    });


    GeoMarker.setMap(map);

    if (!navigator.geolocation) {
        alert('Your browser does not support geolocation');
    }


}


function showDeviceData(label, device) {
    console.log("marker clicked");
    labelCell.innerHTML = label;
    nameCell.innerHTML = device.device.name;
    idCell.innerHTML = device.device.id;
    rssiCell.innerHTML = device.lastRssi + " dB";
    ageCell.innerHTML = device.lastUpdate;

    markerTable.style.visibility = "visible";
}


function mapClicked() {
    markerTable.style.visibility = "hidden";
}