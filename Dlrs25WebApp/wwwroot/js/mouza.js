


$(document).ready(function () {
$.ajax(
    {
        type: "POST", //HTTP POST Method
        url: "/Khatian/GetAllZonesInfoList", // Controller/View
        dataType: 'json',
        success: function (data) {
            $('#zoneSelectMouza').empty();
            var toAppend = '';
            toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
            for (var i = 0; i < data.length; i++) {
                toAppend += '<option  value="' + data[i]['sisterof'] + '">' + data[i]['comsnam'] + '</option>';
            }

            $('#zoneSelectMouza').append(toAppend);
        },
        error: function () {

        }
    });

$("#caseType").on("change", function () {
    $("#prelaod").show(); // Show loader

    // Simulate a process (e.g., an AJAX request)
    setTimeout(function () {
        $("#prelaod").hide(); // Hide loader after 2 seconds
    }, 500);
});



$("#zoneSelectMouza").on("change", function (e) {
    e.preventDefault();
    submitFrom();
    //$('#cover-spin').css('display', 'block');
    var zoneId = $('#zoneSelectMouza').val();

    $.ajax(
        {
            type: "POST", //HTTP POST Method
            url: "/Khatian/GetDistricList1", // Controller/View
            data: { //Passing data
                zoneid1: zoneId, //Reading district values using Jquery
            },
            dataType: 'json',

            beforeSend: function () {
                $("#prelaod").show();
            },

            complete: function () {
                setTimeout(function () {
                    $("#prelaod").hide();
                }, 400);
            },

            success: function (data) {
                //$('#loading').addClass('d-none');
                $('#cover-spin').css('display', 'none');


                $(".mytable").remove();


                $(".zoneInfo").append(data);
                $(".mouzaInfo").addClass("d-none");


                var ad = $('.divCode1').attr('atr');

                if (ad == null) {

                    $(".div-label").addClass("d-none");
                } else {
                    $(".div-label").removeClass("d-none");

                    var divname = getDivisionName(ad);
                    $(".divisionName").text(divname);
                    //alert(divname);
                }

                //return;

                $('#districtSelectMouza').empty();
                var toAppend = '';
                toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                //if(typeof data === 'object'){
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['unitcod'] + '">' + data[i]['unitnam'] + '</option>';
                }
                //}
                $('#districtSelectMouza').append(toAppend);
            },
            error: function () {
                $.notify(data.message, {
                    globalPosition: "top center",
                    className: "danger"
                })
            }
        });
});

$("#districtSelectMouza").on("change", function (e) {
    e.preventDefault();
    $("#prelaod").show(); // Show loader

    // Simulate a process (e.g., an AJAX request)
    setTimeout(function () {
        $("#prelaod").hide(); // Hide loader after 2 seconds
    }, 500);
    var comcod = $('#zoneSelectMouza').val();
    var districtId = $('#districtSelectMouza').val();
    $.ajax(
        {
            type: "POST", //HTTP POST Method
            url: "/Khatian/GetThanaforMouzaList", // Controller/View
            data: { //Passing data
                districtid: districtId,
                rsno1: "201901",
                comcod: comcod//Reading district values using Jquery
            },
            dataType: 'json',

            success: function (data) {
                $('#psSelectMouza').empty();
                var disid = "";
                var toAppend = '';
                toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                //if(typeof data === 'object'){
                for (var i = 0; i < data.length; i++) {
                    // disid = data[i]['unitcod'];
                    toAppend += '<option value="' + data[i]['upzcod'] + '">' + data[i]['upazila'] + '</option>';
                }



                //}
                $('#psSelectMouza').append(toAppend);


                $(".thana").live("click", function () {
                    alert();
                    var thanaid = $("#thana").attr("unitcod");
                    alert(thanaid);
                })


            },
            error: function () {
                $.notify(data.message, {
                    globalPosition: "top center",
                    className: "danger"
                })
            }
        });
});

function mouzaInfoClik(unitcod, unitnam) {
    //    alert(unitcod);
    var unitcod1 = unitcod;
    var mouzanam = unitnam;

    //   alert(unitnam);

    $.ajax(
        {
            type: "POST", //HTTP POST Method
            url: "/Khatian/GetMouzaInfo", // Controller/View
            dataType: 'json',
            data: {
                thanaid: unitcod
            },
            success: function (data) {
                //$('#loading').addClass('d-none');
                $(".mouzaTable").find("tbody").remove();
                $(".mouzaInfo").removeClass("d-none");
                //  console.log(data);
                var tbody = "<tbody><tr class='mouzaRow'><td>"
                var s = 1;
                var comma = "";
                for (var i = 0; i < data.length; i++) {
                    if (i == data.length - 1)
                        comma = " ।";
                    else
                        comma = ",";

                    tbody += "<span class='btn btn-default pr-0 pl-1' data-toggle='tooltip' title='জে.এল নং -" + data[i]['unitdesc1'] + "' data-placement='center'  > " + englishToBanglaNumber(s++) + ") " + data[i]['unitnam'] + comma + "</span>"
                }

                tbody += "</td></tr></tbody>";

                $(".mouzaname").text(mouzanam + "- মোট " + englishToBanglaNumber(s - 1) + " টি মৌজা অন্তর্ভুক্ত হয়েছে, যা নিম্নরূপ - ");

                //  console.log(tbody)
                $(".mouzaTable").append(tbody);
                window.scrollTo(0, document.body.scrollHeight);

            },
            error: function () {

            }
        });


    return;
}


function submitFrom() {
    $('#cover-spin').removeClass('d-none');
}

$("#getMouzabtn").on("click", function () {
    let casetype = $('#caseType').val();
    let unitcod = $('#psSelectMouza').val();
    let unitnam = $('#psSelectMouza option:selected').text();
    let comcod = $('#zoneSelectMouza').val();

    if (!casetype || !unitcod) {
        const msg = "যথাক্রমে মামলার ধরণ-জোন-জেলা-উপজেলা নির্বাচন করুন";
        showCustomAlertWarning("", msg);
        return;
    }

    $.ajax({
        type: "POST", // HTTP POST Method
        url: "/Case/GetMouzaBasedUpazila", // Controller/View
        dataType: 'json',
        data: {
            comcod: comcod,
            unitcod: unitcod,
            casetype: casetype
        },
        success: function (response) {
            // Assuming `response` is an array of objects
            if (response.length > 0) {
                let validData = response.filter(item =>
                    item.startdate &&
                    (new Date(item.enddate) > new Date() || new Date(item.extenddate) > new Date())
                );

                if (validData.length > 0) {
                    $("#tableHeader")
                        .show()
                        .text(`${unitnam}র  ${casetype} গ্রহণযোগ্য মৌজা সমুহের তালিকা`)
                        .css({ "color": "black", "font-weight": "bold" });
                    populateTable(validData); // Call the function to populate the table
                    $("#mouzaTable").show(); // Show the table
                } else {
                    // If no valid data meets the conditions
                    $("#tableHeader")
                        .show()
                        .text(`বর্তমানে, ${unitnam}র মৌজা সমুহের ${casetype} গ্রহণ করা হচ্ছে না `)
                        .css({ "color": "red", "font-weight": "bold" });
                    $("#mouzaTable").hide();
                }
            } else {
                alert("No data found!");
                $("#tableHeader").hide().text("");
                $("#mouzaTable").hide();
            }
        },
        error: function (error) {
            console.error("Error fetching data:", error);
            alert("Failed to fetch data. Please try again.");
        }
    });
});

function populateTable(data) {
    let tableBody = $("#mouzaTable tbody");
    tableBody.empty();

    data.forEach(function (item) {
        if (item.startdate && (new Date(item.enddate) > new Date() || new Date(item.extenddate) > new Date())) {
            let row = `
                <tr>
                    <td>${item.unitnam || "----"}</td>
                   <td style="font-family: 'NikoshBAN', sans-serif;">${formatDate(item.startdate)}</td>
                    <td style="font-family: 'NikoshBAN', sans-serif;">${formatDate(item.enddate)}</td>
                    <td style="font-family: 'NikoshBAN', sans-serif;">${formatDate(item.extenddate)}</td>
                 </tr>
            `;
            tableBody.append(row);
        }
    });
}

function formatDate(date) {
    if (!date) return "----";

    let d = new Date(date);
    let day = String(d.getDate()).padStart(2, '0');
    let month = String(d.getMonth() + 1).padStart(2, '0');
    let year = d.getFullYear();

    return `${day}-${month}-${year}`;
}


function showCustomAlertWarning(redirectUrl = null, msg) {
    const newmsg = msg;

    // Create the modal overlay
    let modalOverlay = document.createElement('div');
    modalOverlay.id = 'customAlert';
    modalOverlay.style.position = 'fixed';
    modalOverlay.style.top = '0';
    modalOverlay.style.left = '0';
    modalOverlay.style.width = '100%';
    modalOverlay.style.height = '100%';
    modalOverlay.style.zIndex = '11';
    modalOverlay.style.backgroundColor = 'rgba(0, 0, 0, 0.5)';
    modalOverlay.style.display = 'flex';
    modalOverlay.style.justifyContent = 'center';
    modalOverlay.style.alignItems = 'center';

    // Create the modal content
    let modalContent = document.createElement('div');
    modalContent.style.backgroundColor = 'white';
    modalContent.style.padding = '40px';
    modalContent.style.borderRadius = '5px';
    modalContent.style.textAlign = 'center';
    modalContent.style.color = 'green';
    modalContent.style.maxWidth = '380px';
    modalContent.style.boxShadow = '0 4px 15px rgba(0, 0, 0, 0.3)';
    modalContent.style.position = 'relative'; // Ensure relative positioning for the close button

    // Add the close button
    let closeButton = document.createElement('button');
    closeButton.textContent = '✖'; // Unicode for close icon
    closeButton.style.position = 'absolute';
    closeButton.style.top = '10px';
    closeButton.style.right = '10px';
    closeButton.style.backgroundColor = 'black';
    closeButton.style.color = 'white';
    closeButton.style.border = 'none';
    closeButton.style.borderRadius = '50%';
    closeButton.style.width = '25px';
    closeButton.style.height = '25px';
    closeButton.style.cursor = 'pointer';
    closeButton.style.display = 'flex';
    closeButton.style.justifyContent = 'center';
    closeButton.style.alignItems = 'center';
    closeButton.style.boxShadow = '0 2px 5px rgba(0, 0, 0, 0.2)';
    closeButton.style.fontSize = '14px';

    // Close the modal on close button click
    closeButton.onclick = function () {
        document.body.removeChild(modalOverlay);
    };

    modalContent.appendChild(closeButton);

    // Add the message
    let message = document.createElement('p');
    message.textContent = newmsg;
    modalContent.appendChild(message);

    // Add the OK button
    let okButton = document.createElement('button');
    okButton.textContent = 'ঠিক আছে';
    okButton.style.marginTop = '10px';
    okButton.style.padding = '5px 10px';
    okButton.style.border = 'none';
    okButton.style.borderRadius = '3px';
    okButton.style.backgroundColor = '#4f985f';
    okButton.style.color = 'white';
    okButton.style.cursor = 'pointer';

    // Button hover effect
    okButton.onmouseover = function () {
        okButton.style.backgroundColor = '#006a4e';
    };
    okButton.onmouseout = function () {
        okButton.style.backgroundColor = '#09b336';
    };

    // Close the modal on OK button click
    okButton.onclick = function () {
        document.body.removeChild(modalOverlay);
        if (redirectUrl) {
            window.location.href = redirectUrl; // Redirect to the specified URL
        }
    };

    modalContent.appendChild(okButton);
    modalOverlay.appendChild(modalContent);

    // Append the modal to the body
    document.body.appendChild(modalOverlay);
    }
});