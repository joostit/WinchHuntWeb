
var markerStore  = {}
var map;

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

    // The location of Uluru
    const center = { lat: 52.278989, lng: 6.901048 };
    // The map, centered at Uluru
    map = new google.maps.Map(document.getElementById("map"), {
        zoom: 8,
        center: center,
        mapTypeId: 'satellite'
    });

    map.set('styles', mapStyle);

}




function getMarkers() {

    var wasEmpty = Object.keys(markerStore).length == 0;

    $.get('/api/foxes', {}, function (res, resp) {

        for (var i = 0, len = res.length; i < len; i++) {
            //Do we have this marker already?
            if (markerStore.hasOwnProperty(res[i].id)) {
                markerStore[res[i].id].setPosition(new google.maps.LatLng(res[i].position.lat, res[i].position.long));
            } else {
                var marker = new google.maps.Marker({
                    position: new google.maps.LatLng(res[i].gps.latitude, res[i].gps.longitude),
                    title: res[i].device.id,
                    map: map,
                    label: res[i].device.id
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
    //alert("Doing auto zoom");

    bounds = new google.maps.LatLngBounds();


    for ([key, val] of Object.entries(markerStore)) {

        loc = new google.maps.LatLng(val.position.lat(), val.position.lng());
        bounds.extend(loc);

        console.log(val.position.lat(), val.position.lng());
    }

    map.fitBounds(bounds);
    map.panToBounds(bounds);    

}