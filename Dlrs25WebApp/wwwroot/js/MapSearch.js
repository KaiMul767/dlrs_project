

document.addEventListener("DOMContentLoaded", function () {
    if (typeof isLoggedIn !== 'undefined') {
        document.getElementById("openModal").style.display = isLoggedIn ? "none" : "inline";
        document.getElementById("logOut").style.display = isLoggedIn ? "inline" : "none";
    }
});

$(document).ready(function () {


    $('#printMapBtn').on('click', function (e) {
        e.preventDefault();

        if (map && typeof map.invalidateSize === 'function') {
            map.invalidateSize(true);
        }

        setTimeout(function () {
            window.print();
        }, 150);
    });

    $("#logOut").click(function (e) {
        e.preventDefault();

        Swal.fire({
            title: "আপনি কি নিশ্চিত?",
            text: "আপনি লগ আউট করতে চান?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#3085d6",
            confirmButtonText: "হ্যাঁ, লগ আউট করুন",
            cancelButtonText: "না, থাকুক"
        }).then((result) => {
            if (result.isConfirmed) {

                $.ajax({
                    url: "/Map/AdminLogout",
                    type: "POST",
                    success: function (response) {

                        Swal.fire({
                            title: "লগ আউট সফল!",
                            text: "আপনি সফলভাবে লগ আউট হয়েছেন।",
                            icon: "success",
                            confirmButtonText: "ঠিক আছে"
                        }).then(() => {

                            location.reload();
                        });
                    },
                    error: function () {
                        Swal.fire("ত্রুটি!", "লগ আউট ব্যর্থ হয়েছে, আবার চেষ্টা করুন।", "error");
                    }
                });

            }
        });
    });
});

// From zone select and admin login form submission
$.ajax(
    {
        type: "POST",
        url: "/Khatian/GetAllZonesInfoList",
        dataType: 'json',
        success: function (data) {
            $('#zoneSelectMouza').empty();
            var toAppend = '';
            toAppend = '<option value="" disabled selected>--জোন নির্বাচন করুন--</option>';
            for (var i = 0; i < data.length; i++) {
                toAppend += '<option  value="' + data[i]['sisterof'] + '">' + data[i]['comsnam'] + '</option>';
            }

            $('#zoneSelectMouza').append(toAppend);
        },
        error: function () {

        }
    });

$(document).ready(function () {

    $("#adminLoginForm").submit(function (e) {
        e.preventDefault();

        $.ajax({
            url: "/Map/AdminLogin",
            type: "POST",
            data: $(this).serialize(),
            success: function (response) {
                if (response.success) {

                    $("#loginModal").hide();
                    location.reload();
                } else {
                    $("#loginError").text(response.message);
                }
            },
            error: function () {
                $("#loginError").text("Server error, please try again.");
            }
        });
    });
});

document.getElementById('openModal').addEventListener('click', function () {
    document.getElementById('loginModal').style.display = 'flex';
});

document.getElementById('closeModal').addEventListener('click', function () {
    document.getElementById('loginModal').style.display = 'none';
});

window.addEventListener('click', function (event) {
    if (event.target === document.getElementById('loginModal')) {
        document.getElementById('loginModal').style.display = 'none';
    }
});





let editMode = 'none';
let isPmToolActivelyWorking = false;
var map;
var geojsonLayer;

var divisionBoundaryLayer = null;
var districtBoundaryLayer = null;
var upazilaBoundaryLayer = null;

var currentSheetLayer = null;
var selectedSheetFeature = null;
let attributeEditorElement = null;
let currentlyEditingLayer = null;
const plotPolygons = [];
const drawnCircles = [];
const intersectionPointMarkers = L.layerGroup();
const notificationElement = document.getElementById('notification');
let editAttributesControlRefs = {};
let editPlotControlRefs = {};


function showNotification(message, duration = 3000) {
    if (!notificationElement) return;
    notificationElement.textContent = message;
    notificationElement.classList.add('show');
    if (notificationElement.timer) clearTimeout(notificationElement.timer);
    notificationElement.timer = setTimeout(() => {
        notificationElement.classList.remove('show');
        notificationElement.timer = null;
    }, duration);
}

function displayBoundary(geojsonString, layerType) {
    // Clear previous layer of the same type
    if (layerType === 'division' && divisionBoundaryLayer) {
        if (map.hasLayer(divisionBoundaryLayer)) map.removeLayer(divisionBoundaryLayer);
        divisionBoundaryLayer = null;
    } else if (layerType === 'district' && districtBoundaryLayer) {
        if (map.hasLayer(districtBoundaryLayer)) map.removeLayer(districtBoundaryLayer);
        districtBoundaryLayer = null;
    } else if (layerType === 'upazila' && upazilaBoundaryLayer) {
        if (map.hasLayer(upazilaBoundaryLayer)) map.removeLayer(upazilaBoundaryLayer);
        upazilaBoundaryLayer = null;
    }

    if (!geojsonString || geojsonString.trim() === "") {
        // console.log("No GeoJSON string provided for layer type:", layerType);
        return; // Nothing to display
    }

    try {
        var geojsonData = JSON.parse(geojsonString);
        var boundaryStyle = {};
        var zoomToLayer = false;

        if (layerType === 'division') {
            boundaryStyle = { color: "#FF0000", weight: 3, opacity: 0.65, fillOpacity: 0.05 }; // Red
            zoomToLayer = true;
        } else if (layerType === 'district') {
            boundaryStyle = { color: "#0000FF", weight: 2.5, opacity: 0.7, fillOpacity: 0.08 }; // Blue
            zoomToLayer = true;
        } else if (layerType === 'upazila') {
            boundaryStyle = { color: "#FF0000", weight: 3, opacity: 0.65, fillOpacity: 0.05 }; // Red
            zoomToLayer = true;
        } else {
            // Default style if type is unknown, though we expect one of the above
            boundaryStyle = { color: "#FF0000", weight: 2, opacity: 0.7, fillOpacity: 1 };
        }

        var newLayer = L.geoJSON(geojsonData, { style: boundaryStyle }).addTo(map);

        if (zoomToLayer && newLayer.getBounds().isValid()) {
            // Determine if we should fly based on current selections
            let doFly = false;
            const currentDivId = $('#divitionselect:visible').val() || $('.mobile-form #divitionselect:visible').val();
            const currentDistId = $('#districtSelect:visible').val() || $('.mobile-form #districtSelect:visible').val();
            const currentUpazilaId = $('#mapThanaSelect:visible').val() || $('.mobile-form #mapThanaSelect:visible').val();

            if (layerType === 'division' && currentDivId && !currentDistId && !currentUpazilaId) doFly = true;
            else if (layerType === 'district' && currentDistId && !currentUpazilaId) doFly = true;
            else if (layerType === 'upazila' && currentUpazilaId) doFly = true;

            if (doFly) {
                map.flyToBounds(newLayer.getBounds(), { padding: [30, 30], duration: 0.7 });
            }
        }

        // Store the new layer
        if (layerType === 'division') divisionBoundaryLayer = newLayer;
        else if (layerType === 'district') districtBoundaryLayer = newLayer;
        else if (layerType === 'upazila') upazilaBoundaryLayer = newLayer;

    } catch (e) {
        console.error("Error parsing or displaying boundary GeoJSON for " + layerType + ":", e, geojsonString);
        showNotification(`ত্রুটি: ${layerType} এর সীমানা দেখানো যাচ্ছে না।`, 3000);
    }
}
function createAttributeEditor() {
    const container = document.getElementById('attribute-editor-container');
    if (!container) {
        console.error("Attribute editor container (#attribute-editor-container) not found!");
        return;
    }

    if (!container.classList.contains('attr-modal-overlay')) {
        container.className = 'attr-modal-overlay';
    }
    L.DomEvent.on(container, 'mousedown dblclick click wheel', L.DomEvent.stopPropagation);


    if (!attributeEditorElement || !container.contains(attributeEditorElement)) {
        if (attributeEditorElement && attributeEditorElement.parentElement) {
            attributeEditorElement.parentElement.removeChild(attributeEditorElement);
        }
        attributeEditorElement = L.DomUtil.create('div', 'attribute-editor');
        container.appendChild(attributeEditorElement);
    }
    L.DomEvent.on(attributeEditorElement, 'mousedown dblclick click', L.DomEvent.stopPropagation);
}

