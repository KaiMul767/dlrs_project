$(document).ready(function () { // Register New Case

    $('.cicon i').hide();
    $(".navItem").find('.active').removeClass("active");
    $(".navItem").children('.n4').addClass("active");




    $(document).on("keypress", "input.select2-search__field", function (event) {
        // Get the current value of the input field
        var inputValue = $(this).val();

        // Get the pressed key
        var pressedKey = String.fromCharCode(event.which);

        // If the pressed key is a digit, replace it with the Bangla digit
        if (/^\d$/.test(pressedKey)) {
            // Replace English numbers with Bangla numbers
            var newValue = replaceNumbers(inputValue + pressedKey);

            // Set the new value in the input field
            $(this).val(newValue);

            // Trigger the input event to update Select2 options
            $(this).trigger('input');

            // Prevent the default action of the keypress event
            event.preventDefault();
        }
    });

    $.ajax(
        {
            type: "POST", //HTTP POST Method
            url: "/Khatian/GetDivisionList", // Controller/View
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
                console.log(data);
                var toAppend = '';

                for (var i = 0; i < data.length; i++) {
                    toAppend += '<option  value="' + data[i]['unitcod'] + '">' + data[i]['unitdesc1'] + '</option>';
                }

                $('#divSelect1').append(toAppend);
            },
            error: function () {



            }
        });
 

    $("#zoneSelect1").on("change", function (event) {
        event.preventDefault();
        var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#districtSelect').empty();
        $('#psSelect').empty();
        $('#psSelect').append(option);

        $('#mouzaSelect').empty();
        $('#mouzaSelect').append(option);
        var zoneId = $('#zoneSelect1').val();
        $.ajax(
            {
                type: "POST", //HTTP POST Method
                url: "/Khatian/GetDistrictList", // Controller/View
                data: { //Passing data
                    zoneid1: zoneId, //Reading district values using Jquery
                },
                dataType: 'json',
                success: function (data) {

                    //  alert(data);

                    $('#districtSelect').empty();
                    var toAppend = '';
                    toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                    //if(typeof data === 'object'){
                    for (var i = 0; i < data.length; i++) {
                        toAppend += '<option value="' + data[i]['unitcod'] + '">' + data[i]['unitdesc1'] + '</option>';
                    }
                    //}
                    $('#districtSelect').append(toAppend);
                },
                error: function (data) {
                    $.notify(data.message, {
                        globalPosition: "top center",
                        className: "danger"
                    })
                }
            });

        $.ajax(
            {
                type: "POST", //HTTP POST Method
                url: "/Khatian/Getsurveylist", // Controller/View
                data: { //Passing data
                    zoneid1: zoneId, //Reading district values using Jquery
                },
                dataType: 'json',
                success: function (data) {

                    console.log(data)

                    $('#jorip1').empty();
                    var toAppend = '';
                    toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                    //if(typeof data === 'object'){
                    for (var i = 0; i < data.length; i++) {
                        toAppend += '<option value="' + data[i]['rsnum'] + '">' + data[i]['rsname'] + '</option>';
                    }
                    //}
                    $('#jorip1').append(toAppend);
                },
                error: function () {
                    $.notify(data.message, {
                        globalPosition: "top center",
                        className: "danger"
                    })
                }
            });
    });

 
    $("#divSelect1").on("change", function (event) {
        event.preventDefault();

        let divid = $(this).val();
        const defaultOption = '<option value="" disabled selected>নির্বাচন করুণ</option>';

        // Reset dropdowns
        $('#districtSelect').empty().append(defaultOption).prop('disabled', true).removeAttr('style');
        $('#jorip1').empty().append(defaultOption).prop('disabled', true);
        $('#psSelect').empty().append(defaultOption).prop('disabled', true);
        $('#mouzaSelect').empty().append(defaultOption).prop('disabled', true);
        $('#shetNumSelect').empty().append(defaultOption).prop('disabled', true);
        $('#DagNumSelect').empty().append(defaultOption).prop('disabled', true);

        $.ajax({
            type: "POST",
            url: "/Khatian/getdistrictlistdivisionwise",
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
                let toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';

                for (let i = 0; i < data.length; i++) {     //30-08-2025(SHAKKHOR)
                    const item = data[i];
                    const unitdesc = item.unitdesc1 || '';
                    const unitrefs = item.unitrefs || '';

                    const displayText = unitrefs.trim() !== ""
                        ? `${unitdesc} (${unitrefs})`
                        : `${unitdesc}`;

                    toAppend += `<option value="${item.unitcod}" data-comcod="${item.comcod}">${displayText}</option>`;
                }

                $('#districtSelect')
                    .empty()
                    .append(toAppend)
                    .prop('disabled', false)
                    .attr('style', 'border: 2px solid #007bff !important; border-radius: 4px;');
            },


            error: function (data) {
                console.error("Error fetching district list");
            }
        });
    });



 

    $("#districtSelect").on("change", function (event) {
        event.preventDefault();

        const option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        let comcod = $(this).find("option:selected").data("comcod");
        let districtId = $(this).val();

        // Reset and prepare
        $('#jorip1').empty().removeAttr('style');
        $('#psSelect').empty().append(option).prop('disabled', true);
        $('#mouzaSelect').empty().append(option).prop('disabled', true);

        $.ajax({
            type: "POST",
            url: "/Khatian/GetSurveyListDistrictWise",
            data: {
                districtid: districtId,
                comcod: comcod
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
                console.log(data);
                let toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (let i = 0; i < data.length; i++) {
                    toAppend += `<option value="${data[i].rsnum}" data-comcod="${comcod}">${data[i].rsname}</option>`;
                }

                $('#jorip1')
                    .empty()
                    .append(toAppend)
                    .prop('disabled', false)
                    .attr('style', 'border: 2px solid #007bff !important; border-radius: 4px;');
            },
            error: function () {
                $.notify("জেলা অনুযায়ী জরিপ তালিকা আনতে সমস্যা হয়েছে", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });

 
    $("#jorip1").on("change", function (event) {
        event.preventDefault();

        let joripid = $(this).val();
        let districtid = $("#districtSelect").val();
        let comcod = $(this).find("option:selected").data("comcod");
        const option = '<option value="" disabled selected>নির্বাচন করুণ</option>';

        // Reset and remove styling from previous
        $('#psSelect').empty().removeAttr('style');
        $('#mouzaSelect').empty().append(option).prop('disabled', true);

        $.ajax({
            type: "POST",
            url: "/Khatian/GetThanaListBySurvey",
            data: {
                compcode: comcod,
                rsno1: joripid,
                districtid: districtid,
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
                console.log("Response Data:", data);

                if (!Array.isArray(data) || data.length === 0) {
                    console.error("Invalid response format or empty array");
                    return;
                }

                let toAppend = '<option value="" disabled selected>নির্বাচন করুণ</option>';
                for (let i = 0; i < data.length; i++) {
                    if (!data[i]['upzcod'] || !data[i]['upazila']) {
                        console.warn("Missing data at index", i, data[i]);
                        continue;
                    }

                    let upzcod = data[i]['upzcod'].toString();
                    let upazila = data[i]['upazila'];
                    let subCode = upzcod.length >= 6 ? upzcod.substring(4, 6) : upzcod;

                    toAppend += `<option value="${upzcod}" data-comcod="${comcod}">${replaceNumbers(subCode)} - ${upazila}</option>`;
                }

                // Append and apply blue border
                $('#psSelect')
                    .append(toAppend)
                    .prop('disabled', false)
                    .attr('style', 'border: 2px solid #007bff !important; border-radius: 4px;');
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", status, error);
                $.notify("An error occurred while fetching data.", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });


    $("#psSelect").on("change", function (event) {
        event.preventDefault();

        let joripid = $("#jorip1").val();
        let comcod = $(this).find("option:selected").data("comcod");
        let thanaId = $('#psSelect').val();
        const option = '<option value="" disabled selected>নির্বাচন করুণ</option>';

        // Reset and remove any old border
        $('#mouzaSelect').empty().removeAttr('style').append(option);
        $('#shetNumSelect').empty().append(option).prop('disabled', true);
        $('#DagNumSelect').empty().append(option).prop('disabled', true);

        $.ajax({
            type: "POST",
            url: "/Khatian/GetMouzaListBySurvey",
            data: {
                compcode: comcod,
                rsno1: joripid,
                thanaid: thanaId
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
                $('#mouzaSelect').empty();
                let toAppend = option;

                for (let i = 0; i < data.length; i++) {
                    let unitcod = data[i]['unitcod'] || '';
                    let unitnam = data[i]['unitnam'] || '';
                    toAppend += `<option value="${unitcod}">${replaceNumbers(unitcod.substring(6, 9))} - ${unitnam}</option>`;
                }

                $('#mouzaSelect')
                    .append(toAppend)
                    .prop('disabled', false)
                    .attr('style', 'border: 2px solid #007bff !important; border-radius: 4px;');
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", status, error);
                $.notify("মৌজা তালিকা আনতে সমস্যা হয়েছে", {
                    globalPosition: "top center",
                    className: "danger"
                });
            }
        });
    });


   
    //$("#mouzaSelect").on("change", function (event) {
    //    event.preventDefault();
    //    let joripid = $("#jorip1").val();
    //    var option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
    //    $('#shetNumSelect').empty();
    //    $('#shetNumSelect').append(option);
    //    $('#DagNumSelect').empty();
    //    $('#DagNumSelect').append(option);
    //    var mouzaId = $('#mouzaSelect').val();
    //    let comcod = $("#districtSelect").children("option:selected").attr("data-comcod");
    //    $.ajax(
    //        {
    //            type: "POST",
    //            url: "/Khatian/GetSheetListBySurvey",
    //            data: { //Passing data
    //                rsnum: joripid,
    //                unitcod: mouzaId,
    //                comcod: comcod
    //            },
    //            dataType: 'json',
    //            beforeSend: function () {
    //                $("#prelaod").show();
    //            },
    //            complete: function () {
    //                setTimeout(function () {
    //                    $("#prelaod").hide();
    //                }, 400);
    //            },
    //            success: function (data) {
    //                console.log(data);
    //                data = JSON.parse(data);
    //                if (data.hasOwnProperty("Table1")) {
    //                    if (data.Table1.length > 0) {
    //                        let sheetData = data.Table1;
    //                        let toAppend = '';
    //                        for (var i = 0; i < sheetData.length; i++) {
    //                            toAppend += '<option value="' + sheetData[i]['shetnum'] + '">' + sheetData[i]['shetdesc'] + '</option>';
    //                        }

    //                        $('#shetNumSelect').append(toAppend);
    //                    }
    //                }
    //            },
    //            error: function () {
    //                $.notify(data.message, {
    //                    globalPosition: "top center",
    //                    className: "danger"
    //                })
    //            }
    //        });
    //});

     

    $("#shetNumSelect").on("change", function (event) {
        event.preventDefault();

        // Collect input values
        let joripid = $("#jorip1").val();
        let mouzaId = $('#mouzaSelect').val();
        let comcod = $("#districtSelect").children("option:selected").attr("data-comcod");
        let shetnum1 = $('#shetNumSelect').val();

        // Initial option for DagNumSelect
        let option = '<option value="" disabled selected>নির্বাচন করুণ</option>';
        $('#DagNumSelect').empty().append(option);

        // Prepare data for AJAX request
        let requestData = {
            rsnum: joripid,
            unitcod: mouzaId,
            comcod: comcod,
            shetnum: shetnum1
        };

        // Send an AJAX request to the server
        $.ajax({
            type: "POST",
            url: "/Khatian/GetplotListBySurve01",
            data: JSON.stringify(requestData),
            contentType: "application/json; charset=utf-8",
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
                console.log('Returned data:', data);
                if (typeof data === 'string') {
                    data = JSON.parse(data);
                }


                if (data.hasOwnProperty("Table") && data.Table.length > 0) {
                    let plotData = data.Table;
                    let toAppend = plotData.map(item => `<option value="${item.pltnum}">দাগ নম্বর - ${replaceNumbers(item.pltnum)}</option>`).join('');
                    $('#DagNumSelect').append(toAppend);
                } else {
                    console.log('Data structure does not contain expected Table property or it is empty.');
                }
            },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                alert("An error occurred while fetching data: " + xhr.responseText);
            }
        });
    });

 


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


    //$('#btnClearBasket').on('click', function () {
    //    clearBasket();
    //});
    $('#btnCheckoutBasket').on('click', function () {

        $('#paramname').val('');
        $('#paramemail').val('');
        $('#paramphone').val('');
        $('#paramnid').val('');
        $('#paramdob').val('');


        var selectedItems = $('#basketContent input[name="basketItem"]:checked');
        if (selectedItems.length === 0) {
            alert('দয়া করে খতিয়ান নির্বাচন করুন');
            return;
        }

        var container = $('#khatianDetailsContainer');
        container.empty();

        // Remove old heading and add new one (once)
        $('#khatianWrapper').find('h5').remove();
        $('#khatianWrapper').prepend(`<h5 class="mb-1" style="font-weight:bold;color:blue">খতিয়ান তথ্য</h5>`);

        var selectedCount = selectedItems.length;
        let khatianNums = [];
        selectedItems.each(function (index) {
            var parentDiv = $(this).closest('.basket-entry');
            var khatianNum = parentDiv.data('khtnum');
            khatianNums.push(khatianNum);
            var division = ($('#divSelect1 option:selected').text().split('-')[1] || '').trim();
            var district = parentDiv.data('district');
            var thana = parentDiv.data('upazila');
            var mouza = parentDiv.data('mouza');
            var survey = $('#jorip1 option:selected').text();
            var owner = parentDiv.data('owner');
            var swiperId = `swiper-${index}`;

            var khatianHtml = `
                              <div class="swiper-slide" style="">
                                <div style="border: 1px solid #ccc; border-radius: 6px; padding: 8px 10px; background-color: #4491741f;">
                                  <div style="font-size: 14px; line-height:30px; ">
                                    <div><strong>খতিয়ান নং</strong>: ${engToBan(khatianNum)}</div>
                                    <div><strong>বিভাগ</strong>: ${division}</div>
                                    <div><strong>জেলা</strong>: ${district}</div>
                                    <div><strong>উপজেলা</strong>: ${thana}</div>
                                    <div><strong>মৌজা</strong>: ${mouza}</div>
                                    <div><strong>জরিপ</strong>: ${survey}</div>
                                    <div><strong>মালিকের নাম</strong>: ${owner}</div>
                                  </div>
                                </div>
                              </div>
                            `;

            container.append(khatianHtml);
        });

        setTimeout(() => {
            document.querySelectorAll('.mySwiper').forEach((swiperEl, i) => {
                new Swiper(swiperEl, {
                    slidesPerView: 1,
                    spaceBetween: 10,
                    loop: true,
                    autoplay: {
                        delay: 2500,
                        disableOnInteraction: false,
                        pauseOnMouseEnter: true
                    },
                    allowTouchMove: true,
                    pagination: {
                        el: ".swiper-pagination",
                        clickable: true,
                        renderBullet: function (index, className) {
                            const khatian = khatianNums[index] || (index + 1);
                            return `<span class="${className}"><span class=""></span> ${engToBan(khatian)}</span>`;
                        }
                    }
                });
            });
        }, 300);

        var totalAmount = selectedCount * 100; // 100
        $('#payment-des1').text(selectedCount +" x 100 = "+totalAmount); // 100
        new bootstrap.Modal(document.getElementById('getStartedModal')).show();
    });

    //// Optional: Convert English to Bangla digits
    //function engToBan(input) {
    //    return input.toString().replace(/\d/g, d => "০১২৩৪৫৬৭৮৯"[d]);
    //}





    $(".c-header").on("click", function () {
        $(".form-registration1").show();
    })

    $('#cover-spin').css('display', 'none');

    $("#btnKhatianSearch").on("click", function () {
      
        $("#hideelement").removeClass("d-none");
        $("#search002").removeClass("d-none");
        $("#searchdata01").removeClass("d-none");
        $(".c-header").removeClass("d-none");
        $('#cover-spin').css('display', 'block');
        let joripid = $("#jorip1").val();
        $(".form-registration1").hide();
        $(".cicon").children("i").remove();
        $(".cicon").append("<i class='fa fa-angle-down'></i>")

        //    $(".cicon").toggleClass('fas fa-angle-down').toggleClass('fas fa-angle-up');

        var mouja = $('#mouzaSelect').val();
        var moujaname = $('#mouzaSelect').find('option:selected').text(); // $('#mouzaSelect  option:selected').val();
        var khatianno = $("#presentLedgerNo").val();
        var ownname = $("#ownerName").val();
        var Father = $("#fatherName").val();
        var Mother = $("#motherName").val();
        let compcod = $("#districtSelect").find("option:selected").data("comcod");


        var nid = replaceNumbers($("#nidNo").val());
        var PhnNo = $("#mobileNo").val();
        var BirthId = replaceNumbers($("#birthIdNo").val());
        var FormerLedger = replaceNumbers($("#exLedgerNo").val());
        var CurDag = replaceNumbers($("#presentDag").val());
        var FormerDag = replaceNumbers($("#exDagNo").val());
        var CSDag = replaceNumbers($("#csDagNo").val());
        var OwnAdd = $("#ownerAddress").val();
        var spouseName = $('#spouseName').val();
        var khatianno1 = khatianno.getDigitBanglaFromEnglish();


        var keymouja = "মৌজাঃ " + moujaname;
        var keykhtnum = (khatianno1.length > 0) ? ",খতিয়ান নংঃ " + engToBan(khatianno1.toString()) : " ";
        var keyowner = (ownname.length > 0) ? ",মালিকঃ " + ownname : "";
        var keyCurDag = (CurDag.length > 0) ? ",বর্তমান দাগঃ " + CurDag : "";
        var keyCSDag = (CSDag.length > 0) ? ",সি এস দাগঃ " + CSDag : "";
        var keyFormerLedger = (FormerLedger.length > 0) ? ",সাবেক খতিয়ানঃ " + FormerLedger : "";
        var keywords = keymouja + keykhtnum + keyowner + keyCurDag + keyCSDag + keyFormerLedger;
        $("#keyword").html(keywords);



        $("#division01").text(getSubstring($('#divSelect1').find('option:selected').text()));
        $("#distric01").text(getSubstring($('#districtSelect').find('option:selected').text()));
        $("#thana01").text(getSubstring($('#psSelect').find('option:selected').text()));
        $("#mouja01").text(getSubstring($('#mouzaSelect').find('option:selected').text()));
        $("#zel").text(getSpecialSubstring($('#mouzaSelect').find('option:selected').text()));



        function getSubstring(selectedText) {
            var hyphenIndex = selectedText.lastIndexOf('-');
            if (hyphenIndex !== -1) {
                return selectedText.substring(hyphenIndex + 1).trim();
            } else {
                return "Error extracting substring";
            }
        }


        // Function to open the custom alert(modalbox)
        function showCustomAlert() {
            // Create the modal overlay
            let modalOverlay = document.createElement('div');
            modalOverlay.id = 'customAlert';
            modalOverlay.style.position = 'fixed';
            modalOverlay.style.top = '0';
            modalOverlay.style.left = '0';
            modalOverlay.style.width = '100%';
            modalOverlay.style.height = '100%';
            modalOverlay.style.backgroundColor = 'rgba(0, 0, 0, 0.5)';
            modalOverlay.style.display = 'flex';
            modalOverlay.style.justifyContent = 'center';
            modalOverlay.style.alignItems = 'center';

            // Create the modal content
            let modalContent = document.createElement('div');
            modalContent.style.backgroundColor = 'white';
            modalContent.style.padding = '20px';
            modalContent.style.borderRadius = '5px';
            modalContent.style.textAlign = 'center';
            modalContent.style.color = 'green';
            modalContent.style.maxWidth = '300px';
            modalContent.style.boxShadow = '0 0 10px rgba(0, 0, 0, 0.3)';

            // Add the message
            let message = document.createElement('p');
            message.textContent = 'অনুগ্রহপূর্বক প্রয়োজনীয় তথ্য প্রদান করুন';
            modalContent.appendChild(message);

            // Add the OK button
            let okButton = document.createElement('button');
            okButton.textContent = 'OK';
            okButton.style.marginTop = '10px';
            okButton.style.padding = '5px 10px';
            okButton.style.border = 'none';
            okButton.style.borderRadius = '3px';
            okButton.style.backgroundColor = '#07530a';
            okButton.style.color = 'white';
            okButton.style.cursor = 'pointer';

            // Button hover effect
            okButton.onmouseover = function () {
                okButton.style.backgroundColor = '#006a4e';
            };
            okButton.onmouseout = function () {
                okButton.style.backgroundColor = '#09b336';
            };

            // Close the modal on button click
            okButton.onclick = function () {
                document.body.removeChild(modalOverlay);
            };

            modalContent.appendChild(okButton);
            modalOverlay.appendChild(modalContent);

            // Append the modal to the body
            document.body.appendChild(modalOverlay);
        }


        // Function to close the custom alert
        function closeCustomAlert() {
            document.getElementById("customAlert").style.display = "none";
        }


        function getSpecialSubstring(selectedText) {
            var hyphenIndex = selectedText.lastIndexOf('-');
            if (hyphenIndex !== -1) {
                return selectedText.substring(0, hyphenIndex).trim();
            } else {
                return "Error extracting substring";
            }
        }

        if (mouja == "") {
            alert("মৌজা সিলেক্ট করুন");
            $('#cover-spin').css('display', 'none');
            return;
        }
        else if (khatianno == "" && ownname == "" && Father == "" && Mother == "" && nid == "" && BirthId == ""
            && FormerLedger == "" && CurDag == "" && OwnAdd == "" && CSDag == "" && FormerDag == "" && PhnNo == "") {
            //alert("তথ্য প্রদান করুন");
            showCustomAlert();
            $('#hideelement').css('display', 'none'); //added this line
            $('#cover-spin').css('display', 'none');
            return;
        }
        else {
            $('#hideelement').show();
            $.ajax({
                type: "POST",
                url: "/Khatian/GetKhatianDataList",
                data: {
                    compcode: compcod || "",
                    rsnum: joripid || "",
                    unitcod: mouja || "",
                    khatnum1: khatianno1 || "",
                    ownname: ownname || "",
                    Father: Father || "",
                    Mother: Mother || "",
                    nid: nid || "",
                    BirthId: BirthId || "",
                    FormerLedger: FormerLedger || "",
                    CurDag: CurDag || "",
                    FormerDag: FormerDag || "",
                    CSDag: CSDag || "",
                    OwnAdd: OwnAdd || "",
                    spousenam: spouseName || "",
                    PhnNo: PhnNo || ""
                },
                //contentType: "application/json",
                dataType: "json",
                success: function (data) {
                    console.log(data);

                    // Handle error response
                    if (data.error === true) {
                        console.error('Server error:', data.message);
                        $(".OutputResult").hide();
                        $("#danger-alert").show();
                        return;
                    }

                    var dlist2 = data.rptKhtSearch01a || [];
                    var dlist1 = data.rptKhtSearch01b || [];
                    var dlist3 = data.rptKhtSearch01c || [];

                    if (dlist1.length > 0) {
                        $("#danger-alert").css("display", "none");
                        $(".OutputResult").css("display", "inline");
                    } else {
                        $(".OutputResult").css("display", "none");
                        $("#danger-alert").css("display", "inline");
                    }

                    var BasicTable = $('#BasicTable');

                    // ✅ Step 1: Remove all <tr> except the first (header)
                    BasicTable.find("tr:gt(0)").remove(); // gt(0) = greater than first row (header)

                    // ✅ Step 2: Append new rows
                    dlist2.forEach(function (dlist2show, index) {
                        let buttonText = "খতিয়ান ক্রয়";

                        var ownersForKhatian = dlist1
                            .filter(d => d.khtnum === dlist2show.khtnum)
                            .map(d => d.ownname)
                            .join(", ");

                        var PlotForKhatian = dlist3
                            .filter(d => d.khtnum === dlist2show.khtnum)
                            .map(d => d.pltnum)
                            .join(", ");

                        var division = $('#divSelect1 option:selected').text();
                        var survey = $('#jorip1 option:selected').text();
                        let joripid = $("#jorip1").val();

                        BasicTable.append("<tr>" +
                            "<td class='slNum text-center'>" + dlist2show.slnum1 + ")</td>" +
                            "<td class='khatianNum text-center'>" + dlist2show.khtnum + "</td>" +
                            "<td style='width: 27vh'>" + dlist2show.khtstatus + "</td>" +
                            "<td class='cpltnum'>" + dlist2show.shetnum + "</td>" +
                            "<td style='width: 19vh'>" + engToBan(PlotForKhatian) + "</td>" +
                            "<td>" + ownersForKhatian + "</td>" +
                            "<td>" +
                            //"<button type='button' class='btn openModal' style='background-color: #07530a; border-color: #07530a; color: #fff; margin-right: 5px;'>" + buttonText + "</button>" +

                            "<button type='button' class='btn addToBasket' " +
                            "data-khtnum='" + dlist2show.khtnum + "' " +
                            "data-mouza='" + dlist2show.mouzades + "' " +
                            "data-owner='" + ownersForKhatian + "' " +
                            "data-division='" + division + "' " +
                            "data-district='" + dlist2show.distdes + "' " +
                            "data-upazila='" + dlist2show.thanades + "' " +
                            "data-survey='" + survey + "' " +
                            "data-rsnum='" + joripid + "' " +
                            "data-unitcod='" + dlist2show.unitcod + "' " +
                            "style='background-color: #07530a; border-color: #07530a; color: #fff;'>" +"<i class='fa fa-shopping-basket me-1'></i>ঝুড়িতে রাখুন</button>" +
                            "</td>" +
                            "</tr>");
                    });



                    $(document).off('click', '.openModal').on('click', '.openModal', function () {
                        var khatianNumber = $(this).data('khtnum');
                        $("#khatnum02").text(khatianNumber);

                        var ownername = $(this).data('ownname');
                        $("#ownergroupname").text(ownername);
                    });

                    $("#division02").text(getSubstring($('#divSelect1').find('option:selected').text()));
                    $("#distric02").text(getSubstring($('#districtSelect').find('option:selected').text()));
                    $("#thana02").text(getSubstring($('#psSelect').find('option:selected').text()));
                    $("#mouja02").text(getSubstring($('#mouzaSelect').find('option:selected').text()));
                    $("#jorip02").text($('#jorip1 option:selected').text());

                    $('#cover-spin').css('display', 'none');
                },
                failure: function (response) {
                    alert("f");
                }
            });
        }



    });
    

    $("#btnEkpayPayment").on("click", function () {
        var customername = $("#paramname").val();
        var customeremail = $("#paramemail").val();
        var customerphone = $("#paramphone").val();
        var customernid = $("#paramnid").val();
        var customerdob = $("#paramdob").val();
        let compcod = $("#districtSelect").find("option:selected").data("comcod");

        if (!customername || !customeremail || !customerphone || !customernid || !customerdob) {
            alert("সব আবশ্যক তথ্য পূরণ করুন।");
            return;
        }
        // Temporary allowed phone numbers for testing only
        //var allowedPhones = ['01606092651', '01819610755', '01865886685', '01923710977', '01758617607', '01750770014'];

        //if (!allowedPhones.includes(customerphone)) {
        //    Swal.fire({
        //        icon: 'info',
        //        title: 'সিস্টেম মেইনটেনেন্সের কাজ চলমান থাকায় এই মুহূর্তে খতিয়ান বিক্রয় বন্ধ রয়েছে। ',
        //        text: 'সাময়িক অসুবিধার জন্য দুঃখিত !',
        //        confirmButtonText: 'ঠিক আছে',
        //        confirmButtonColor: '#3085d6'
        //    });
        //    return;
        //}

        var englishNameRegex = /^[A-Za-z .'-]+$/;
        if (!englishNameRegex.test(customername)) {
            alert("Customer name অবশ্যই ইংরেজিতে হতে হবে (A-Z বা a-z)।");
            return;
        }

        var englishDigitNidRegex = /^[0-9]{10,17}$/;
        if (!englishDigitNidRegex.test(customernid)) {
            alert("NID নম্বর অবশ্যই ইংরেজি সংখ্যা হতে হবে এবং ১০ থেকে ১৭ ডিজিটের হতে হবে।");
            return;
        }
        var phoneRegex = /^[0-9]{11}$/;
        if (!phoneRegex.test(customerphone)) {
            alert("মোবাইল নম্বর অবশ্যই ইংরেজি সংখ্যা হতে হবে এবং ১১ সংখ্যার হতে হবে।");
            return;
        }

        var khatianData = [];
        $("#basketContent .basket-entry input[name='basketItem']:checked").each(function () {
            var parentDiv = $(this).closest('.basket-entry');
            var kht = {
                khtnum: parentDiv.data("khtnum"),
                mouza: parentDiv.data("mouza"),
                owner: parentDiv.data("owner"),
                division: parentDiv.data("division"),
                district: parentDiv.data("district"),
                upazila: parentDiv.data("upazila"),
                survey: parentDiv.data("survey"),
                unitcod: parentDiv.data("unitcod"),
                rsnum: parentDiv.data("rsnum"),
                comcod: compcod
            };
            khatianData.push(kht);
        });


        
        var postData = {
            Customer: {
                CustName: customername,
                CustEmail: customeremail,
                CustPhone: customerphone,
                CustNid: customernid,
                CustDob: customerdob
            },
            KhatianList: khatianData
          
        };
      
        $.ajax({
            type: "POST",
            url: "/Khatian/GetPaymentInfoPraent",
            data: JSON.stringify(postData),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                if (data.status === "Success") {
                    // ✅ Inject CSS styles
                    const style = document.createElement('style');
                    style.innerHTML = `
                .loading-overlay {
                    position: fixed;
                    top: 0;
                    left: 0;
                    width: 100%;
                    height: 100%;
                    background: rgba(255, 255, 255, 0.9);
                    z-index: 9999;
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                    justify-content: center;
                }
                .spinner {
                    border: 10px solid #f3f3f3;
                    border-top: 10px solid #3498db;
                    border-radius: 50%;
                    width: 80px;
                    height: 80px;
                    animation: spin 1s linear infinite;
                }
                .loading-text {
                    margin-top: 20px;
                    font-size: 18px;
                    color: #333;
                    font-family: 'Segoe UI', sans-serif;
                }
                @keyframes spin {
                    0% { transform: rotate(0deg); }
                    100% { transform: rotate(360deg); }
                }
            `;
                    document.head.appendChild(style);

                    // ✅ Create loading overlay
                    const overlay = document.createElement('div');
                    overlay.className = 'loading-overlay';
                    overlay.innerHTML = `
                <div class="spinner"></div>
                <div class="loading-text">আপনাকে পেমেন্ট গেটওয়েতে পাঠানো হচ্ছে...</div>
            `;
                    document.body.appendChild(overlay);

                    // ✅ Redirect after slight delay (1 sec)
                    setTimeout(function () {
                        window.location.href = data.redirectUrl;
                    }, 1000);
                } else {
                    alert("পেমেন্ট তথ্য আনতে ব্যর্থ হয়েছে!");
                }
            },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                alert("একটি ত্রুটি ঘটেছে: " + xhr.responseText);
            }
        });





    });


    $(document).on('click', '.addToBasket', function () {
        var khatianNum = $(this).data('khtnum');
        var mouzaName = $(this).data('mouza');
        var ownernames = $(this).data('owner');
        var division = $(this).data('division');
        var district = $(this).data('district');
        var thana = $(this).data('upazila');
        var survey = $(this).data('survey');
        var unitcod = $(this).data('unitcod');
        var rsnum = $(this).data('rsnum');

        
        $("#basketContent p").remove();

        if ($(`.basket-entry[data-khtnum='${khatianNum}']`).length === 0) {

            var newItem = `
        <div class="basket-entry"
             data-khtnum="${khatianNum}"
             data-mouza="${mouzaName}"
             data-owner="${ownernames}"
             data-division="${division}"
             data-district="${district}"
             data-upazila="${thana}"
             data-survey="${survey}"
             data-unitcod="${unitcod}"
             data-rsnum="${rsnum}"
             style="position: relative; margin-bottom: 24px;">

            <div style="display: flex; align-items: center; gap: 12px; padding: 12px 16px; border: 1px solid #ccc; border-radius: 10px; background-color: #fefefe; box-shadow: 0 2px 4px rgba(0,0,0,0.05);">
                <input type="checkbox" id="chk_${khatianNum}" name="basketItem" value="${khatianNum}" style="transform: scale(1.3); cursor: pointer;">
                <label for="chk_${khatianNum}" style="font-size: 16px; color: #222; cursor: pointer;">
                    খতিয়ান নং: <b>${engToBan(khatianNum)}</b> | মৌজা: ${mouzaName} | মালিক: ${ownernames}
                </label>
            </div>

            <button type="button" class="removeItemButton" data-khatian="${khatianNum}" 
                style="position: absolute; top: -10px; right: -10px; background-color: #410b0c; color: white; border: none; border-radius: 50%; width: 30px; height: 30px; font-size: 16px; font-weight: bold; cursor: pointer; box-shadow: 0 2px 6px rgba(0,0,0,0.2); transition: background-color 0.3s ease;"
                title="Remove">
                ✖
            </button>
        </div>`;

            $('#basketContent').append(newItem);
            updateBasketCount();
        }
    });


    // ✅ Monitor checkbox selection (only bind once)
    $(document).on('change', 'input[name="basketItem"]', function () {
        const checkedCount = $('input[name="basketItem"]:checked').length;
        $('#btnCheckoutBasket').toggleClass('d-none', checkedCount === 0);
        const allCheckboxes = $('#basketContent input[name="basketItem"]');
        const allChecked = allCheckboxes.length > 0 && allCheckboxes.length === allCheckboxes.filter(':checked').length;
        $('#allMark').prop('checked', allChecked);
        $('#btnCheckoutBasket').toggleClass('d-none', !isChecked);
    });

  
    $('#basketContent').on('click', '.removeItemButton', function () {
        // Get the khatian number from the clicked button
        var khatianNumToRemove = $(this).data('khatian');

        // Remove the entire item div (assumed to have id like "basketItem_123")
        $('#basketItem_' + khatianNumToRemove).remove();

        // Optional: update item count display or state
        updateBasketCount();

        // Count how many checkboxes are still checked
        const checkedCount = $('input[name="basketItem"]:checked').length;

        // Toggle the checkout button based on whether anything is selected
        $('#btnCheckoutBasket').toggleClass('d-none', checkedCount === 0);

        // Check if all remaining checkboxes are selected
        const allCheckboxes = $('#basketContent input[name="basketItem"]');
        const allChecked = allCheckboxes.length > 0 && allCheckboxes.length === allCheckboxes.filter(':checked').length;

        // Set the "select all" checkbox based on current state
        $('#allMark').prop('checked', allChecked);

        // Also hide the delete-all button if nothing left
        $('#deleteAllBtn').toggleClass('d-none', allCheckboxes.filter(':checked').length === 0);
    });


   
    $('#allMark').on('change', function () {
        const isChecked = $(this).is(":checked");
        const basketItems = $('#basketContent input[name="basketItem"]');

        // If no basket items exist, uncheck the "select all" and exit
        if (basketItems.length === 0) {
            $(this).prop('checked', false);
            return;
        }

        // Check/uncheck all basket items
        basketItems.prop('checked', isChecked);

        // Toggle delete button (inside #basketContent)
        $('#deleteAllBtn').toggleClass("d-none", !isChecked);

        // Toggle checkout button
        $('#btnCheckoutBasket').toggleClass('d-none', !isChecked);
    });


    $('#deleteAllBtn').on('click', function () {
        // Remove all selected basket entries
        $('#basketContent input[name="basketItem"]:checked').each(function () {
            $(this).closest('.basket-entry').remove();
        });

        // Uncheck and reset the "select all" checkbox
        $('#allMark').prop('checked', false);

        // Hide delete all and checkout buttons since nothing selected now
        $('#deleteAllBtn').addClass('d-none');
        $('#btnCheckoutBasket').addClass('d-none');

        // Optional: update basket count or other UI
        updateBasketCount();
    });



    //added here modal message function  :
    // Function to open the custom alert(modalbox)
    function showCustomAlert(redirectUrl = null) {
        // Create the modal overlay
        let modalOverlay = document.createElement('div');
        modalOverlay.id = 'customAlert';
        modalOverlay.style.position = 'fixed';
        modalOverlay.style.top = '0';
        modalOverlay.style.left = '0';
        modalOverlay.style.width = '100%';
        modalOverlay.style.height = '100%';
        modalOverlay.style.backgroundColor = 'rgba(0, 0, 0, 0.5)';
        modalOverlay.style.display = 'flex';
        modalOverlay.style.justifyContent = 'center';
        modalOverlay.style.alignItems = 'center';

        // Create the modal content
        let modalContent = document.createElement('div');
        modalContent.style.backgroundColor = 'white';
        modalContent.style.padding = '20px';
        modalContent.style.borderRadius = '5px';
        modalContent.style.textAlign = 'center';
        modalContent.style.color = 'green';
        modalContent.style.maxWidth = '300px';
        modalContent.style.boxShadow = '0 0 10px rgba(0, 0, 0, 0.3)';

        // Add the message
        let message = document.createElement('p');
        message.textContent = 'অনুগ্রহপূর্বক দাগ নম্বর নির্বাচন করুন';
        modalContent.appendChild(message);

        // Add the OK button
        let okButton = document.createElement('button');
        okButton.textContent = 'ঠিক আছে';
        okButton.style.marginTop = '10px';
        okButton.style.padding = '5px 10px';
        okButton.style.border = 'none';
        okButton.style.borderRadius = '3px';
        okButton.style.backgroundColor = '#07530a';
        okButton.style.color = 'white';
        okButton.style.cursor = 'pointer';

        // Button hover effect
        okButton.onmouseover = function () {
            okButton.style.backgroundColor = '#006a4e';
        };
        okButton.onmouseout = function () {
            okButton.style.backgroundColor = '#09b336';
        };

        // Close the modal on button click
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


    // Function to close the custom alert
    function closeCustomAlert() {
        document.getElementById("customAlert").style.display = "none";
    }



    function GetData() {

        var mouja = $('#mouzaSelect').val();
        var moujaname = $('#mouzaSelect').val();
        var khatianno = $("#presentLedgerNo").val();
        var ownname = $("#ownerName").val();
        var Father = $("#fatherName").val();
        var Mother = $("#motherName").val();

        var nid = replaceNumbers($("#nidNo").val());
        var PhnNo = $("#mobileNo").val();
        var BirthId = replaceNumbers($("#birthIdNo").val());
        var FormerLedger = replaceNumbers($("#exLedgerNo").val());
        var CurDag = replaceNumbers($("#presentDag").val());
        var FormerDag = replaceNumbers($("#exDagNo").val());
        var CSDag = replaceNumbers($("#csDagNo").val());
        var OwnAdd = $("#ownerAddress").val();
        var spouseName = $('#spouseName').val();
        var khatianno1 = khatianno.getDigitBanglaFromEnglish();
        var keymouja = "মৌজাঃ " + moujaname;
        var keykhtnum = (khatianno1.length > 0) ? ",খতিয়ান নংঃ" + khatianno1 : "";
        var keyowner = (ownname.length > 0) ? ",মালিকঃ" + ownname : "";
        var keyCurDag = (CurDag.length > 0) ? ",বর্তমান দাগঃ" + CurDag : "";
        var keyCSDag = (CSDag.length > 0) ? ",সি এস দাগঃ" + CSDag : "";
        var keyFormerLedger = (FormerLedger.length > 0) ? ",সাবেক খতিয়ানঃ" + FormerLedger : "";
        var keywords = keymouja + keykhtnum + keyowner + keyCurDag + keyCSDag + keyFormerLedger;
        $("#keyword").html(keywords);
        if (mouja == "") {
            alert("মৌজা সিলেক্ট করুন");
            return;
        }
        else if (khatianno == "" && ownname == "" && Father == "" && Mother == "" && nid == "" && BirthId == ""
            && FormerLedger == "" && CurDag == "" && OwnAdd == "" && CSDag == "" && FormerDag == "" && PhnNo == "") {
            alert("তথ্য প্রদান করুন");
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: "Khatian/GetKhatianDataList",
                data: '{"rsnum": "201901", "unitcod":"' + mouja + '","khatnum1":"' + khatianno1 + '","ownname":"' + ownname + '","Father":"' + Father + '","Mother":"' + Mother + '","nid":"' + nid + '","BirthId":"' + BirthId + '","FormerLedger":"' + FormerLedger + '","CurDag":"' + CurDag + '","FormerDag":"' + FormerDag + '","CSDag":"' + CSDag + '","OwnAdd":"' + OwnAdd + '","khtstatus":"' + khtstatus + '","PhnNo":"' + PhnNo + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var data = JSON.parse(response.d);
                    var dlist2 = data['RptKhtSearch01a'];
                    var dlist1 = data['RptKhtSearch01b'];
                    var dlist3 = data['RptKhtSearch01c'];
                    if (dlist1.length > 0) {
                        $("#danger-alert").css("display", "none");
                        $("#OutputResult").css("display", "inline");
                    }
                    else {
                        $("#OutputResult").css("display", "none");
                        $("#danger-alert").css("display", "inline");
                    }
                    var LedgerDataTable = $('#LedgerDataTable');
                    LedgerDataTable.find("tbody tr").remove();

                    dlist1.forEach(function (khatiandata) {
                        LedgerDataTable.append("<tr class=''><td>" + khatiandata.slnum1 + "</td><td class='khtnum'>" + khatiandata.khtnum1 + "</td><td>" + khatiandata.ownrgrp + "</td>" +
                            "<td>" + khatiandata.ownname + "</td><td>" + khatiandata.ownrarea + "</td><td>" + khatiandata.fathernam + "</td>" +
                            "<td>" + khatiandata.mothernam + "</td><td>" + khatiandata.spousenam + "</td><td>" + khatiandata.nidnum + "</td><td>" + khatiandata.bregnum + "</td><td>" + khatiandata.address01 + "</td><td><a target='_blank' href='KhatianView01.aspx?untcode=" + khatiandata.unitcod + "&rsnum=" + khatiandata.rsnum + "&khtnum=" + khatiandata.khtnum1 + "' class='btn btn-xs btn-primary'><span class='glyphicon glyphicon-file'><span></a></td></tr > ");
                    });
                    
                    var BasicTable = $('#BasicTable');
                    BasicTable.find("tbody tr").remove();
                    dlist2.forEach(function (dlist2show) {
                        BasicTable.append("<tr class=''><td>" + dlist2show.slnum1 + "</td><td>" + dlist2show.mouzades + "</td><td class='khtnum'>" + dlist2show.khtnum1 + "</td>" +
                            "<td>" + dlist2show.khtstatus + "</td><td>" + dlist2show.shetnum + "</td><td>" + dlist2show.ptitle + "</td><td>" + dlist2show.kremark + "</td></tr > ");

                    });
                    var PlotTable = $('#PlotTable');
                    PlotTable.find("tbody tr").remove();

                    dlist3.forEach(function (dlist3show) {
                        PlotTable.append("<tr class=''><td>" + dlist3show.slnum1 + "</td><td class='khtnum'>" + dlist3show.khtnum1 + "</td><td>" + dlist3show.slnum + "</td>" +
                            "<td>" + dlist3show.pltnum1 + "</td><td>" + dlist3show.lutype + "</td><td>" + dlist3show.luname + "</td><td>" + dlist3show.tpltarea + "</td>" +
                            "<td>" + dlist3show.khtshare + "</td><td>" + dlist3show.kpltarea + "</td><td>" + dlist3show.skhtnum + "</td><td>" + dlist3show.spltnum + "</td><td>" + dlist3show.cpltnum + "</td><td>" + dlist3show.kpltrmrk + "</td></tr > ");
                    });
                },
                failure: function (response) {
                    alert("f");
                }
            });
        }
    }


    function engToBan(num) {
        const bnNum = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
        const numStr = num.toString();
        let banNumOutput = "";

        for (let i = 0; i < numStr.length; i++) {
            let char = numStr[i];
            if (char >= '0' && char <= '9') {
                banNumOutput += bnNum[parseInt(char)];
            } else {
                banNumOutput += char;
            }
        }

        return banNumOutput;
    }

    function engToBengali(text) {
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


//var LedgerDataTable = $('#LedgerDataTable');
//LedgerDataTable.find("tbody tr").remove();

//dlist1.forEach(function (khatiandata) {
//    LedgerDataTable.append("<tr class=''>" +
//        "<td class='slNum text-center'>" + khatiandata.slnum1 + ")</td>" +
//        "<td class='khatianNum text-center'>" +
//        "<a href='javascript:void(0);' class='btn btn-default btn-xs text-primary openModal' " +
//        "data-khtnum='" + khatiandata.khtnum1 + "' " +
//        "data-ownname='" + khatiandata.ownname + "'>" +
//        khatiandata.khtnum1 +
//        "</a>" +
//        "</td>" +
//        "<td class='ownName'>" + khatiandata.ownname + "</td>" +
//        "<td class='slno2'>" + khatiandata.ownrarea + "</td>" +
//        "<td class='ownName'>" + khatiandata.fathernam + "</td>" +
//        "<td class='ownName'>" + khatiandata.mothernam + "</td>" +
//        "<td class='ownName'>" + khatiandata.spousenam + "</td>" +
//        "<td class='ownName'>" + khatiandata.nidnum + "</td>" +
//        "<td class='ownName'>" + khatiandata.bregnum + "</td>" +
//        "<td>" + khatiandata.address01 + "</td>" +
//        "</tr>");
//});