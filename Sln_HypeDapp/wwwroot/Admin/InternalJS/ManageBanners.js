$(function () {
    datatable(); // bind data table on first page load
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datatable); // bind data table on every UpdatePanel refresh

    $(document).on('change', '#ctl00_ContentPlaceHolder1_FileUpload1', function () {
        $(this).removeClass('fl1');
        $(this).addClass('fl');
    });
});

function Validation() {
    var file = $('#ctl00_ContentPlaceHolder1_FileUpload1').val();

    if ($('#ctl00_ContentPlaceHolder1_txtAdd').val() == "") {
        $("#ctl00_ContentPlaceHolder1_txtAdd").css("border-color", "red !important");
        $("#ctl00_ContentPlaceHolder1_lblmessage").css('color', 'red');
        $("#ctl00_ContentPlaceHolder1_lblmessage").text('Please Enter Title');
        $('#ctl00_ContentPlaceHolder1_txtAdd').focus();
        return false;
    }
    //else if ($("#ctl00_ContentPlaceHolder1_lnkSave").text('Submit')) {
    //    if (file == '') {
    //        $("#ctl00_ContentPlaceHolder1_lblmessage").css('color', 'red');
    //        $("#ctl00_ContentPlaceHolder1_lblmessage").text('Please Choose File');
    //        $('#ctl00_ContentPlaceHolder1_FileUpload1').addClass('fl1');
    //        return false;
    //    }
    //}
}

//datatable
function datatable() {
    var table = $('#example').DataTable({
        rowReorder: {
            selector: 'td:nth-child(2)'
        },
        responsive: true,
        aLengthMenu: [
            [4, 10, -1],
            [4, 10, "All"]
        ],
        iDisplayLength: 4
    });
}

//modal popup
$(window).on('load', function () {
    //$(".modal-body").slideUp();
});