function showAttributeEditor(layer) {
    if (!isLoggedIn || editMode !== 'attribute') return;

    const container = document.getElementById('attribute-editor-container');
    if (!container) {
        console.error("Attribute editor container not found, cannot show modal.");
        return;
    }

    if (!attributeEditorElement) {
        createAttributeEditor();
        if (!attributeEditorElement) {
            console.error("Failed to create attributeEditorElement.");
            return;
        }
    }

    currentlyEditingLayer = layer;
    const properties = layer.feature && layer.feature.properties ? layer.feature.properties : {};
    const dagNo = properties.Dag_No || "N/A";

    let formFieldsHtml = '';
    let hasEditableFields = false;
    for (const key in properties) {
        if (key === 'pm_id' || key === '_leaflet_id' || key === 'leaflet_pm_shape' || key === 'Shape_Length' || key === 'Shape_Area') continue;

        const value = properties[key] !== null && properties[key] !== undefined ? String(properties[key]).replace(/"/g, '"') : '';
        const displayKey = key.replace(/_/g, ' ').replace(/\b\w/g, l => l.toUpperCase());

        formFieldsHtml += `
               <div class="form-group">
                   <label for="prop-${key}">${displayKey}:</label>
                   <input type="text" id="prop-${key}" name="${key}" value="${value}" class="form-control">
               </div>`;
        hasEditableFields = true;
    }

    if (!hasEditableFields) {
        formFieldsHtml = '<p style="text-align:center; color: #555;">No user-editable attributes for this feature.</p>';
    }

    attributeEditorElement.innerHTML = `
           <div class="attr-modal-header">
               <h4 class="attr-modal-title">Edit Plot Attributes</h4>
               <button type="button" class="attr-modal-close-btn" id="attr-editor-close-header-btn" aria-label="Close">×</button>
           </div>
           <div class="attr-modal-body">
               <p style="font-size: 0.9em; color: #666; margin-bottom: 15px;">Editing Dag/Plot: <strong>${replaceNumbers(dagNo)}</strong></p>
               <form id="attribute-edit-form" novalidate>
                   ${formFieldsHtml}
               </form>
           </div>
           <div class="attr-modal-footer">
               <button type="button" class="custom-modal-btn custom-modal-btn-secondary" id="cancel-edit-attr-btn">Cancel</button>
               <button type="submit" form="attribute-edit-form" class="custom-modal-btn custom-modal-btn-primary" ${!hasEditableFields ? 'disabled' : ''}>Save Changes</button>
           </div>
       `;

    container.style.display = 'flex';

    const form = attributeEditorElement.querySelector('#attribute-edit-form');
    if (form && hasEditableFields) {
        form.addEventListener('submit', handleAttributeSave);
    }

    const cancelButton = attributeEditorElement.querySelector('#cancel-edit-attr-btn');
    if (cancelButton) {
        cancelButton.addEventListener('click', closeAttributeEditor);
    }

    const closeHeaderButton = attributeEditorElement.querySelector('#attr-editor-close-header-btn');
    if (closeHeaderButton) {
        closeHeaderButton.addEventListener('click', closeAttributeEditor);
    }

    const modalBody = attributeEditorElement.querySelector('.attr-modal-body');
    if (modalBody) {
        L.DomEvent.on(modalBody, 'wheel', L.DomEvent.stopPropagation);
    }
}

function handleAttributeSave(event) {
    event.preventDefault();
    if (!currentlyEditingLayer || !currentlyEditingLayer.feature || editMode !== 'attribute') return;
    intersectionPointMarkers.clearLayers();
    const form = event.target;
    const newProperties = {};
    const inputs = form.querySelectorAll('input[type="text"][name]');
    inputs.forEach(input => {
        const key = input.name;
        const value = input.value;
        if (!isNaN(value) && value.trim() !== '' && !isNaN(parseFloat(value))) {
            newProperties[key] = value.includes('.') ? parseFloat(value) : parseInt(value, 10);
        } else if (value.toLowerCase() === 'true') {
            newProperties[key] = true;
        } else if (value.toLowerCase() === 'false') {
            newProperties[key] = false;
        } else {
            newProperties[key] = value;
        }
    });
    currentlyEditingLayer.feature.properties = newProperties;
    showNotification('Attributes updated.', 2000);
    updateFeatureLabel(currentlyEditingLayer);
    closeAttributeEditor();
}

function closeAttributeEditor() {
    const container = document.getElementById('attribute-editor-container');
    if (container) {
        container.style.display = 'none';
    }

    if (attributeEditorElement) {
        attributeEditorElement.innerHTML = '';
    }
    currentlyEditingLayer = null;
}

function engToBengali(text) {
    text = String(text);
    const bengaliDigits = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
    return text.split('').map(char => {
        const digit = parseInt(char, 10);
        return isNaN(digit) ? char : bengaliDigits[digit];
    }).join('');
}

function replaceNumbers(input) {
    input = String(input);
    var output = [];
    const finalBanglaToEnglishNumber = { '0': '০', '1': '১', '2': '২', '3': '৩', '4': '৪', '5': '৫', '6': '৬', '7': '৭', '8': '৮', '9': '৯', '.': '.' };
    for (var i = 0; i < input.length; ++i) {
        output.push(finalBanglaToEnglishNumber[input[i]] || input[i]);
    }
    return output.join('');
}



function ShowData(dagNo) {
    var mouzaId = $('#MouzaSelect:visible').val() || $('.mobile-form #MouzaSelect:visible').val();
    var comcod = $('#districtSelect option:selected').data('compcode');
    var jorip = $('#jorip1:visible').val() || $('.mobile-form #jorip1:visible').val();

    if (!comcod) {
        $('#modalmsg').text("জেলা থেকে কম্পানি কোড পাওয়া যায়নি। অনুগ্রহ করে সঠিক জেলা নির্বাচন করুন।").show();
        return;
    }

    if (!mouzaId || !dagNo) {
        $('#modalmsg').text("অনুসন্ধানের জন্য অনুগ্রহ করে মৌজা এবং দাগ নম্বর নির্বাচন করুন।").show();
        $("#khatInfoTbl").html('<tr><td colspan="5" class="text-center">অনুসন্ধানের জন্য মৌজা এবং দাগ নম্বর নির্বাচন করুন।</td></tr>');
        $('#p_dag_no, #dag_area, #mouza_des').text('');
        return;
    }

    $.ajax({
        type: "POST",
        url: "/Khatian/GetKhatianDataList_MapSearch",
        data: {
            compcode: comcod,
            rsnum: jorip,
            unitcod: mouzaId,
            CurDag: dagNo
        },
        dataType: "json",
        success: function (data) {
            $('#khatInfoTbl').empty();
            $('#p_dag_no, #dag_area, #mouza_des').text('');
            $('#modalmsg').hide();

            let dlist1 = data.rptKhtSearch01b || [];
            let dlist2 = data.rptKhtSearch01a || [];
            let dlist3 = data.rptKhtSearch01c || [];

            if (!dlist1.length || !dlist2.length || !dlist3.length) {
                if (data.message && data.message.trim() !== '') {
                    $('#modalmsg').text(data.message).show();
                } else {
                    $('#modalmsg').text("এই দাগের জন্য কোনো খতিয়ান তথ্য পাওয়া যায়নি।").show();
                }

                $('#khatInfoTbl').html('<tr><td colspan="5" class="text-center">এই দাগের জন্য কোনো খতিয়ান তথ্য পাওয়া যায়নি।</td></tr>');
                $('#p_dag_no').text(replaceNumbers(dagNo));
                if (dlist2.length && dlist2[0].mouzades) {
                    $('#mouza_des').text(dlist2[0].mouzades);
                }
                return;
            }

            let tpltarea = (dlist3[0].khtshare === 1.0 ? dlist3[0].kpltarea : dlist3[0].tpltarea);
            $('#p_dag_no').text(replaceNumbers(dlist3[0].pltnum));
            $('#dag_area').text(replaceNumbers(tpltarea));
            $('#mouza_des').text(dlist2[0].mouzades);

            let khatTblConst = "", colorMap = {};
            dlist1.forEach(khatiandata => {
                let khtnm = khatiandata.khtnum;
                let khtObj = dlist3.find(obj => obj.khtnum === khtnm);
                let khtUrl = `/Khatian/KhatianView?unitcod=${khatiandata.unitcod}&rsnum=${khatiandata.rsnum}&khatnum1=${khatiandata.khtnum1 || ''}`;

                // Row color alternation
                if (!colorMap[khtnm]) {
                    let colorIndex = Object.keys(colorMap).length;
                    colorMap[khtnm] = (colorIndex % 2 === 0) ? '#ffffff' : '#f2f2f2';
                }

                let ownerShare = parseFloat(khatiandata.ownrarea);
                let khatianPlotArea = khtObj ? parseFloat(khtObj.kpltarea) : 0;
                let ownerActualArea = (!isNaN(ownerShare) && !isNaN(khatianPlotArea))
                    ? (ownerShare * khatianPlotArea).toFixed(4)
                    : "0.0000";

                khatTblConst += `
                <tr style="background-color:${colorMap[khtnm]}">
                    <td class="text-center">${replaceNumbers(khtnm)}</td>
                    <td class="text-left"><pre>${khatiandata.ownname || ''}</pre></td>
                    <td class="text-center">${dlist2[0].khtstatus || ''}</td>
                </tr>`;
            });

            // Append final HTML rows
            $("#khatInfoTbl").append(khatTblConst);
        },
        error: function () {
            $('#modalmsg').text("খতিয়ানের তথ্য আনতে সমস্যা হয়েছে।").show();
            $('#khatInfoTbl').html('<tr><td colspan="5" class="text-center text-danger">খতিয়ানের তথ্য আনতে সমস্যা হয়েছে।</td></tr>');
            $('#p_dag_no').text(replaceNumbers(dagNo));
        }
    });

}


function showInfo(lang, e) {
    $('.nav-link').removeClass('active');
    $(e).addClass('active');
}

function setEditMode(newMode) {
    if (!map || !map.pm) return;
    const mapContainer = map.getContainer();
    mapContainer.classList.remove('attribute-editing-active', 'plot-editing-active');
    mapContainer.style.cursor = '';

    if (editMode === 'attribute') {
        closeAttributeEditor();
        if (editAttributesControlRefs.button) L.DomUtil.removeClass(editAttributesControlRefs.button, 'edit-active');
    } else if (editMode === 'plot') {
        if (map.pm.globalEditEnabled()) map.pm.disableGlobalEditMode();
        if (map.pm.globalDrawModeEnabled()) map.pm.disableDraw();
        map.pm.removeControls();
        if (editPlotControlRefs.button) L.DomUtil.removeClass(editPlotControlRefs.button, 'edit-active');
        map.eachLayer(layer => { if (layer.pm) layer.pm.disable(); });
    } else if (editMode === 'none') {
        if (selectedSheetFeature && (currentSheetLayer?.hasLayer(selectedSheetFeature) || map.hasLayer(selectedSheetFeature))) {
            try { selectedSheetFeature.setStyle({ color: 'blue', weight: 2, fillOpacity: .2 }); } catch { }
        }
        selectedSheetFeature = null;
    }

    if (editAttributesControlRefs.button) L.DomUtil.removeClass(editAttributesControlRefs.button, 'leaflet-disabled');
    if (editPlotControlRefs.button) L.DomUtil.removeClass(editPlotControlRefs.button, 'leaflet-disabled');

    editMode = newMode;

    if (editMode === 'attribute') {
        showNotification('Attribute editing ENABLED. Click a plot to edit.', 3000);
        if (editAttributesControlRefs.button) L.DomUtil.addClass(editAttributesControlRefs.button, 'edit-active');
        if (editPlotControlRefs.button) L.DomUtil.addClass(editPlotControlRefs.button, 'leaflet-disabled');
        L.DomUtil.addClass(mapContainer, 'attribute-editing-active');
        map.eachLayer(layer => { if (layer.pm) layer.pm.disable(); });
    } else if (editMode === 'plot') {
        showNotification('Plot editing ENABLED.', 3000);
        if (isLoggedIn && map.pm) {
            map.pm.addControls({
                position: 'topleft', drawCircleMarker: false, drawMarker: false,
                drawPolyline: false, drawRectangle: false, drawPolygon: false,
                drawCircle: true, drawText: false,
                editMode: true, dragMode: false, cutPolygon: true, removalMode: true,
                rotateMode: false, scaleMode: false, autoTracingOption: false,
                snapGuidesOption: false, pinning: true, snapDistance: 20
            });
        }
        if (editPlotControlRefs.button) L.DomUtil.addClass(editPlotControlRefs.button, 'edit-active');
        if (editAttributesControlRefs.button) L.DomUtil.addClass(editAttributesControlRefs.button, 'leaflet-disabled');
        L.DomUtil.addClass(mapContainer, 'plot-editing-active');
        closeAttributeEditor();
    } else {
        if (map.pm) {
            if (map.pm.globalEditEnabled()) map.pm.disableGlobalEditMode();
            if (map.pm.globalDrawModeEnabled()) map.pm.disableDraw();
        }
        map.eachLayer(layer => { if (layer.pm) layer.pm.disable(); });
    }
}

function createCustomControlButton(options) {
    const ControlClass = L.Control.extend({
        options: { position: options.position || 'topleft' },
        onAdd: function (mapInstance) {
            const container = L.DomUtil.create('div', 'leaflet-bar leaflet-control ' + (options.containerClass || ''));
            const button = L.DomUtil.create('a', 'leaflet-bar-part leaflet-bar-part-single ' + (options.className || ''), container);
            button.innerHTML = options.html; button.href = '#'; button.title = options.title;
            button.setAttribute('role', 'button'); button.setAttribute('aria-label', options.title);
            L.DomEvent.on(button, 'click', L.DomEvent.stop).on(button, 'click', options.onClick).on(button, 'click', function () { this._refocusOnMap(); }, this);
            if (options.instanceRef) {
                options.instanceRef.control = this; options.instanceRef.button = button; options.instanceRef.container = container;
            }
            return container;
        },
        onRemove: function (mapInstance) {
            if (options.instanceRef) { options.instanceRef.control = null; options.instanceRef.button = null; options.instanceRef.container = null; }
        }
    });
    return ControlClass;
}

function lineIntersection(p1, p2, p3, p4) {
    const x1 = p1.lng, y1 = p1.lat, x2 = p2.lng, y2 = p2.lat, x3 = p3.lng, y3 = p3.lat, x4 = p4.lng, y4 = p4.lat;
    const den = (y4 - y3) * (x2 - x1) - (x4 - x3) * (y2 - y1); if (Math.abs(den) < 1e-10) return null;
    const ua = ((x4 - x3) * (y1 - y3) - (y4 - y3) * (x1 - x3)) / den;
    const ub = ((x2 - x1) * (y1 - y3) - (y2 - y1) * (x1 - x3)) / den;
    const tolerance = 1e-9; if (ua < -tolerance || ua > 1 + tolerance || ub < -tolerance || ub > 1 + tolerance) return null;
    return L.latLng(y1 + ua * (y2 - y1), x1 + ua * (x2 - x1));
}
function findCirclePolygonIntersections(circle, polygon) {
    const center = circle.getLatLng(); const radius = circle.getRadius(); const intersections = [];
    const steps = 128; const duplicateTolerance = 0.5; const radiusToleranceFactor = 0.01;
    function pointOnCircle(angleRad) {
        const latRadius = radius / 111132; const lngRadius = radius / (111320 * Math.cos(center.lat * Math.PI / 180));
        const lat = center.lat + latRadius * Math.sin(angleRad); const lng = center.lng + lngRadius * Math.cos(angleRad);
        return L.latLng(lat, lng);
    }
    function processRings(latlngs) {
        if (!latlngs || !latlngs.length) return;
        if (Array.isArray(latlngs[0]) && Array.isArray(latlngs[0][0]) && typeof latlngs[0][0][0] !== 'number') {
            latlngs.forEach(polygonRings => polygonRings.forEach(ring => processRings(ring)));
        } else if (Array.isArray(latlngs[0]) && typeof latlngs[0][0] !== 'number') {
            latlngs.forEach(ring => processRings(ring));
        } else if (latlngs.length > 1 && typeof latlngs[0]?.lat === 'number') {
            for (let i = 0; i < latlngs.length; i++) {
                const p1 = latlngs[i]; const p2 = latlngs[(i + 1) % latlngs.length];
                if (!p1 || !p2) continue;
                for (let j = 0; j < steps; j++) {
                    const angle1 = (j / steps) * 2 * Math.PI; const angle2 = ((j + 1) / steps) * 2 * Math.PI;
                    const c1 = pointOnCircle(angle1); const c2 = pointOnCircle(angle2);
                    const intersect = lineIntersection(p1, p2, c1, c2);
                    if (intersect && Math.abs(intersect.distanceTo(center) - radius) < radius * radiusToleranceFactor) {
                        intersections.push(intersect);
                    }
                }
            }
        }
    }
    const polygonLatLngs = polygon.getLatLngs(); processRings(polygonLatLngs);
    const uniqueIntersections = []; intersections.forEach(point => {
        if (!uniqueIntersections.some(p => p.distanceTo(point) < duplicateTolerance)) uniqueIntersections.push(point);
    }); return uniqueIntersections;
}

function updateFeatureLabel(layer) {
    if (!layer || !map) return;

    if (layer.labelMarker && map.hasLayer(layer.labelMarker)) {
        map.removeLayer(layer.labelMarker);
        layer.labelMarker = null;
    }

    const currentZoom = map.getZoom();
    const minZoomForLabels = 18;

    if (currentZoom < minZoomForLabels) {
        return;
    }

    if (layer.feature?.properties) {
        var labelProperty = layer.feature.properties.Dag_No;
        var content = labelProperty ? String(labelProperty) : '';
        var geometryType = layer.feature.geometry?.type;

        if (content) {
            let labelPosition;

            if ((geometryType === 'Polygon' || geometryType === 'MultiPolygon') && typeof layer.getBounds === 'function' && layer.getBounds().isValid()) {
                labelPosition = layer.getBounds().getCenter();
            } else if (geometryType === 'Point' && typeof layer.getLatLng === 'function') {
                labelPosition = layer.getLatLng();
            } else if (geometryType === 'LineString' && typeof layer.getBounds === 'function' && layer.getBounds().isValid()) {
                labelPosition = layer.getBounds().getCenter();
            } else if (geometryType === 'Circle' && typeof layer.getLatLng === 'function') {
                labelPosition = layer.getLatLng();
            }

            if (labelPosition) {
                layer.labelMarker = L.marker(labelPosition, {
                    icon: L.divIcon({
                        className: 'dag-label',
                        html: `<span>${replaceNumbers(content)}</span>`,
                        iconSize: null,
                        interactive: false
                    }),
                    interactive: false
                }).addTo(map);
            }
        }
    }
}

function initMap() {
    if (map) return;
    map = L.map('map', { attributionControl: false, zoomControl: false }).setView([23.6850, 90.3563], 7);
    intersectionPointMarkers.addTo(map);
    var googleMaps = L.tileLayer('https://{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&size=512x512&scale=2', { subdomains: ['mt0', 'mt1', 'mt2', 'mt3'], maxZoom: 21 });
    var googleSatellite = L.tileLayer('https://{s}.google.com/vt/lyrs=s&x={x}&y={y}&z={z}&size=512x512&scale=2', { subdomains: ['mt0', 'mt1', 'mt2', 'mt3'], maxZoom: 21 });
    var googleHybrid = L.tileLayer('https://{s}.google.com/vt/lyrs=y&x={x}&y={y}&z={z}&size=512x512&scale=2', { subdomains: ['mt0', 'mt1', 'mt2', 'mt3'], maxZoom: 21 });
    const esriWorldImagery = L.tileLayer("https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}");
    googleMaps.addTo(map);
    var osm = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { tileSize: 256, detectRetina: true, maxZoom: 19 });
    var baseMaps = { "Google Maps": googleMaps, "Google Satellite": googleSatellite, "Maxar Satellite": esriWorldImagery, "Google Hybrid": googleHybrid, "OpenStreetMap": osm };
    const layersControl = L.control.layers(baseMaps, null, { position: 'topright' }).addTo(map);

// Load overlays from Martin catalog
loadMartinOverlays('https://tiles.settlement.gov.bd/catalog', layersControl);

async function loadMartinOverlays(catalogUrl, layersControl) {
  const controller = new AbortController();
  const timeoutId = setTimeout(() => controller.abort(), 6000);

  try {
    const res = await fetch(catalogUrl, { cache: 'no-store', signal: controller.signal });
    clearTimeout(timeoutId);

    if (!res.ok) {
      console.warn(`[Martin] Catalog request failed (${res.status}). Tile server may be down.`);
      return;
    }

    const catalog = await res.json();
    const origin = new URL(catalogUrl).origin;
    const entries = Object.entries(catalog?.tiles || {});

    if (entries.length === 0) {
      console.warn('[Martin] Catalog has no "tiles" entries.');
      return;
    }

    entries.forEach(([name, meta]) => {
      const url = `${origin}/${encodeURIComponent(name)}/{z}/{x}/{y}`;

      if (meta?.content_type?.startsWith('image/')) {
        const layer = L.tileLayer(url, {
          tileSize: 256,
          maxZoom: 22,
          attribution: meta?.description || name
        });

        layersControl.addOverlay(layer, name);
      }
    });

    setTimeout(() => map.invalidateSize(), 0);

  } catch (err) {
    clearTimeout(timeoutId);
    const why = err.name === 'AbortError' ? 'timeout' : 'network error';
    console.warn(`[Martin] Could not load catalog (${why}). DRLS tile server may be down.`, err);
  }
}
    var pegmanControl = new L.Control.Pegman({ position: 'topright', theme: 'leaflet-pegman-v3-default' });
    pegmanControl.addTo(map);
    L.control.zoom({ position: 'topleft' }).addTo(map);
    var polylineMeasure = L.control.polylineMeasure({ position: 'topleft', unit: 'metres', units: { metres: { factor: 1, display: 'Meters', decimals: 2 }, kilometres: { factor: 0.001, display: 'Kilometers', decimals: 2 }, feet: { factor: 3.28084, display: 'Feet', decimals: 2 }, landmiles: { factor: 0.000621371, display: 'Miles', decimals: 2 }, nauticalmiles: { factor: 0.000539957, display: 'Nautical Miles', decimals: 2 } }, clearMeasurementsOnStop: true, useSubunits: true, showBearings: true, bearingTextIn: "In", bearingTextOut: "Out", showUnitControl: true });
    polylineMeasure.addTo(map);
    var info = L.control({ position: 'bottomright' });
    info.onAdd = function (map) { this._div = L.DomUtil.create('div', 'info'); this.update(); return this._div; };
    info.update = function (coords, zoom) { this._div.innerHTML = `<strong>Coordinates:</strong> ${coords ? coords.lat.toFixed(5) + ", " + coords.lng.toFixed(5) : "Hover over the map"}<br><strong>Zoom Level:</strong> ${zoom || map.getZoom()}`; };
    info.addTo(map);
    map.on('mousemove', e => info.update(e.latlng, map.getZoom()));
    map.on('zoomend', function () {
        info.update(null, map.getZoom());

        if (currentSheetLayer && typeof currentSheetLayer.eachLayer === 'function') {
            currentSheetLayer.eachLayer(function (layer) {
                updateFeatureLabel(layer);
            });
        }

        plotPolygons.forEach(layer => {
            if (map.hasLayer(layer)) {
                updateFeatureLabel(layer);
            }
        });

        drawnCircles.forEach(layer => {
            if (map.hasLayer(layer)) {
                updateFeatureLabel(layer);
            }
        });
    });

    if (isLoggedIn) {
        const EditAttributesControlClass = createCustomControlButton({ html: '✏️', title: 'Toggle Attribute Editing', className: 'edit-attributes-button', instanceRef: editAttributesControlRefs, onClick: e => { if (editMode === 'plot') return; setEditMode(editMode === 'attribute' ? 'none' : 'attribute'); } });
        map.addControl(new EditAttributesControlClass());
        const EditPlotControlClass = createCustomControlButton({ html: '📐', title: 'Toggle Plot Editing', className: 'edit-plot-button', instanceRef: editPlotControlRefs, onClick: e => { if (editMode === 'attribute') return; setEditMode(editMode === 'plot' ? 'none' : 'plot'); } });
        map.addControl(new EditPlotControlClass());
        const DownloadGeoJsonControlClass = createCustomControlButton({ html: '💾', title: 'Save Vector Data', onClick: downloadUpdatedGeoJson });
        map.addControl(new DownloadGeoJsonControlClass());
    }

    L.control.scale({
        position: 'bottomleft',
        maxWidth: 100,
        metric: true,
        imperial: true,
        updateWhenIdle: false
    }).addTo(map);

    map.on('pm:drawstart pm:editstart pm:dragstart pm:cutstart pm:removestart pm:rotatestart pm:globaleditmodetoggled pm:globaldragmodetoggled pm:globalcutmodetoggled pm:globalremovalmodetoggled pm:globaldrawmodetoggled', e => {
        if (editMode !== 'plot') return;
        isPmToolActivelyWorking = e.type.startsWith('pm:global') && e.hasOwnProperty('enabled') ? e.enabled : !e.type.startsWith('pm:global');
    });
    map.on('pm:drawend pm:editend pm:dragend pm:cutend pm:removeend pm:rotateend pm:create pm:cut pm:remove', () => isPmToolActivelyWorking = false);

    map.on('pm:create', e => {
        if (!isLoggedIn || editMode !== 'plot') return;
        showNotification(`${e.shape} drawn.`, 2000);
        const newLayer = e.layer;
        if (!newLayer.feature) newLayer.feature = { type: 'Feature', properties: { Dag_No: null }, geometry: newLayer.toGeoJSON().geometry };
        else if (!newLayer.feature.properties) newLayer.feature.properties = { Dag_No: null };
        else if (!newLayer.feature.properties.hasOwnProperty('Dag_No')) newLayer.feature.properties.Dag_No = null;

        if (e.shape === 'Circle') {
            drawnCircles.push(newLayer);
            const targetPolygons = currentSheetLayer ? currentSheetLayer.getLayers().filter(l => typeof L !== 'undefined' && L.Polygon && (l instanceof L.Polygon || (L.MultiPolygon && l instanceof L.MultiPolygon))) : [];
            if (targetPolygons.length > 0) {
                targetPolygons.forEach(polygon => {
                    if (polygon && typeof polygon.getLatLngs === 'function' && polygon.getLatLngs().length > 0) {
                        try {
                            const intersections = findCirclePolygonIntersections(newLayer, polygon);
                            intersections.forEach(point => L.circleMarker(point, { radius: 4, className: 'intersection-point' }).addTo(intersectionPointMarkers));
                        } catch (err) { }
                    }
                });
            }
            if (map.pm) map.pm.setGlobalOptions({ minRadiusCircle: null, maxRadiusCircle: null });
        }
        addLayerClickHandler(newLayer);
        updateFeatureLabel(newLayer);

        // Check if it's a polygon-like shape for plotPolygons array
        if (e.shape === 'Polygon' || e.shape === 'Rectangle' || (e.shape === 'Cut' && newLayer.pm && newLayer.pm.getShape && newLayer.pm.getShape() === 'Polygon')) {
            if (typeof newLayer.getLatLngs === 'function') { // Ensures it's a polygon-like layer
                if (plotPolygons.indexOf(newLayer) === -1) plotPolygons.push(newLayer);
            }
        }

        if (currentSheetLayer) currentSheetLayer.addLayer(newLayer);
        if (editMode === 'plot' && newLayer.pm) newLayer.pm.enable(); else if (newLayer.pm) newLayer.pm.disable();
    });

    map.on('pm:edit', e => { if (editMode === 'plot' && e.layer) updateFeatureLabel(e.layer); });
    map.on('pm:cut', e => { if (editMode === 'plot' && e.layer) updateFeatureLabel(e.layer); });

    // --- Radius Modal ---
    const radiusModal = document.getElementById('radiusModal');
    const closeRadiusModalBtn = document.getElementById('closeRadiusModalBtn');
    const cancelRadiusModalBtn = document.getElementById('cancelRadiusModalBtn');
    const confirmRadiusModalBtn = document.getElementById('confirmRadiusModalBtn');

    const modalFeetInput = document.getElementById('modal-input-feet');
    const modalInchesInput = document.getElementById('modal-input-inches');
    const modalMetersOutput = document.getElementById('modal-output-meters');
    const modalValidationError = document.getElementById('modal-validation-error');

    function openRadiusModal() {
        modalFeetInput.value = '';
        modalInchesInput.value = '';
        modalMetersOutput.value = '';
        modalValidationError.textContent = '';
        modalValidationError.style.display = 'none';
        if (radiusModal) radiusModal.style.display = 'flex';
        modalFeetInput.focus();
    }

    function closeRadiusModal() {
        if (radiusModal) radiusModal.style.display = 'none';
    }

    function convertAndDisplayModalRadius() {
        const feet = parseFloat(modalFeetInput.value) || 0;
        let inches = parseFloat(modalInchesInput.value) || 0;

        if (inches < 0) inches = 0;

        const totalInches = (feet * 12) + inches;
        const meters = totalInches * 0.0254;

        if (meters > 0) {
            modalMetersOutput.value = meters.toFixed(5);
        } else {
            modalMetersOutput.value = '';
        }
        modalValidationError.textContent = '';
        modalValidationError.style.display = 'none';
    }

    if (modalFeetInput) modalFeetInput.addEventListener('input', convertAndDisplayModalRadius);
    if (modalInchesInput) modalInchesInput.addEventListener('input', convertAndDisplayModalRadius);

    if (closeRadiusModalBtn) closeRadiusModalBtn.addEventListener('click', closeRadiusModal);
    if (cancelRadiusModalBtn) cancelRadiusModalBtn.addEventListener('click', () => {
        closeRadiusModal();
        if (map && map.pm) {
            map.pm.setGlobalOptions({ minRadiusCircle: null, maxRadiusCircle: null });
        }
    });

    if (confirmRadiusModalBtn) {
        confirmRadiusModalBtn.addEventListener('click', () => {
            const radiusInMeters = parseFloat(modalMetersOutput.value);

            if (!radiusInMeters || radiusInMeters <= 0) {
                modalValidationError.textContent = 'Please enter valid feet/inches to get a positive meter value.';
                modalValidationError.style.display = 'block';
                return;
            }

            modalValidationError.style.display = 'none';

            if (map && map.pm) {
                map.pm.setGlobalOptions({ minRadiusCircle: radiusInMeters, maxRadiusCircle: radiusInMeters });
                showNotification(`Draw circle (radius ${radiusInMeters.toFixed(2)}m). Click to set center.`, 4000);
                map.pm.enableDraw('Circle', { continueDrawing: false });
            }
            closeRadiusModal();
        });
    }


    if (radiusModal) {
        radiusModal.addEventListener('click', function (event) {
            if (event.target === radiusModal) {
                closeRadiusModal();
                if (map && map.pm) {
                    map.pm.setGlobalOptions({ minRadiusCircle: null, maxRadiusCircle: null });
                }
            }
        });
    }


    document.addEventListener('keydown', event => {
        if ((event.key === 'r' || event.key === 'R') && event.shiftKey && !event.ctrlKey && !event.altKey && !event.metaKey) {
            if (editMode !== 'plot') {
                showNotification('Plot editing must be active to draw shapes.', 3000);
                return;
            }
            const activeElement = document.activeElement;
            if (activeElement && (activeElement.tagName === 'INPUT' || activeElement.tagName === 'TEXTAREA' || activeElement.isContentEditable)) return;
            if (attributeEditorElement && attributeEditorElement.contains(activeElement)) return;
            if (!isLoggedIn || !map.pm || !map.pm.Toolbar) return;

            if (event.ctrlKey && (event.key === 'r' || event.key === 'R')) {
                event.preventDefault();
            }

            openRadiusModal();
        }
        if (event.key === 'Escape') {
            if (radiusModal && radiusModal.style.display === 'flex') {
                closeRadiusModal();
                if (map && map.pm) {
                    map.pm.setGlobalOptions({ minRadiusCircle: null, maxRadiusCircle: null });
                }
            } else if (editMode === 'attribute' && currentlyEditingLayer) {
                closeAttributeEditor();
            } else if (editMode === 'plot' && map.pm && map.pm.globalOptions.drawingMode) {
                map.pm.disableDraw();
            }
        }
    });

    map.on('pm:drawstart', e => {
        if (!isLoggedIn || editMode !== 'plot') return;
        if (e.shape === 'Circle') {
            map.once('pm:drawcancel', () => {
                if (map.pm) map.pm.setGlobalOptions({ minRadiusCircle: null, maxRadiusCircle: null });
                showNotification('Circle drawing cancelled.', 1500);
            });
        }
    });

    map.on('click', e => {
        if (editMode === 'attribute' && currentlyEditingLayer && attributeEditorElement && attributeEditorElement.style.display === 'block') {
            if (!attributeEditorElement.contains(e.originalEvent.target)) closeAttributeEditor();
        } else if (editMode === 'none' && selectedSheetFeature && e.originalEvent.target === map.getContainer()) {
            if (currentSheetLayer?.hasLayer(selectedSheetFeature) || map.hasLayer(selectedSheetFeature)) {
                try { selectedSheetFeature.setStyle({ color: 'blue', weight: 2, fillOpacity: .2 }); } catch { }
            }
            selectedSheetFeature = null;
        }
    });

    map.on('pm:split', e => {
        if (!isLoggedIn || editMode !== 'plot') return;

        const originalLayer = e.originalLayer || e.targetLayer;
        const newLayersGroup = e.layers;
        const actualNewLayers = (newLayersGroup && typeof newLayersGroup.getLayers === 'function')
            ? newLayersGroup.getLayers()
            : null;


        if (!originalLayer) {
            console.error("pm:split event: originalLayer is undefined or null. Event object:", e);
            //showNotification('Split operation error: Original layer not identified.', 3000);
            return;
        }

        if (!actualNewLayers || !Array.isArray(actualNewLayers)) {
            console.warn("pm:split event: actualNewLayers is not a valid array or is null. Event object:", e, "actualNewLayers:", actualNewLayers);
            //showNotification('Plot split operation did not produce processable new layers.', 3000);
            return;
        }

        const originalProperties = originalLayer.feature?.properties || {};
        let sourceLayerGroup = (currentSheetLayer && currentSheetLayer.hasLayer(originalLayer)) ? (currentSheetLayer) : ((geojsonLayer && geojsonLayer.hasLayer(originalLayer)) ? geojsonLayer : null);


        if (originalLayer.labelMarker && map.hasLayer(originalLayer.labelMarker)) {
            map.removeLayer(originalLayer.labelMarker);
        }
        if (originalLayer.pm) {
            originalLayer.pm.disable();
        }
        if (sourceLayerGroup && sourceLayerGroup.hasLayer(originalLayer)) {
            sourceLayerGroup.removeLayer(originalLayer);
        }
        const indexInPlotPolygons = plotPolygons.indexOf(originalLayer);
        if (indexInPlotPolygons > -1) {
            plotPolygons.splice(indexInPlotPolygons, 1);
        }
        if (map.hasLayer(originalLayer)) {
            map.removeLayer(originalLayer);
        }

        actualNewLayers.forEach((newLayer, index) => {
            if (!newLayer || typeof newLayer.toGeoJSON !== 'function') {
                console.warn(`pm:split: newLayer at index ${index} is invalid or not a GeoJSON convertible layer. Skipping.`, newLayer);
                return;
            }

            if (!newLayer.feature) {
                try {
                    newLayer.feature = { type: 'Feature', properties: {}, geometry: newLayer.toGeoJSON().geometry };
                } catch (geoJsonError) {
                    console.error(`pm:split: Failed to create GeoJSON for newLayer at index ${index}. Error: ${geoJsonError}. Skipping.`, newLayer);
                    return;
                }
            } else if (!newLayer.feature.properties) {
                newLayer.feature.properties = {};
            }

            const newProps = {};
            Object.keys(originalProperties).forEach(key => newProps[key] = null);
            if (!newProps.hasOwnProperty('Dag_No')) newProps['Dag_No'] = null;
            newLayer.feature.properties = newProps;

            addLayerClickHandler(newLayer);
            updateFeatureLabel(newLayer);

            if (sourceLayerGroup) {
                sourceLayerGroup.addLayer(newLayer);
            } else if (currentSheetLayer) {
                currentSheetLayer.addLayer(newLayer);
            } else {
                console.warn("pm:split: No sourceLayerGroup or currentSheetLayer to add new split layer to. Layer might not be added to a managed group.");
            }

            if (newLayer instanceof L.Polygon || newLayer instanceof L.MultiPolygon) {
                if (plotPolygons.indexOf(newLayer) === -1) plotPolygons.push(newLayer);
            }

            if (editMode === 'plot' && newLayer.pm) {
                newLayer.pm.enable();
            } else if (newLayer.pm) {
                newLayer.pm.disable();
            }
        });
        showNotification(`Plot split complete. Assign Dag Numbers via Attribute Edit.`, 3500);
    });
    map.on('pm:union', e => {
        if (!isLoggedIn || editMode !== 'plot') return;
        const newLayer = e.resultLayer; const originalLayersArray = e.mergedLayers;
        if (!newLayer || typeof newLayer.toGeoJSON !== 'function' || !originalLayersArray || !Array.isArray(originalLayersArray) || originalLayersArray.length < 1) {
            showNotification('Union operation failed.', 3000); return;
        }
        const combinedPropertiesKeys = {}; let sourceLayerGroup = null;
        originalLayersArray.forEach(originalLayer => {
            if (originalLayer.labelMarker && map.hasLayer(originalLayer.labelMarker)) map.removeLayer(originalLayer.labelMarker);
            if (originalLayer?.feature?.properties) Object.keys(originalLayer.feature.properties).forEach(key => combinedPropertiesKeys[key] = true);
            if (!sourceLayerGroup) { if (currentSheetLayer?.hasLayer(originalLayer)) sourceLayerGroup = currentSheetLayer; else if (geojsonLayer?.hasLayer(originalLayer)) sourceLayerGroup = geojsonLayer; }
            if (originalLayer) {
                if (originalLayer.pm) originalLayer.pm.disable();
                if (sourceLayerGroup?.hasLayer(originalLayer)) sourceLayerGroup.removeLayer(originalLayer);
                const index = plotPolygons.indexOf(originalLayer); if (index > -1) plotPolygons.splice(index, 1);
                map.removeLayer(originalLayer);
            }
        });
        if (!newLayer.feature) { try { newLayer.feature = { type: 'Feature', properties: {}, geometry: newLayer.toGeoJSON().geometry }; } catch { showNotification('Union failed: geometry error.', 3000); return; } }
        else if (!newLayer.feature.properties) newLayer.feature.properties = {};
        const newProps = {}; Object.keys(combinedPropertiesKeys).forEach(key => newProps[key] = null);
        if (!newProps.hasOwnProperty('Dag_No')) newProps['Dag_No'] = null;
        newLayer.feature.properties = newProps;
        addLayerClickHandler(newLayer); updateFeatureLabel(newLayer);
        if (sourceLayerGroup) sourceLayerGroup.addLayer(newLayer); else if (currentSheetLayer) currentSheetLayer.addLayer(newLayer);
        if (newLayer instanceof L.Polygon || newLayer instanceof L.MultiPolygon) { if (plotPolygons.indexOf(newLayer) === -1) plotPolygons.push(newLayer); }
        if (editMode === 'plot' && newLayer.pm) newLayer.pm.enable(); else if (newLayer.pm) newLayer.pm.disable();
        showNotification(`Plots merged successfully. Assign Dag Number via Attribute Edit.`, 3500);
    });
    map.on('pm:remove', (e) => {
        const layer = e.layer;
        if (layer instanceof L.Polygon && !(layer instanceof L.Rectangle)) {
            layer.addTo(map);
        }
    });
}



