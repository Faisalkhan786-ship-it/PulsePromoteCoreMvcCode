$(function () {
    datatable(); // bind data table on first page load
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datatable); // bind data table on every UpdatePanel refresh

    dtp();
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(dtp);

    openAddLogoTab();
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(openAddLogoTab);

    openAddDetailsTab();
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(openAddDetailsTab);

    $("#successMess span.fa.fa-times").click(function () {
        $('#successMess').removeClass('successMess');
        $("#ctl00_ContentPlaceHolder1_lblmessage").text('');
        $(this).css('display', 'none');
    });

    

    var _URL = window.URL || window.webkitURL;
    $("#f_UploadImage").on('change', function () {
        var fileExtension = ['jpeg', 'jpg', 'png', 'gif', 'bmp'];
        if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
            alert("Only formats are allowed : " + fileExtension.join(', '));
            $(".first.a.b").css("display", "none");
            $("#btn").attr('disabled', 'disabled');
            return false;
        }

        else {
            $(".first.a.b").css("display", "block");
            readURL(this);
            $("#btn").removeAttr('disabled');
        }
    });

    function readURL(input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $('#myUploadedImg').attr('src', e.target.result);
            }
            reader.readAsDataURL(input.files[0]);
        }
    }

    function sendFile() {
        var formData = new FormData();
        formData.append('file', $('#f_UploadImage')[0].files[0]);

        $.ajax({
            type: 'post',
            url: 'ManageTournament.ashx',
            data: formData,
            success: function (status) {
                if (status != 'error') {
                    alert('Logo Updated Successfully');
                }
            },
            processData: false,
            contentType: false,
            error: function () {
                alert("Whoops something went wrong!");
            }
        });
    }

    $("#btn").click(function () {
        var fileName = $("#f_UploadImage").val();

        if (fileName) {
            sendFile();
        }

        else {
            alert('Please Choose File');
        }
    });
});


function dtp() {
    jQuery('#ctl00_ContentPlaceHolder1_txtSatrtDate,#ctl00_ContentPlaceHolder1_txtendDate').datetimepicker({
        //format: 'd-m-Y',
        format: 'd-m-Y H:i A',
        theme: 'dark'
    });
}

function datatable() {
    var table = $('#example').DataTable({
        rowReorder: {
            selector: 'td:nth-child(2)'
        },
        responsive: true,
        aLengthMenu: [
            [10, 20, -1],
            [10, 20, "All"]
        ],
        iDisplayLength: 10,
        "aoColumns": [null, null, null, null, null, null, null, null, { "bSortable": false }]
    });
}

function Validation() {
    //var file = $('#ctl00_ContentPlaceHolder1_imgupload');
    //if ($('#ctl00_ContentPlaceHolder1_txtTornamentName').val() == "") {
    //    $("#ctl00_ContentPlaceHolder1_txtTornamentName").css("background", "#000 !important");
    //    $('#successMess').addClass('successMess');
    //    $('#ctl00_ContentPlaceHolder1_lblmessage').text('Please Enter Tournament Name');
    //    $('#ctl00_ContentPlaceHolder1_txtTornamentName').focus();        
    //    return false;
    //}

    //if (file.val() == '') {
    //    $(file).removeClass('form-control');
    //    $(file).addClass('form-control f');
    //    $(file).focus();
    //    return false;
    //}

    if ($('.form-control.txtTornamentName').val() == "") {
        bgclear();
        $('.form-control.txtTornamentName').css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtTornamentName').focus();
        return false;
    }

    else if ($('.form-control.txtSatrtDate').val() == "") {
        bgclear();
        $('.form-control.txtSatrtDate').css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtSatrtDate').focus();
        return false;
    }

    else if ($('.form-control.txtendDate').val() == "") {
        bgclear();
        $('.form-control.txtendDate').css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtendDate').focus();
        return false;
    }

    else if ($('.form-control.txtFee').val() == "") {
        bgclear();
        $('.form-control.txtFee').css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtFee').focus();
        return false;
    }

    else if ($('.form-control.txtRules').val() == "") {
        bgclear();
        $(".form-control.txtRules").css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtRules').focus();
        return false;
    }

    else if ($('.form-control.txtPrize').val() == "") {
        bgclear();
        $(".form-control.txtPrize").css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtPrize').focus();
        return false;
    }

    else if ($('.form-control.txtSPromotion').val() == "") {
        bgclear();
        $(".form-control.txtSPromotion").css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtSPromotion').focus();
        return false;
    }

    else if ($('.form-control.txtLoc').val() == "") {
        bgclear();
        $(".form-control.txtLoc").css("background-color", "rgba(82, 0, 0, 0.5) !important");
        $('.form-control.txtLoc').focus();
        return false;
    }
}

function bgclear() {
    $(".form-control").css("background-color", "transparent");
}

function openAddLogoTab() {
    $('.ffff').click(function () {
        $('#addLogo').removeAttr('class');
        $('#addLogo').attr('class', 'tab-pane fade in active show')

        $('#details').removeAttr('class');
        $('#details').attr('class', 'tab-pane fade in')
    });
}

function openAddDetailsTab() {
    $('.gggg').click(function () {
        $('#details').removeAttr('class');
        $('#details').attr('class', 'tab-pane fade in active show')

        $('#addLogo').removeAttr('class');
        $('#addLogo').attr('class', 'tab-pane fade in')
    });
}


$("#successMess span.fa.fa-times").click(function () {
    $('#successMess').removeClass('successMess');
});


