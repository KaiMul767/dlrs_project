function getURLParameter(name) {
    name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
    var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
    var results = regex.exec(window.location.href);
    return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
}

$(document).ready(function () {

    var mode = getURLParameter('Mode');
    // Check if 'Mode' is 'success'
    if (mode === 'success') {
        // Show the fieldsets
        $('#allFieldset').show();
        $('#InfoFld').show();
    }

    $(document).ajaxStart(function () {
        $('#prelaod').show();
    });

    $(document).ajaxStop(function () {
        $('#prelaod').hide();
    });

    $('#MamlaFieldset').hide();
    $('#ApplyFieldset').hide();
    $('#FeeFld').hide();
    $('.custom-box').hide();
    $('#PaymentFld').hide();

    var storedData = {};
    let selectedMamlaType = $('#MamlaType').val();

    $('.cicon i').hide();
    $(".navItem").find('.active').removeClass("active");
    //$(".navItem").children('.n4').addClass("active");

    $(document).on("keypress", "input.select2-search__field", function (event) {
        var inputValue = $(this).val();
        var pressedKey = String.fromCharCode(event.which);
        if (/^\d$/.test(pressedKey)) {
            var newValue = replaceNumbers(inputValue + pressedKey);
            $(this).val(newValue);
            $(this).trigger('input');
            event.preventDefault();
        }
    });




    // Division List
    $.ajax({
        type: "POST",
        url: "/Khatian/GetDivisionList",
        dataType: 'json',
        beforeSend: function () {
            $("#prelaod").show();
        },
        complete: function () {
            setTimeout(function () {
                $("#prelaod").hide();
            }, 500);
        },
        success: function (data) {
            console.log(data);
            var toAppend = '';
            for (var i = 0; i < data.length; i++) {
                toAppend += '<option value="' + data[i]['unitcod'] + '">' + data[i]['unitdesc1'] + '</option>';
            }
            $('#divSelect1').append(toAppend);
        },
        error: function () {
            $.notify("Error fetching division list.", {
                globalPosition: "top center",
                className: "danger"
            });
        }
    });

    // Zone Selection Change
    $("#zoneSelect1").on("change", function (event) {
        event.preventDefault();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#districtSelect, #psSelect, #mouzaSelect, #MamlaType, #AplyNo1').empty().append(option);

        var zoneId = $('#zoneSelect1').val();

        // Fetch district list
        $.ajax({
            type: "POST",
            url: "/Khatian/GetDistrictList",
            data: { zoneid1: zoneId },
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
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['unitcod'] + '">' + data[i]['unitdesc1'] + '</option>';
                }
                $('#districtSelect').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching district list.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });

        // Fetch survey list
        $.ajax({
            type: "POST",
            url: "/Khatian/Getsurveylist",
            data: { zoneid1: zoneId },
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
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['rsnum'] + '">' + data[i]['rsname'] + '</option>';
                }
                $('#jorip1').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching survey list.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    // Division Selection Change
    $("#divSelect1").on("change", function (event) {
        event.preventDefault();
        let divid = $(this).val();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#districtSelect, #jorip1, #psSelect, #mouzaSelect, #MamlaType, #AplyNo1').empty().append(option);

        // Fetch district list based on division
        $.ajax({
            type: "POST",
            url: "/Khatian/GetDistrictListDivisionWise",
            data: { divid: divid },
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
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option data-comcod="' + data[i]['comcod'] + '" value="' + data[i]['unitcod'] + '">' + data[i]['unitdesc1'] + '</option>';
                }
                $('#districtSelect').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching district list by division.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    // District Selection Change
    $("#districtSelect").on("change", function (event) {
        event.preventDefault();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        let comcod = $(this).children("option:selected").attr("data-comcod");
        $('#jorip1, #psSelect, #mouzaSelect, #MamlaType, #AplyNo1').empty().append(option);

        var districtId = $('#districtSelect').val();

        // Fetch survey list based on district
        $.ajax({
            type: "POST",
            url: "/Khatian/GetSurveyListDistrictWise",
            data: { districtid: districtId, comcod: comcod },
            dataType: 'json',
            beforeSend: function () {
                $("#prelaod").show();
            },
            complete: function () {
                $("#prelaod").hide();
            },
            success: function (data) {
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['rsnum'] + '">' + data[i]['rsname'] + '</option>';
                }
                $('#jorip1').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching survey list by district.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    // Jorip Selection Change
    $("#jorip1").on("change", function (event) {
        event.preventDefault();
        let joripid = $(this).val();
        let districtid = $("#districtSelect").val();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#psSelect, #mouzaSelect, #MamlaType, #AplyNo1').empty().append(option);

        // Fetch thana list
        $.ajax({
            type: "POST",
            url: "/Khatian/GetThanaListBySurvey",
            data: { rsno1: joripid, districtid: districtid },
            dataType: 'json',
            beforeSend: function () {
                $("#prelaod").show();
            },
            complete: function () {
                $("#prelaod").hide();
            },
            success: function (data) {
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['upzcod'] + '">' + replaceNumbers(data[i]['upzcod'].substring(4, 6)) + " - " + data[i]['upazila'] + '</option>';
                }
                $('#psSelect').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching thana list.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    // PS Selection Change
    $("#psSelect").on("change", function (event) {
        event.preventDefault();
        let joripid = $("#jorip1").val();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#mouzaSelect, #MamlaType, #AplyNo1').empty().append(option);

        var thanaId = $('#psSelect').val();

        // Fetch mouza list
        $.ajax({
            type: "POST",
            url: "/Khatian/GetMouzaListBySurvey",
            data: { rsno1: joripid, thanaid: thanaId },
            dataType: 'json',
            beforeSend: function () {
                $("#prelaod").show();
            },
            complete: function () {
                $("#prelaod").hide();
            },
            success: function (data) {
                var toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option value="' + data[i]['unitcod'] + '">' + replaceNumbers(data[i]['unitcod'].substring(6, 9)) + " - " + data[i]['unitnam'] + '</option>';
                }
                $('#mouzaSelect').append(toAppend);
            },
            error: function () {
                $.notify("Error fetching mouza list.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    // Mouza Selection Change
    $("#mouzaSelect").on("change", function (event) {
        event.preventDefault();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#MamlaType').empty().append(option);
        $('#AplyNo1').empty().append(option);

        var mamlaTypeOptions = `
       <option value="" disabled selected>নির্বাচন করুণ</option>
       <option value="আপত্তি">আপত্তি মামলা</option>
       <option value="আপিল">আপিল মামলা</option>
       `;
        $('#MamlaType').html(mamlaTypeOptions);
    });

    let dataCache = {};

    //$("#MamlaType").on("change", function (event) {
    //    event.preventDefault();
    //    let selectedMamlaType = $("#MamlaType").val();
    //    let joripid = $("#jorip1").val();
    //    let mouzaId = $('#mouzaSelect').val();
    //    let comcod = $("#districtSelect").children("option:selected").attr("data-comcod");
    //    updateTableHeaders(selectedMamlaType);

    //    $.ajax({
    //        type: "POST",
    //        url: "/Case/GetApplListWithOutuserId",
    //        data: {
    //            rsnum: joripid,
    //            unitcod: mouzaId,
    //            comcod: comcod
    //        },
    //        dataType: 'json',
    //        beforeSend: function () {
    //            $("#prelaod").show();
    //        },
    //        complete: function () {
    //            $("#prelaod").hide();
    //        },
    //        success: function (data) {
    //            // Removed dataCache assignment
    //            populateAplyNoDropdown(data, selectedMamlaType);
    //        },
    //        error: function () {
    //            $.notify("Data loading failed.", {
    //                globalPosition: "top center",
    //                className: "danger"
    //            });
    //        }
    //    });
    //});

    $("#MamlaType").on("change", function (event) {
        event.preventDefault();
        let selectedMamlaType = $("#MamlaType").val();
        let joripid = $("#jorip1").val();
        let mouzaId = $('#mouzaSelect').val();
        let comcod = $("#districtSelect").children("option:selected").attr("data-comcod");
        let mamlaType = $("#MamlaType").val();
        console.log(mamlaType);
        updateTableHeaders(selectedMamlaType);

        $.ajax({
            type: "POST",
            url: "/Case/GetApplListWithOutuserId",
            data: {
                rsnum: joripid,
                unitcod: mouzaId,
                comcod: comcod,
                mamlaType: mamlaType
            },
            dataType: 'json',
            beforeSend: function () {
                $("#prelaod").show();
            },
            complete: function () {
                $("#prelaod").hide();
            },
            success: function (data) {
                dataCache[mouzaId] = data;
                populateAplyNoDropdown(data, selectedMamlaType);
            },
            error: function () {
                $.notify("Data loading failed.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

    function updateTableHeaders(selectedMamlaType) {
        let mamlaTypeText = selectedMamlaType === "আপত্তি" ? "আপত্তিকারী" : "আপিলকারী";
        let tableHeaders = `
               <th>${mamlaTypeText} এর নাম</th>
                <th>বিবাদীর নাম</th>
                <th>শীট নং</th>
                <th>দাগ নং</th>
                <th>খতিয়ান নম্বর</th>
                <th>${mamlaTypeText} মামলা নং</th>
                <th>${mamlaTypeText} অফিসারের নাম</th>
           `;

        $('#dynamicTableBody').closest('table').find('thead').html(`
               <tr>${tableHeaders}</tr>
           `);
    }

    function populateAplyNoDropdown(data, selectedMamlaType) {
        let option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#AplyNo1').html(option);

        if (data.length > 0) {
            let toAppend = '';
            data.forEach(function (item) {
                if (selectedMamlaType === "আপত্তি" && item.lscapplid.startsWith("OBJ")) {
                    let formattedId = item.lscapplid.slice(-9);
                    toAppend += '<option value="' + item.lscapplid.slice(-9) + '">' + formattedId + '</option>';
                } else if (selectedMamlaType === "আপিল" && item.lscapplid.startsWith("APL")) {
                    let formattedId = item.lscapplid.slice(-9);
                    toAppend += '<option value="' + item.lscapplid.slice(-9) + '">' + formattedId + '</option>';
                }
            });
            $('#AplyNo1').append(toAppend);
        }
    }


    $('#next-step-btn').click(function () {

        let mouza = $('#mouzaSelect option:selected').text();
        let dist = $('#districtSelect option:selected').text();
        let thana = $('#psSelect option:selected').text();
        let sheetno = $('#shetNumSelect option:selected').text();
        let dagno = $('#DagNumSelect option:selected').text();

        var apply00 = {
            lscapplid: 'NEW',
            rsnum: $('#jorip1 option:selected').val() || "",
            unitcod: $('#mouzaSelect option:selected').val() || "",
            rsname: $('#jorip1 option:selected').text() || "",
            khtnum: $('#bdsDpKhatian').val() || "",
            shetnum: $('#shetNumSelect').val() || "",
            pltnum: $('#DagNumSelect').val() || "",
            spltnum: $('#spltblk').val() || "",
            survarea: $('#txtSurveyLandArea').val() || "",
            desirarea: $('#txtDesiredLandArea').val() || "",
            claimarea: $('#txtClaimedLandArea').val() || "",
            ownrsurc: $('#cmbOwnerSource option:selected').val() || "",
            ownrdref: $('#OwnerInfoDtl').val() || $('#ClaimLandDtl').val() || $('#OthersInputDtl').val() || "",
            causeref: $('#txtCauoseOfCase').val() || "",
        };

        var apply01 = [];

        let reptsl01 = 1;
        $('#dynamicTableBody tr').each(function () {
            var row = $(this);
            var rowData = {
                sidetype: 'আপত্তিকারী',
                reptsl: reptsl01++,
                khtnum: row.find('td:eq(0)').text() || "",
                prsname: row.find('td:eq(1)').text() || "",
                prsfather: getInputOrText(row.find('td:eq(2)')),
                prsmother: getInputOrText(row.find('td:eq(3)')),
                prsspouse: getInputOrText(row.find('td:eq(4)')),
                ownershare: row.find('td:eq(5)').text() || "",
                tpltarea: row.find('td:eq(6)').text() || "",
                khtshare: row.find('td:eq(7)').text() || "",
                sharedplt: row.find('td:eq(8)').text() || "",
                srvland: row.find('td:eq(9)').text() || "",
                prsphone: getInputOrText(row.find('td:eq(10)')),
                email: getInputOrText(row.find('td:eq(11)')),
                prsnidnum: row.find('td:eq(12)').text() || "",
                prsbirth: row.find('td:eq(13)').text() || "",
                prsaddress: getInputOrText(row.find('td:eq(14)')),
                sydtyp: row.find('td:eq(15)').text() || ""
            };
            apply01.push(rowData);
        });

        let reptsl02 = 1;
        $('#dynamicTableBody01 tr').each(function () {
            var row = $(this);
            var rowData = {
                sidetype: 'আপত্তি প্রতিপক্ষ',
                reptsl: reptsl02++,
                khtnum: row.find('td:eq(0)').text() || "",
                prsname: row.find('td:eq(1)').text() || "",
                prsfather: getInputOrText(row.find('td:eq(2)')),
                prsmother: getInputOrText(row.find('td:eq(3)')),
                prsspouse: getInputOrText(row.find('td:eq(4)')),
                ownershare: row.find('td:eq(5)').text() || "",
                tpltarea: row.find('td:eq(6)').text() || "",
                khtshare: row.find('td:eq(7)').text() || "",
                sharedplt: row.find('td:eq(8)').text() || "",
                srvland: row.find('td:eq(9)').text() || "",
                prsphone: getInputOrText(row.find('td:eq(10)')),
                email: getInputOrText(row.find('td:eq(11)')),
                prsnidnum: row.find('td:eq(12)').text() || "",
                prsbirth: row.find('td:eq(13)').text() || "",
                prsaddress: getInputOrText(row.find('td:eq(14)')),
                sydtyp: row.find('td:eq(15)').text() || ""
            };
            apply01.push(rowData);
        });

        $.ajax({
            url: '@Url.Action("SaveCaseData", "Case")',
            type: 'POST',
            data: JSON.stringify({
                apply00: apply00,
                apply01: apply01,
                additionalData: {
                    mouza: mouza,
                    dist: dist,
                    thana: thana,
                    sheetno: sheetno,
                    dagno: dagno

                }
            }),
            contentType: 'application/json',
            success: function (response) {
                if (response.success) {
                    localStorage.setItem('selectedMouza', mouza);
                    localStorage.setItem('selectedDist', dist);
                    localStorage.setItem('selectedThana', thana);
                    window.location.href = '@Url.Action("CasePreview", "Case")';
                } else {
                    alert('Error saving data');
                }
            },
            error: function () {
                alert('An error occurred while processing your request.');
            }
        });
    });


    $("#add_first_step_re").click(function () {

        $("#apply_section").hide();
        $('#divSelect1').prop("disabled", false);
        $('#districtSelect').prop("disabled", false);
        $('#jorip1').prop("disabled", false);
        $('#psSelect').prop("disabled", false);
        $('#mouzaSelect').prop("disabled", false);
        $('#MamlaType').prop("disabled", false);
        $('#AplyNo1').prop("disabled", false);
        $("#add_first_step_re").addClass("d-none");
        $("#add_first_step").removeClass("d-none");

        $('#MamlaFieldset').hide();
        $('#ApplyFieldset').hide();
        $('#FeeFld').hide();
        $('.custom-box').hide();
        $('#submit-btn1').hide();
        $('#PaymentFld').hide();


        clearFields();
    });

    // Handle click on 'add_first_step'
    $("#add_first_step").on("click", function () {
        let joripid = $('#jorip1 option:selected').text();
        let mouza = $('#mouzaSelect option:selected').text();
        let unitcod = $('#mouzaSelect option:selected').val();
        let dist = $('#districtSelect option:selected').text();
        let dagno = $('#DagNumSelect option:selected').text();
        let thana = $('#psSelect option:selected').text();
        let sheetno = $('#shetNumSelect option:selected').text();
        let applyID = $('#AplyNo1').val() || ""; // Ensure trimming of whitespace

        if (!applyID || applyID === "") {
            const msg = "যথাক্রমে বিভাগ-জেলা-জরিপ-থানা-মৌজা-মামলার ধরণ এবং আবেদন নম্বর নির্বাচন করুন";
            showCustomAlertWarning("", msg);
            return;
        }
        sessionStorage.setItem("joripid", joripid);
        sessionStorage.setItem("mouza", mouza);
        sessionStorage.setItem("unitcod", unitcod);
        sessionStorage.setItem("district", dist);
        sessionStorage.setItem("dagno", dagno);
        sessionStorage.setItem("thana", thana);
        sessionStorage.setItem("sheetno", sheetno);
        sessionStorage.setItem("applyID", applyID);

        $('#MamlaFieldset').show();
        $('#ApplyFieldset').show();
        $('#FeeFld').show();
        $('.custom-box').show();
        $("#apply_section").show();
        $('#divSelect1').prop("disabled", true);
        $('#districtSelect').prop("disabled", true);
        $('#jorip1').prop("disabled", true);
        $('#psSelect').prop("disabled", true);
        $('#mouzaSelect').prop("disabled", true);
        $('#MamlaType').prop("disabled", true);
        $('#AplyNo1').prop("disabled", true);
        $("#add_first_step_re").removeClass("d-none");
        $("#add_first_step").addClass("d-none");
        $("#show_app_list_dv").removeClass("d-none");
        $('#submit-btn1').show();
        $('#PaymentFld').show();


        bindTableData();
        $('#allFieldset').show();
    });

    function bindTableData() {
        $("#prelaod").show(); // Show loader

        let selectedMamlaType = $('#MamlaType').val();
        let selectedApplid1 = $("#AplyNo1").val();
        let mouzaId = $('#mouzaSelect').val();

        if (dataCache.hasOwnProperty(mouzaId) && dataCache[mouzaId] && selectedApplid1) {
            let matchedData = dataCache[mouzaId].find(item => item.lscapplid.slice(-9) === selectedApplid1);

            if (matchedData) {
                let formattedId = matchedData.lscapplid;
                let OwnerSrc = matchedData.ownrsurc;
                let OwnerRef = matchedData.ownrdref;
                let Khtnum = matchedData.khtnum;
                let newRow = `
                   <tr>
                       <td>${matchedData.prsname1a}</td>
                       <td>${matchedData.prsname2o}</td>
                       <td>${matchedData.shetnum}</td>
                       <td>${matchedData.pltnum}</td>
                       <td>${Khtnum}</td>
                       <td>${formattedId}</td>
                       <td></td>
                       <td class="d-none">${OwnerSrc}</td>
                       <td class="d-none">${OwnerRef}</td>
                   </tr>
               `;

                $('#dynamicTableBody').append(newRow);
            } else {
                $.notify("No matching data found.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        } else {
            console.log("Please select all required fields or data not available.");
        }

        $("#prelaod").hide(); // Hide loader
    }

    function clearFields() {
        $('#ApplyName').val('');
        $('#FatherOrHusbandName').val('');
        $('#DistrictOrCity').val('');
        $('#Upazila').val('');
        $('#UnionOrMunicipality').val('');
        $('#PostOfficeAndCode').val('');
        $('#Address').val('');
        $('#MobileNumber').val('');
        $('#EmailID').val('');
        $('#process-fee-1').val('');
        $('#dynamicTableBody').empty();
    }

    $('label.text-danger').hide();

    // NID validation
    $('#NidNo').on('input', function () {
        var nid = $(this).val().replace(/\D/g, '');
        $(this).val(nid);

        if (nid.length === 0) {
            $(this).removeClass('is-valid is-invalid');
            $('#nid_no-error').hide();
        } else if (nid.length === 10 || nid.length === 13 || nid.length === 17) {
            $(this).removeClass('is-invalid').addClass('is-valid');
            $('#nid_no-error').hide();
        } else {
            $(this).removeClass('is-valid').addClass('is-invalid');
            $('#nid_no-error').text('অনুগ্রহ করে 10, 13, অথবা 17 সংখ্যার NID নম্বর দিন।').show();
        }
    });

    // Mobile number validation
    $('#MobileNumber').on('input', function () {
        var mobile = $(this).val().replace(/\D/g, '');
        $(this).val(mobile);

        if (mobile.length === 0) {
            $(this).removeClass('is-valid is-invalid');
            $('#MobileNumber-error').hide();
        } else if (/^01[3-9]\d{8}$/.test(mobile)) {
            $(this).removeClass('is-invalid').addClass('is-valid');
            $('#MobileNumber-error').hide();
        } else {
            $(this).removeClass('is-valid').addClass('is-invalid');
            $('#MobileNumber-error').text('অনুগ্রহ করে সঠিক মোবাইল নম্বর দিন।').show();
        }
    });

    $('.payment-method').click(function () {
        $('.payment-method').removeClass('selected');
        $(this).addClass('selected');
    });


    $('#PaymentBtn').click(function (e) {
        e.preventDefault();
        let lscapplid = $('#dynamicTableBody tr:first td:eq(5)').text();
        $('#cover-spin').css('display', 'block');

        let joripid = $("#jorip1").val();
        let mouzaId = $('#mouzaSelect').val();
        let district = $("#districtSelect").children("option:selected").attr("data-comcod");
        let CurDag = $('#dynamicTableBody tr:first td:eq(3)').text();
        let khtnum = $('#dynamicTableBody tr:first td:eq(4)').text();
        var skhtnum = $("#hiddenSkhtnum").val();
        var spltnum = $("#hiddenSpltnum").val();

        var nid = $("#NidNo").val().trim();
        var dob = $("#BirthDate").val().trim();
        var applyName = $("#ApplyName").val().trim();
        var mobile = $("#MobileNumber").val().trim();
        var email = $("#EmailID").val().trim();
        var address = $("#Address").val().trim();

        sessionStorage.setItem("applyName", applyName);
        sessionStorage.setItem("mobile", mobile);
        sessionStorage.setItem("nid", nid);

        if (!nid || !dob || !applyName || !mobile || !address) {
            const msg = "অনুগ্রহ করে আবেদনকারীর সম্পূর্ণ তথ্য প্রদান করুন";
            showCustomAlertWarning("", msg);

            if (!nid) { $("#NidNo").css("border-color", "red"); } else { $("#NidNo").css("border-color", ""); }
            if (!dob) { $("#dobgroup input").css("border-color", "red"); } else { $("#dobgroup input").css("border-color", ""); }
            if (!applyName) { $("#ApplyName").css("border-color", "red"); } else { $("#ApplyName").css("border-color", ""); }
            if (!mobile) { $("#MobileNumber").css("border-color", "red"); } else { $("#MobileNumber").css("border-color", ""); }
            // if (!email) { $("#EmailID").css("border-color", "red"); } else { $("#EmailID").css("border-color", ""); }
            if (!address) { $("#Address").css("border-color", "red"); } else { $("#Address").css("border-color", ""); }
            return;
        }

        let requestData = {
            rsnum: joripid,
            comcod: district,
            unitcod: mouzaId,
            CurDag: CurDag,
            khtnum: khtnum
        };

        // First AJAX call to /Khatian/GetKhatianDataListcase
        $.ajax({
            type: "POST",
            url: "/Khatian/GetKhatianDataListcase",
            data: JSON.stringify(requestData),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                var dlist1 = data['RptKhtSearch01b'];
                var dlist3 = data['RptKhtSearch01c'];

                dlist1.forEach(function (item) {

                    let match = dlist3.find(function (d3) {
                        return d3.khtnum === item.khtnum &&
                            d3.unitcod === requestData.unitcod &&
                            d3.comcod === requestData.comcod;
                    });

                    let calculatedValue = match ? (match.kpltarea / 1) * item.ownrarea : '';

                    let skhtnum = match ? match.skhtnum : '';
                    let spltnum = match ? match.spltnum : '';

                    $("#hiddenSkhtnum").val(match ? match.skhtnum : '');
                    $("#hiddenSpltnum").val(match ? match.spltnum : '');

                    console.log("skhtnum: " + skhtnum);
                    console.log("spltnum: " + spltnum);


                });



                // First AJAX success, proceed to the second AJAX call
                $('#cover-spin').css('display', 'none');

                let amount = $('#process-fee-1').val();
                let mouza = $('#mouzaSelect option:selected').text();
                let jela = $('#districtSelect option:selected').text();
                let thana = $('#psSelect option:selected').text();
                let sheetno = $('#dynamicTableBody tr:first td:eq(2)').text();
                let dagno = $('#dynamicTableBody tr:first td:eq(3)').text();
                let lscapplid = $('#dynamicTableBody tr:first td:eq(5)').text();
                var ownr = '';
                var skhtnum = $("#hiddenSkhtnum").val();
                var spltnum = $("#hiddenSpltnum").val();

                localStorage.setItem('storedData', JSON.stringify({
                    mouza: mouza,
                    jela: jela,
                    thana: thana,
                    sheetno: sheetno,
                    dagno: dagno,
                    lscapplid: lscapplid,
                    ownr: ownr,
                    skhtnum: skhtnum,
                    spltnum: spltnum
                }));

                var loadingDiv = $('<div/>', {
                    id: 'paymentLoading',
                    style: 'position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); ' +
                        'background: white; padding: 20px; border-radius: 5px; box-shadow: 0 0 10px rgba(0,0,0,0.1); z-index: 9999;'
                }).text('পেমেন্ট গেটওয়েতে প্রবেশ করা হচ্ছে... অনুগ্রহ করে অপেক্ষা করুন।').appendTo('body');


                $.ajax({
                    url: '@Url.Action("InitiatePayment", "Case")',
                    type: 'POST',
                    data: {
                        amount: amount,
                        skhtnum: skhtnum,
                        spltnum: spltnum,
                        lscapplid: lscapplid,
                        nid: nid,
                        applyName: applyName,
                        mobile: mobile,
                        email: email
                    },
                    success: function (result) {
                        if (result.success) {
                            var $form = $('<form>', {
                                action: result.redirectUrl,
                                method: 'GET',
                                style: 'display: none;'
                            });

                            if (result.token) {
                                $form.append($('<input>', {
                                    type: 'hidden',
                                    name: 'token',
                                    value: result.token
                                }));
                            }

                            $('body').append($form);

                            setTimeout(function () {
                                $('#paymentLoading').remove();
                                $form.submit();
                            }, 1000);

                            $('#allFieldset').show();
                        } else {
                            $('#paymentLoading').remove();
                            alert(result.message || 'পেমেন্ট প্রক্রিয়াকরণে সমস্যা হয়েছে।');
                        }
                    },
                    error: function () {
                        $('#paymentLoading').remove();
                        alert('পেমেন্ট প্রক্রিয়াকরণে সমস্যা হয়েছে। অনুগ্রহ করে আবার চেষ্টা করুন।');
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                alert("An error occurred while fetching data.");
                $('#cover-spin').css('display', 'none');
            }
        });
    });


    $("#ReportBtn").click(function () {
        let mouza = $('#mouzaSelect option:selected').text();
        let dist = $('#districtSelect option:selected').text();
        let thana = $('#psSelect option:selected').text();
        let mamlaNo = mamlaEditId;

        let ownrs = $("#cmbOwnerSource").val().trim();
        let ownref = "";
        if (ownrs == "01WARISH") {
            ownref = $("#OwnerInfoDtl").val().trim();
        } else
            if (ownrs == "02PURCHASED") {
                ownref = $("#ClaimLandDtl").val().trim();
            } else
                if (ownrs == "09OTHERSOURCE") {
                    ownref = $("#OthersInputDtl").val().trim();
                } else { ownref = ""; }

        console.log(mouza);
        console.log(dist);
        console.log(thana);
        window.open("/Case/GenerateReportAsync?mouza=" + (mouza) + "&jela=" + (dist) + "&thana=" + (thana) + "&lscapplid1=" + (mamlaNo) + "&ownr=" + (ownrs + '$' + ownref), '_blank');
    });

    $('#AgainPayBtn').hide();
    const paymentStatus = '@paymentStatus';
    const transactionId = '@transactionId';
    const lscapplid = '@lscapplid';

    localStorage.setItem('transactionId', transactionId);


    if (paymentStatus === 'success') {
        $('#MainFeild').hide();
        $('#InfoFld').show();
        $('#FeeFld').hide();
        $('#paymentStatusMessage').html(
            `আপনার ট্রানজেকশন নম্বর: &nbsp ${transactionId}<br>পেমেন্ট সফল হয়েছে।`
        );
        $('#CaseFormRptBtn').show();
        $('#NoticeRptBtn').show();
        $('#SunaniRptBtn').show();
        $('#PaymentRecptRptBtn').show();
        $('#CasePrintBtn').show();
    } else if (paymentStatus === 'failure' || paymentStatus === 'cancel') {
        $('#InfoFld').show();
        $('#FeeFld').hide();
        $('#paymentStatusMessage').text('@errorMessage');
        $('#AgainPayBtn').show();
    } else {
        $('#InfoFld').hide();
        $('#FeeFld').show();
    }

    var finalEnlishToBanglaNumber = { '০': '0', '১': '1', '২': '2', '৩': '3', '৪': '4', '৫': '5', '৬': '6', '৭': '7', '৮': '8', '৯': '9' };
    var finalBanglaToEnglishNumber = { '0': '০', '1': '১', '2': '২', '3': '৩', '4': '৪', '5': '৫', '6': '৬', '7': '৭', '8': '৮', '9': '৯' };

    function replaceNumbers(input) {
        var output = [];
        for (var i = 0; i < input.length; ++i) {
            if (finalBanglaToEnglishNumber.hasOwnProperty(input[i])) {
                output.push(finalBanglaToEnglishNumber[input[i]]);

            } else {
                //  output.push(finalEnlishToBanglaNumber[input[i]]);
                output.push(input[i]);
            }
        }
        return output.join('');
    }
    String.prototype.getDigitBanglaFromEnglish = function () {
        var retStr = this;
        for (var x in finalEnlishToBanglaNumber) {
            retStr = retStr.replace(new RegExp(x, 'g'), finalEnlishToBanglaNumber[x]);
        }
        return retStr;
    };


    $(".c-header").on("click", function () {
        $(".form-registration1").show();
    })

    $('#cover-spin').css('display', 'none');




    function engToBan(num) {

        const numToSeparate = num.toString();
        const arrayOfDigits = Array.from(String(numToSeparate), String);
        var banNumOutput = "";

        var bnNum = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
        for (var i = 0; i < arrayOfDigits.length; i++) {

            var b1 = i;

            for (var j = 0; j < 9; j++) {

                if (arrayOfDigits[i] == j) {
                    b1 = bnNum[j];
                    break;
                }
            }
            banNumOutput += b1.toString();
        }
        return banNumOutput;

    }
    function engToBengali(text) {
        // Ensure text is a string
        text = String(text);

        const bengaliDigits = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
        return text.split('').map(char => {
            const digit = parseInt(char, 10);
            return isNaN(digit) ? char : bengaliDigits[digit];
        }).join('');
    }




    $("#show_search_sect").click(function () {
        $("#danger-alert").css("display", "none");
        $(".OutputResult").css("display", "none");
        $("#hideelement").addClass("d-none");
        $("#search002").addClass("d-none");

    });

    $('.select2').select2({
        placeholder: "নির্বাচন করুণ",
        width: '100%'
    });
})


function makeArrayUnique(arr, property) {
    let uniqueMap = new Map();

    for (const item of arr) {
        const key = item[property];
        if (!uniqueMap.has(key)) {
            uniqueMap.set(key, item);
        }
    }


    let uniqueArray = Array.from(uniqueMap.values());

    return uniqueArray;
}

var finalEnlishToBanglaNumber = { '০': '0', '১': '1', '২': '2', '৩': '3', '৪': '4', '৫': '5', '৬': '6', '৭': '7', '৮': '8', '৯': '9', '.': '.' };
var finalBanglaToEnglishNumber = { '0': '০', '1': '১', '2': '২', '3': '৩', '4': '৪', '5': '৫', '6': '৬', '7': '৭', '8': '৮', '9': '৯', '.': '.' };

function replaceNumbers(input) {
    var output = [];

    for (var i = 0; i < input.length; ++i) {
        if (finalBanglaToEnglishNumber.hasOwnProperty(input[i])) {
            output.push(finalBanglaToEnglishNumber[input[i]]);

        } else {
            output.push(finalEnlishToBanglaNumber[input[i]]);
            output.push(input[i]);
        }
    }

    return output.join('');
}



const mode = '@ViewBag.Mode';
const token = '@ViewBag.Token';
const paymentStatus = '@ViewBag.PaymentStatus';
const transactionId = '@ViewBag.TransactionId';
const errorMessage = '@ViewBag.ErrorMessage';
const lscapplid = '@ViewBag.LSCApplID';

$('#InfoFld').hide();
$('#MainFeild').hide();
$('#MamlaFieldset').hide();
$('#ApplyFieldset').hide();
$('#FeeFld').hide();
$('.custom-box').hide();
$('#PaymentFld').hide();

$('#PaymentRecptRptBtn, #CaseFormRptBtn, #SunaniRptBtn, #AgainPayBtn, #BackMainBtn').hide();

if (mode) {
    if (paymentStatus === 'success') {
        $('#InfoFld').show();
        $('#paymentStatusMessage').html(
            `ট্রানজেকশন নম্বর: ${transactionId}<br>` +
            (lscapplid ? `আপনার মামলার নম্বর: ${lscapplid}<br>` : '') +
            `পেমেন্ট সফল হয়েছে।`
        );

        $('#PaymentRecptRptBtn, #CaseFormRptBtn, #SunaniRptBtn, #BackMainBtn').show();

        localStorage.setItem('transactionId', transactionId);
        if (lscapplid) {
            localStorage.setItem('lscapplid', lscapplid);
        }
    }
    else if (paymentStatus === 'failure' || paymentStatus === 'cancel') {
        $('#InfoFld').show();
        $('#paymentStatusMessage').text(errorMessage || 'পেমেন্ট প্রক্রিয়াকরণে সমস্যা হয়েছে।');
        $('#AgainPayBtn, #BackMainBtn').show();
    }
} else {
    $('#MainFeild').show();
    $('#MamlaFieldset').show();
    $('#ApplyFieldset').show();
    $('#FeeFld').show();
    $('.custom-box').show();
    $('#PaymentFld').show();
}

$('#BackMainBtn').click(function () {
    window.location.href = '@Url.Action("DuplicateApplication", "Case")';
});

$("#CaseFormRptBtn").on("click", function () {
    let storedData = JSON.parse(localStorage.getItem('storedData'));
    let skhtnum = localStorage.getItem('skhtnum');
    let spltnum = localStorage.getItem('spltnum');

    if (storedData && storedData.mouza && storedData.jela && storedData.thana && storedData.sheetno && storedData.dagno && storedData.lscapplid && skhtnum && spltnum) {
        let mouza = storedData.mouza;
        let jela = storedData.jela;
        let thana = storedData.thana;
        let sheetno = storedData.sheetno;
        let dagno = storedData.dagno;
        let lscapplid = storedData.lscapplid;
        let ownr = storedData.ownr;

        var url = '/Case/GenerateReportAsync?' +
            'mouza=' + encodeURIComponent(mouza) +
            '&jela=' + encodeURIComponent(jela) +
            '&thana=' + encodeURIComponent(thana) +
            '&sheetno=' + encodeURIComponent(sheetno) +
            '&dagno=' + encodeURIComponent(dagno) +
            '&lscapplid1=' + encodeURIComponent(lscapplid) +
            '&ownr=' + encodeURIComponent(ownr) +
            '&skhtnum=' + encodeURIComponent(skhtnum) +
            '&spltnum=' + encodeURIComponent(spltnum);

        console.log('URL:', url);
        window.open(url, '_blank');
    } else {
        alert('Data not available. Please click the Payment button first.');
    }
});


$("#SunaniRptBtn").on("click", function () {
    let storedData = JSON.parse(localStorage.getItem('storedData'));

    if (storedData && storedData.mouza && storedData.jela && storedData.thana && storedData.sheetno && storedData.dagno && storedData.lscapplid) {
        let mouza = storedData.mouza;
        let jela = storedData.jela;
        let thana = storedData.thana;
        let sheetno = storedData.sheetno;
        let dagno = storedData.dagno;
        let lscapplid = storedData.lscapplid;
        let ownr = storedData.ownr;

        var url = '/Case/GenerateHearRptAsyn?' +
            'mouza=' + encodeURIComponent(mouza) +
            '&sheetno=' + encodeURIComponent(sheetno) +
            '&lscapplid1=' + encodeURIComponent(lscapplid);

        console.log('URL:', url);

        fetch(url)
            .then(response => response.text())
            .then(data => {
                if (data.startsWith("Error: JsonDs1a is null")) {
                    alert("আদেশের নকল পাওয়া যায়নি");
                } else {
                    window.open(url, '_blank');
                }
            })
            .catch(error => {
                console.error('Error:', error);
                alert("An error occurred while generating the report. Please try again later.");
            });
    } else {
        alert('Data not available. Please click the Payment button first.');
    }
});

$("#PaymentRecptRptBtn").on("click", function () {

    let joripid = sessionStorage.getItem("joripid") || "";
    let mouza = sessionStorage.getItem("mouza") || "";
    let unitcod = sessionStorage.getItem("unitcod") || "";
    let dist = sessionStorage.getItem("district") || "";
    let dagno = sessionStorage.getItem("dagno") || "";
    let thana = sessionStorage.getItem("thana") || "";
    let sheetno = sessionStorage.getItem("sheetno") || "";
    let applyID = sessionStorage.getItem("applyID") || "";
    let name = sessionStorage.getItem("applyName") || "";
    let mobile = sessionStorage.getItem("mobile") || "";
    let nid = sessionStorage.getItem("nid") || "";

    let requestData = {
        transactionId: localStorage.getItem('transactionId'),
        lscapplid: localStorage.getItem('lscapplid'),
        totalBalance: localStorage.getItem('totalBalance'),



        joripid: joripid || '',
        mouza: mouza || '',
        dist: dist || '',
        dagno: dagno || '',
        thana: thana || '',
        sheetno: sheetno || '',
        name: name || '',
        mobile: mobile || '',
        nid: nid || '',
        unitcod: unitcod || ''
    };

    $.ajax({
        url: '/Case/GeneratePaymentRecptRptDup',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ requestData: [requestData] }),
        xhrFields: {
            responseType: 'blob'
        },
        success: function (data) {
            var blob = new Blob([data], { type: 'application/pdf' });
            var url = window.URL.createObjectURL(blob);
            window.open(url, '_blank');
        },
        error: function (xhr, status, error) {
            console.error("Error generating report:", error);
            alert("An error occurred while generating the report. Please try again.");
        }
    });

});

flatpickr("#BirthDate", {
    dateFormat: "d-m-Y",
    locale: "bn",
    altInput: true,
    altFormat: "d-m-Y",
    allowInput: true
});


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