function addLayerClickHandler(layer) {
    layer.off('click').on('click', function (event) {
        if (editMode === 'plot') return;
        L.DomEvent.stopPropagation(event);
        if (editMode === 'attribute') {
            if (isLoggedIn && !isPmToolActivelyWorking) {
                if (currentlyEditingLayer && currentlyEditingLayer !== layer) closeAttributeEditor();
                showAttributeEditor(layer);
            }
        } else if (editMode === 'none') {
            if (selectedSheetFeature && selectedSheetFeature !== layer && (currentSheetLayer?.hasLayer(selectedSheetFeature) || map.hasLayer(selectedSheetFeature))) {
                try { selectedSheetFeature.setStyle({ color: 'blue', weight: 2, fillOpacity: .2 }); } catch { }
            }
            selectedSheetFeature = layer;
            try { selectedSheetFeature.setStyle({ color: 'red', weight: 4, fillOpacity: .5 }); selectedSheetFeature.bringToFront(); } catch { }
            var contentForModal = selectedSheetFeature.feature?.properties?.Dag_No;
            if (contentForModal !== null && contentForModal !== undefined) {
                $('#featureDetails').html(replaceNumbers(String(contentForModal)));
                var featureModalInstance = new bootstrap.Modal(document.getElementById('featureModal'));
                featureModalInstance.show(); ShowData(contentForModal);
            } else {
                $('#featureDetails').html('N/A'); $('#p_dag_no').text('N/A'); $('#dag_area').text(''); $('#mouza_des').text('');
                $("#khatInfoTbl").html('<tr><td colspan="5" class="text-center">No Dag Number assigned.</td></tr>');
                var featureModalInstance = new bootstrap.Modal(document.getElementById('featureModal'));
                featureModalInstance.show();
            }
        }
    });
    layer.off('mouseover').on('mouseover', function () { if (editMode === 'attribute' && isLoggedIn && !isPmToolActivelyWorking) map.getContainer().style.cursor = 'pointer'; });
    layer.off('mouseout').on('mouseout', function () { if (editMode === 'attribute') map.getContainer().style.cursor = ''; });
}


