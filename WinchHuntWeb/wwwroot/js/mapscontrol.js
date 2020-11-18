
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

    GeoMarker = new GeolocationMarker(map);

}




function getMarkers() {

    var wasEmpty = Object.keys(markerStore).length == 0;

    $.get('/api/foxes', {}, function (res, resp) {

        for (var i = 0, len = res.length; i < len; i++) {
            //Do we have this marker already?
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


        if (wasEmpty && Object.keys(markerStore).length != 0) {
            doAutoZoom();
        }

        window.setTimeout(getMarkers, INTERVAL);
    }, "json");
}


$(document).ready(function () {
    getMarkers();
});


function doAutoZoom() {

    bounds = new google.maps.LatLngBounds();

    if (Object.keys(markerStore).length > 1) {
        for ([key, val] of Object.entries(markerStore)) {

            loc = new google.maps.LatLng(val.position.lat(), val.position.lng());
            bounds.extend(loc);
        }

        map.fitBounds(bounds);
        map.panToBounds(bounds);
    }
    else {
        item = Object.entries(markerStore)[0][1];
        center = { lat: item.position.lat(), lng: item.position.lng() };
        loc = new google.maps.LatLng(item.position.lat(), item.position.lng());
        bounds.extend(loc);

        map.fitBounds(bounds);
        map.panToBounds(bounds);

        map.setZoom(15);
    }
}