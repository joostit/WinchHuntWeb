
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

}


$(document).ready(function () {
    getMarkers();
    updateLocation();
});


function getMarkers() {

    var wasEmpty = Object.keys(markerStore).length == 0;

    $.get('/api/foxes', {}, function (res, resp) {

        for (var i = 0, len = res.length; i < len; i++) {
            //Do we have this marker already?
            if (res[i].gps.hasFix) {
                if (markerStore.hasOwnProperty(res[i].device.id)) {
                    markerStore[res[i].device.id].setPosition(new google.maps.LatLng(res[i].gps.latitude, res[i].gps.longitude));
                } else {
                    var marker = new google.maps.Marker({
                        position: new google.maps.LatLng(res[i].gps.latitude, res[i].gps.longitude),
                        title: res[i].device.id,
                        map: map,
                        label: labels[labelIndex++ % labels.length]
                    });
                    markerStore[res[i].device.id] = marker;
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