function downloadUpdatedGeoJson() {
    const features = [];
    const processedLayers = new Set();

    function addFeature(layer) {
        if (!layer || processedLayers.has(layer._leaflet_id) || typeof layer.toGeoJSON !== 'function' || layer instanceof L.TileLayer) return;

        try {
            const feature = layer.toGeoJSON();
            feature.properties = layer.feature?.properties ? JSON.parse(JSON.stringify(layer.feature.properties)) : {};
            delete feature.properties.pm_id;
            delete feature.properties._leaflet_id;
            delete feature.properties.leaflet_pm_shape;
            features.push(feature);
            processedLayers.add(layer._leaflet_id);
        } catch (e) { console.error(e); }
    }

    // Collect layers
    if (currentSheetLayer) currentSheetLayer.eachLayer(addFeature);
    drawnCircles.forEach(circleLayer => { if (circleLayer && map.hasLayer(circleLayer)) addFeature(circleLayer); });
    if (geojsonLayer && geojsonLayer !== currentSheetLayer) geojsonLayer.eachLayer(addFeature);
    map.eachLayer(layer => {
        if (layer.pm && layer.pm.enabled() && !(layer instanceof L.LayerGroup) && typeof layer.toGeoJSON === 'function') {
            addFeature(layer);
        }
    });

    if (features.length === 0) {
        alert("No features to send.");
        return;
    }

    const geoJsonData = {
        type: "FeatureCollection",
        features: features
    };

    var mouzaId = $('#MouzaSelect:visible').val() || $('.mobile-form #MouzaSelect:visible').val();
    var comcod = $('#districtSelect option:selected').data('compcode');
    var shetnum = $('#mapSheetNo:visible').val() || $('.mobile-form #mapSheetNo:visible').val();
    var jorip = $('#jorip1:visible').val() || $('.mobile-form #jorip1:visible').val();


    $.ajax({
        url: "/Khatian/UpdateShetInfo",
        type: "POST",
        data: {
            unitcod: mouzaId,
            comcod: comcod,
            shetnum: shetnum,
            rsnum: jorip,
            geojson: JSON.stringify(geoJsonData)
        },
        success: function (response) {
            console.log("Server response:", response);
            alert("তথ্য সংরক্ষণ করা হয়েছে,ধন্যবাদ");
        },
        error: function (xhr, status, error) {
            console.error("Error sending data:", error);
            alert("তথ্য সংরক্ষণ করা যায় নাই ,ধন্যবাদ.");
        }
    });

}




$(document).ready(function () {
    initMap();
    let initialDivOption = '<option value="" disabled selected>নির্বাচন করুন</option>';
    $('#divitionselect, .mobile-form #divitionselect').append(initialDivOption);
    $.ajax({
        type: "POST", url: "/Map/GetDivisionList", dataType: 'json', beforeSend: () => $("#prelaod").show(), complete: () => setTimeout(() => $("#prelaod").hide(), 400),
        success: data => { var toAppend = ''; data.forEach(item => toAppend += `<option value="${item.unitcod}">${item.unitdesc1}</option>`); $('#divitionselect, .mobile-form #divitionselect').append(toAppend); }, error: () => { }
    });

    function customMatcherForNumerals(params, data) {
        if ($.trim(params.term) === '') {
            return data;
        }

        if (typeof data.text === 'undefined') {
            return null;
        }

        let searchTerm = params.term.toLowerCase();

        let optionTextOriginal = data.text.toLowerCase();

        function convertBengaliToEnglishNumerals(str) {
            if (typeof str !== 'string') return '';
            const bengaliDigits = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
            const englishDigits = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
            let newStr = "";
            for (let i = 0; i < str.length; i++) {
                let char = str[i];
                let index = bengaliDigits.indexOf(char);
                if (index !== -1) {
                    newStr += englishDigits[index];
                } else {
                    newStr += char;
                }
            }
            return newStr;
        }

        let optionTextWithEnglishNumerals = convertBengaliToEnglishNumerals(optionTextOriginal);

        if (optionTextOriginal.indexOf(searchTerm) > -1) {
            return data;
        }

        if (optionTextWithEnglishNumerals.indexOf(searchTerm) > -1) {
            return data;
        }

        return null;
    }

    const dropdownSelectors = [
        '#divitionselect', '#districtSelect', '#jorip1',
        '#mapThanaSelect', '#MouzaSelect', '#mapSheetNo', '#mapDagNo'
    ];

    dropdownSelectors.forEach(function (baseSelector) {
        let desktopEl = $(baseSelector + ':not(.mobile-form ' + baseSelector + ')');
        let mobileEl = $('.mobile-form ' + baseSelector);

        if (desktopEl.length && desktopEl.hasClass('select2-single')) {
            desktopEl.select2({
                matcher: customMatcherForNumerals
            });
        }
        if (mobileEl.length && mobileEl.hasClass('select2-single')) {
            mobileEl.select2({
                matcher: customMatcherForNumerals
            });
        }
    });


    function setupMobileViewIds(selector) {
        const $form = $(selector); const isVisible = $form.css('display') !== 'none'; const $childItems = $form.find('[id]');
        $childItems.each(function () {
            const $item = $(this); const originalId = $item.data('original-id') || $item.attr('id');
            if (originalId && !$item.data('original-id')) $item.data('original-id', originalId);
            if (isVisible) $item.attr('id', originalId); else if ($item.attr('id') === originalId) { }
        });
    }
    function runUpdateMobileViewIds() { setupMobileViewIds('.mobile-form'); }
    runUpdateMobileViewIds(); $(window).on('resize', runUpdateMobileViewIds);
    $(".navItem").find('.active').removeClass("active"); $(".navItem").children('.n3').addClass("active");
    $(".for_icon").click(function () { $(".inside_form").hide(); $(this).hide(); $(".for_show_form").show(); });
    $(".for_show_form").click(function () { $(".inside_form").show(); $(".for_icon").show(); $(this).hide(); });




    function handleDropdownChange(selector, targetSelector, url, dataParamsFunc, optionFormatFunc) {
        $(document).on('change', selector, function (event) {
            event.preventDefault(); const $source = $(this); const sourceId = $source.data('original-id') || $source.attr('id'); const value = $source.val(); const comcod = $source.children("option:selected").data("comcod");
            const targetBaseId = targetSelector.replace(', .mobile-form ', '').substring(1); const $targetDesktop = $('#' + targetBaseId); const $targetMobile = $('.mobile-form #' + targetBaseId);
            let resetSelectorsInfo = [];
            if (sourceId === 'divitionselect') resetSelectorsInfo = [{ baseId: 'districtSelect' }, { baseId: 'jorip1' }, { baseId: 'mapThanaSelect' }, { baseId: 'MouzaSelect' }, { baseId: 'mapSheetNo' }, { baseId: 'mapDagNo' }];
            else if (sourceId === 'districtSelect') resetSelectorsInfo = [{ baseId: 'jorip1' }, { baseId: 'mapThanaSelect' }, { baseId: 'MouzaSelect' }, { baseId: 'mapSheetNo' }, { baseId: 'mapDagNo' }];
            else if (sourceId === 'jorip1') resetSelectorsInfo = [{ baseId: 'mapThanaSelect' }, { baseId: 'MouzaSelect' }, { baseId: 'mapSheetNo' }, { baseId: 'mapDagNo' }];
            else if (sourceId === 'mapThanaSelect') resetSelectorsInfo = [{ baseId: 'MouzaSelect' }, { baseId: 'mapSheetNo' }, { baseId: 'mapDagNo' }];
            else if (sourceId === 'MouzaSelect') resetSelectorsInfo = [{ baseId: 'mapSheetNo' }, { baseId: 'mapDagNo' }];
            else if (sourceId === 'mapSheetNo') resetSelectorsInfo = [{ baseId: 'mapDagNo' }];
            resetSelectorsInfo.forEach(info => { $('#' + info.baseId + ', .mobile-form #' + info.baseId).empty().append('<option value="" disabled selected>নির্বাচন করুন</option>').trigger('change.select2'); });
            $targetDesktop.empty().append('<option value="" disabled selected>নির্বাচন করুন</option>'); $targetMobile.empty().append('<option value="" disabled selected>নির্বাচন করুন</option>');
            if (!value) { $targetDesktop.trigger('change.select2'); $targetMobile.trigger('change.select2'); return; }
            const activeDistrictId = $('#districtSelect:visible').val() || $('.mobile-form #districtSelect:visible').val();
            const activeJoripId = $('#jorip1:visible').val() || $('.mobile-form #jorip1:visible').val();
            const activeThanaId = $('#mapThanaSelect:visible').val() || $('.mobile-form #mapThanaSelect:visible').val();
            $.ajax({
                type: "POST", url: url, data: dataParamsFunc(value, comcod, activeDistrictId, activeJoripId, activeThanaId), dataType: 'json', beforeSend: () => $("#prelaod").show(), complete: () => setTimeout(() => $("#prelaod").hide(), 400),
                success: data => { var toAppend = optionFormatFunc(data); $targetDesktop.append(toAppend); $targetMobile.append(toAppend); $targetDesktop.trigger('change.select2'); $targetMobile.trigger('change.select2'); },
                error: () => { $targetDesktop.trigger('change.select2'); $targetMobile.trigger('change.select2'); }
            });
        });
    }

    // Division → District
    handleDropdownChange(
        '#divitionselect, .mobile-form #divitionselect',
        '#districtSelect, .mobile-form #districtSelect',
        '/Khatian/getdistrictlistdivisionwise',
        val => ({ divid: val }),
        data => data.map(item => {
            const unitdesc = item.unitdesc1 || '';
            const unitrefs = item.unitrefs?.trim() || '';

            const displayText = unitrefs !== ''
                ? `${unitdesc} (${unitrefs})`
                : `${unitdesc}`;

            return `<option data-compcode="${item.comcod}" value="${item.unitcod}">${displayText}</option>`;
        }).join('')
    );


    // District → Survey (Jorip)
    handleDropdownChange(
        '#districtSelect, .mobile-form #districtSelect',
        '#jorip1, .mobile-form #jorip1',
        '/Khatian/GetSurveyListDistrictWise',
        val => {
            const compcode = $('#districtSelect option:selected').data('compcode') ||
                $('.mobile-form #districtSelect option:selected').data('compcode') || '';

            // Retrieve from sessionStorage into another variable

            return { districtid: val, comcod: compcode };
        },
        data => data.map(item =>
            `<option value="${item.rsnum}">${item.rsname}</option>`
        ).join('')
    );


    // Survey → Thana/Upazila
    handleDropdownChange(
        '#jorip1, .mobile-form #jorip1',
        '#mapThanaSelect, .mobile-form #mapThanaSelect',
        '/Khatian/GetThanaListBySurveyMap',
        (val, _c, districtId) => {
            const compcode = $('#districtSelect option:selected').data('compcode') ||
                $('.mobile-form #districtSelect option:selected').data('compcode') || '';
            return { comcod: compcode, rsno1: val, districtid: districtId };
        },
        data => data.map(item =>
            `<option value="${item.upzcod}" data-compcode="${item.comcod}">
              ${engToBengali(item.upzcod.substring(4, 6))} - ${item.upazila}
             </option>`
        ).join('')
    );

    // Thana → Mouza
    handleDropdownChange(
        '#mapThanaSelect, .mobile-form #mapThanaSelect',
        '#MouzaSelect, .mobile-form #MouzaSelect',
        '/Khatian/GetMouzaListBySurveyMap',
        (val, _c, _d, joripId) => {
            const comcod = $('#mapThanaSelect option:selected').data('compcode') ||
                $('.mobile-form #mapThanaSelect option:selected').data('compcode') || '';
            return { comcod: comcod, rsnum: joripId, unitcod: val };
        },
        data => {
            let uM = {};
            let result = '';

            data.forEach(i => {
                if (i.unitnam && !uM[i.unitnam]) {
                    uM[i.unitnam] = i.unitcod;

                    // ✅ Add comcod in data-compcode here
                    result += `<option value="${i.unitcod}" data-compcode="${i.comcod}">
                    ${engToBengali(i.unitcod.substring(6, 9))} - ${i.unitnam}
                </option>`;
                }
            });
            return result;
        }
    );


    // Mouza → Sheet
    handleDropdownChange(
        '#MouzaSelect, .mobile-form #MouzaSelect',
        '#mapSheetNo, .mobile-form #mapSheetNo',
        '/Khatian/GetMouzaListBySurveyMapForshet',
        (val, _c, _d, joripId) => {
            const comcod = $('#MouzaSelect option:selected').data('compcode') ||
                $('.mobile-form #MouzaSelect option:selected').data('compcode') || '';
            return {
                comcod: comcod,
                rsnum: joripId,
                unitcod: val
            };
        },
        data => data.map(item =>
            `<option value="${item.shetnum}" data-compcode="${item.comcod}">শীট - ${engToBengali(item.shetnum)}</option>`
        ).join('')
    );






    // --- DIVISION CHANGE ---
    $(document).on('change', '#divitionselect, .mobile-form #divitionselect', function (event) {
        event.preventDefault();
        var divid = $(this).val();

        // Clear lower-level boundaries and current division boundary
        displayBoundary(null, 'district');
        displayBoundary(null, 'upazila');
        displayBoundary(null, 'division'); // Clear previous division boundary before loading new one

        // Clear sheet layer and Dag No dropdown (existing logic is good)
        if (currentSheetLayer && map.hasLayer(currentSheetLayer)) {
            currentSheetLayer.eachLayer(l => {
                if (l.labelMarker && map.hasLayer(l.labelMarker)) map.removeLayer(l.labelMarker);
                if (l.pm) l.pm.disable();
            });
            map.removeLayer(currentSheetLayer);
            currentSheetLayer = null;
            selectedSheetFeature = null;
            plotPolygons.length = 0; // Clear plot polygons as well
        }
        $('#mapDagNo, .mobile-form #mapDagNo')
            .empty().append('<option value="default" selected disabled>নির্বাচন করুন</option>').trigger('change.select2');


        // Reset subsequent dropdowns (District, Jorip, Thana, Mouza, Sheet No)
        const resetSelectors = ['#districtSelect', '#jorip1', '#mapThanaSelect', '#MouzaSelect', '#mapSheetNo'];
        resetSelectors.forEach(baseSelector => {
            $(baseSelector + ', .mobile-form ' + baseSelector)
                .empty().append('<option value="" disabled selected>নির্বাচন করুন</option>').trigger('change.select2');
        });


        if (divid) {
            $("#prelaod").show();
            $.ajax({
                type: "POST",
                url: "/Map/GetallBoundaryJson",
                data: { unitcode: divid },
                dataType: 'json',
                success: function (response) {
                    if (response.success && response.geoJson) {
                        displayBoundary(response.geoJson, 'division');
                    }
                    //else {
                    //    showNotification(response.message || 'বিভাগের সীমানা ডেটা পাওয়া যায়নি।', 3000);
                    //}
                },
                error: function () {
                    showNotification('Failed to Get Boundary.', 3000);
                },
                complete: function () {
                    setTimeout(() => $("#prelaod").hide(), 100);
                }
            });
        }
    });

    // --- DISTRICT CHANGE ---
    // This event fires when a district is selected from the populated dropdown
    $(document).on('change', '#districtSelect, .mobile-form #districtSelect', function (event) {
        event.preventDefault();
        var districtId = $(this).val();

        // Clear other boundaries
        displayBoundary(null, 'division');
        displayBoundary(null, 'upazila');
        displayBoundary(null, 'district');

        // Clear sheet layer and Dag No dropdown (if not already handled by handleDropdownChange, but good to be safe)
        if (currentSheetLayer && map.hasLayer(currentSheetLayer)) {
            currentSheetLayer.eachLayer(l => {
                if (l.labelMarker && map.hasLayer(l.labelMarker)) map.removeLayer(l.labelMarker);
                if (l.pm) l.pm.disable();
            });
            map.removeLayer(currentSheetLayer);
            currentSheetLayer = null;
            selectedSheetFeature = null;
            plotPolygons.length = 0;
        }
        $('#mapDagNo, .mobile-form #mapDagNo')
            .empty().append('<option value="default" selected disabled>নির্বাচন করুন</option>').trigger('change.select2');


        // Reset subsequent dropdowns (Jorip, Thana, Mouza, Sheet No)
        // Note: handleDropdownChange already does this, but this ensures it if this event fires independently
        const resetSelectors = ['#jorip1', '#mapThanaSelect', '#MouzaSelect', '#mapSheetNo'];
        resetSelectors.forEach(baseSelector => {
            $(baseSelector + ', .mobile-form ' + baseSelector)
                .empty().append('<option value="" disabled selected>নির্বাচন করুন</option>').trigger('change.select2');
        });


        if (districtId) {
            $("#prelaod").show();
            $.ajax({
                type: "POST",
                url: "/Map/GetallBoundaryJson",
                data: { unitcode: districtId },
                dataType: 'json',
                success: function (response) {
                    if (response.success && response.geoJson) {
                        displayBoundary(response.geoJson, 'district');
                    }
                    //else {
                    //    showNotification(response.message || 'জেলার সীমানা ডেটা পাওয়া যায়নি।', 3000);
                    //}
                },
                error: function () {
                    showNotification('জেলার সীমানা আনতে ত্রুটি হয়েছে।', 3000);
                },
                complete: function () {
                    setTimeout(() => $("#prelaod").hide(), 100);
                }
            });
        }
    });

    // Upazila Change

    $(document).on('change', '#mapThanaSelect, .mobile-form #mapThanaSelect', function (event) {
        event.preventDefault();
        var upazilaId = $(this).val();
        var joripId = $('#jorip1:visible').val() || $('.mobile-form #jorip1:visible').val();

        // Clear other boundaries
        displayBoundary(null, 'district');
        displayBoundary(null, 'upazila');

        // Clear sheet layer and Dag No dropdown
        if (currentSheetLayer && map.hasLayer(currentSheetLayer)) {
            currentSheetLayer.eachLayer(l => {
                if (l.labelMarker && map.hasLayer(l.labelMarker)) map.removeLayer(l.labelMarker);
                if (l.pm) l.pm.disable();
            });
            map.removeLayer(currentSheetLayer);
            currentSheetLayer = null;
            selectedSheetFeature = null;
            plotPolygons.length = 0;
        }
        $('#mapDagNo, .mobile-form #mapDagNo')
            .empty().append('<option value="default" selected disabled>নির্বাচন করুন</option>').trigger('change.select2');

        // Reset subsequent dropdowns (Mouza, Sheet No)
        const resetSelectors = ['#MouzaSelect', '#mapSheetNo'];
        resetSelectors.forEach(baseSelector => {
            $(baseSelector + ', .mobile-form ' + baseSelector)
                .empty().append('<option value="" disabled selected>নির্বাচন করুন</option>').trigger('change.select2');
        });


        if (upazilaId && joripId) {
            $("#prelaod").show();
            $.ajax({
                type: "POST",
                url: "/Map/GetallBoundaryJson",
                data: { unitcode: upazilaId },
                dataType: 'json',
                success: function (response) {
                    if (response.success && response.geoJson) {
                        displayBoundary(response.geoJson, 'upazila');
                    }
                    //else {
                    //    showNotification(response.message || 'উপজেলার সীমানা ডেটা পাওয়া যায়নি।', 3000);
                    //}
                },
                error: function () {
                    showNotification('Failed to Bring Boundary. Please Check if You have Internet Connection.', 3000);
                },
                complete: function () {
                    setTimeout(() => $("#prelaod").hide(), 100);
                }
            });
        } else if (upazilaId && !joripId) {
            showNotification('অনুগ্রহ করে প্রথমে জরিপ নির্বাচন করুন।', 3000);
        }
    });


    // Selection of Mouza Sheet
    $(document).on('change', '#mapSheetNo, .mobile-form #mapSheetNo', function () {
        var sheetNo = $(this).val();

        const $aMS = $('#MouzaSelect:visible').length ? $('#MouzaSelect') : $('.mobile-form #MouzaSelect');
        const $aJS = $('#jorip1:visible').length ? $('#jorip1') : $('.mobile-form #jorip1');
        const $aDS = $('#districtSelect:visible').length ? $('#districtSelect') : $('.mobile-form #districtSelect');
        const $aDD = $('#mapDagNo'), $aDM = $('.mobile-form #mapDagNo');

        const $sheetSelect = $('#mapSheetNo:visible').length ? $('#mapSheetNo') : $('.mobile-form #mapSheetNo');
        const comcod = $sheetSelect.find('option:selected').data('compcode') || '';

        let joripid = $aJS.val();
        let mouzaId = $aMS.val();

        if (!sheetNo) return;

        if (currentSheetLayer && map.hasLayer(currentSheetLayer)) {
            currentSheetLayer.eachLayer(l => {
                if (l.labelMarker && map.hasLayer(l.labelMarker)) map.removeLayer(l.labelMarker);
                if (l.pm) l.pm.disable();
            });
            map.removeLayer(currentSheetLayer);
        }

        currentSheetLayer = null;
        selectedSheetFeature = null;
        plotPolygons.length = 0;
        $aDD.empty().append('<option value="default" selected disabled>নির্বাচন করুন</option>').trigger('change.select2');
        $aDM.empty().append('<option value="default" selected disabled>নির্বাচন করুন</option>').trigger('change.select2');
        setEditMode('none');

        if (upazilaBoundaryLayer && map.hasLayer(upazilaBoundaryLayer)) {
            displayBoundary(null, 'upazila');
        }

        $.ajax({
            type: "POST",
            url: "/Khatian/GetSheetJsonBySurvey",
            data: {
                rsnum: joripid,
                comcod: comcod,
                unitcod: mouzaId,
                sheetno: sheetNo
            },
            dataType: 'json',
            beforeSend: () => $("#prelaod").show(),
            complete: () => $("#prelaod").hide(),
            success: data => {
                if (!data || (typeof data === 'object' && !Object.keys(data).length && data.constructor === Object) || (typeof data === 'string' && !data.trim())) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'No Data',
                        text: 'No map data found for the selected sheet.',
                        confirmButtonText: 'OK'
                    });
                    return;
                }

                try {
                    currentSheetLayer = L.geoJSON(data, {
                        style: {
                            color: "blue",
                            weight: 2,
                            fillOpacity: 0.2
                        },
                        onEachFeature: (feat, lyr) => {
                            if (feat?.properties) {
                                updateFeatureLabel(lyr);
                                addLayerClickHandler(lyr);
                                if (lyr instanceof L.Polygon || lyr instanceof L.MultiPolygon) plotPolygons.push(lyr);
                                if (lyr.pm) lyr.pm.disable();
                            }
                        }
                    });

                    if (!currentSheetLayer || !currentSheetLayer.getBounds || !Object.keys(currentSheetLayer.getLayers()).length) {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: 'Failed to parse GeoJSON or no features found.',
                            confirmButtonText: 'OK'
                        });
                        currentSheetLayer = null;
                        return;
                    }

                    currentSheetLayer.addTo(map);
                    displayBoundary(null, 'upazila');

                } catch (e) {
                    Swal.fire({
                        icon: 'error',
                        title: 'Layer Error',
                        text: 'Error creating GeoJSON layer: ' + e.message,
                        confirmButtonText: 'OK'
                    });
                    currentSheetLayer = null;
                    return;
                }

                setTimeout(() => {
                    if (currentSheetLayer?.getBounds()?.isValid())
                        map.flyTo(currentSheetLayer.getBounds().getCenter(), 19, { duration: 0.5 });
                }, 100);

                let dagN = [];
                $aDD.add($aDM).empty().append($("<option>").val("default").text("নির্বাচন করুন").prop('disabled', true).prop('selected', true));
                if (currentSheetLayer?.eachLayer)
                    currentSheetLayer.eachLayer(fL => {
                        let c = fL.feature?.properties?.Dag_No;
                        c = c ? String(c) : '';
                        if (c && !dagN.includes(c)) dagN.push(c);
                    });

                dagN.sort((a, b) => {
                    const nA = parseInt(a, 10), nB = parseInt(b, 10);
                    if (!isNaN(nA) && !isNaN(nB)) return nA - nB;
                    if (!isNaN(nA)) return -1;
                    if (!isNaN(nB)) return 1;
                    return a.localeCompare(b);
                }).forEach(d => {
                    const oH = $("<option>").val(d).text(replaceNumbers(d));
                    $aDD.append(oH.clone());
                    $aDM.append(oH);
                });

                $aDD.add($aDM).trigger('change.select2');
            },
            error: () => {
                Swal.fire({
                    icon: 'error',
                    title: 'Server Error',
                    text: 'Failed to fetch map data. Please try again.',
                    confirmButtonText: 'OK'
                });
            }
        });
    });



    // Selection of Dag No
    $(document).on('change', '#mapDagNo, .mobile-form #mapDagNo', function () {
        let selectedDagNoValue = $(this).val();
        if (!selectedDagNoValue || selectedDagNoValue === "default" || selectedDagNoValue === "") {
            if (editMode === 'none' && selectedSheetFeature && (currentSheetLayer?.hasLayer(selectedSheetFeature) || (map && map.hasLayer(selectedSheetFeature)))) {
                try {
                    selectedSheetFeature.setStyle({
                        color: 'blue',
                        weight: 2,
                        fillOpacity: 0.2
                    });
                } catch (e) { console.error("Error resetting style for default selection:", e); }
            }
            selectedSheetFeature = null;
            return;
        }

        let selectedDagNo = selectedDagNoValue.toString().trim().toLowerCase();

        if (editMode === 'none' && selectedSheetFeature && (currentSheetLayer?.hasLayer(selectedSheetFeature) || (map && map.hasLayer(selectedSheetFeature)))) {
            try {
                selectedSheetFeature.setStyle({
                    color: 'blue',
                    weight: 2,
                    fillOpacity: 0.2
                });
            } catch (e) { console.error("Error resetting previous feature style:", e); }
        }

        selectedSheetFeature = null;
        let foundFeature = false;

        if (currentSheetLayer && typeof currentSheetLayer.eachLayer === 'function') {
            currentSheetLayer.eachLayer(function (featureLayer) {
                if (foundFeature) return;

                let dagNoProperty = featureLayer.feature?.properties?.Dag_No;
                let currentDagNo = (dagNoProperty !== undefined && dagNoProperty !== null) ? String(dagNoProperty).trim().toLowerCase() : '';

                if (currentDagNo === selectedDagNo) {
                    selectedSheetFeature = featureLayer;
                    foundFeature = true;

                    if (editMode === 'none') {
                        try {
                            selectedSheetFeature.setStyle({
                                color: 'red',
                                weight: 4,
                                fillOpacity: 0.5
                            });
                            if (typeof selectedSheetFeature.bringToFront === 'function') {
                                selectedSheetFeature.bringToFront();
                            }
                        } catch (e) { console.error("Error applying highlight style:", e); }
                    }

                    const geometry = selectedSheetFeature.feature?.geometry;
                    if (geometry && geometry.type === 'Point' && typeof selectedSheetFeature.getLatLng === 'function') {
                        map.flyTo(selectedSheetFeature.getLatLng(), 18, {
                            duration: 0.5
                        });
                    } else if (typeof selectedSheetFeature.getBounds === 'function' && selectedSheetFeature.getBounds().isValid()) {
                        map.flyTo(selectedSheetFeature.getBounds().getCenter(), map.getBoundsZoom(selectedSheetFeature.getBounds(), false, [50, 50]), {
                            padding: [50, 50],
                            duration: 0.5
                        });
                    } else if (typeof selectedSheetFeature.getLatLng === 'function') {
                        map.flyTo(selectedSheetFeature.getLatLng(), 18, { duration: 0.5 });
                    }
                    else {
                        console.warn("Selected feature is not a Point or does not have valid bounds/latlng:", selectedSheetFeature);
                    }
                    return;
                }
            });
        } else {
            console.warn("currentSheetLayer is not defined or not a LayerGroup.");
        }

        if (!foundFeature) {
            showNotification(`Plot with Dag No ${replaceNumbers(selectedDagNo)} not found on the current sheet.`, 3000);
        }
    });
});



const observer = new MutationObserver((mutations) => {
    let panoCanvasUpdated = false;
    mutations.forEach((mutation) => {
        mutation.addedNodes.forEach((node) => {
            if (node.nodeType !== 1 || node.tagName !== "DIV") return;
            if (node.textContent?.trim() === "For development purposes only") { node.remove(); return; }
            const canvas = document.querySelector('.mapsConsumerUiSceneCoreScene__canvas');
            const panoCanvas = document.querySelector('.pano-canvas');
            if (canvas && panoCanvas && !panoCanvasUpdated) {
                const filterValue = window.getComputedStyle(canvas).filter;
                panoCanvas.style.filter = filterValue.includes('invert(1)') ? 'invert(1)' : '';
                panoCanvasUpdated = true;
            }
        });
    });
});
observer.observe(document.body, { childList: true, subtree: true });