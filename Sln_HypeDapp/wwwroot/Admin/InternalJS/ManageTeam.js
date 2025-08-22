$(function () {
    $(document).on('change', '#ctl00_ContentPlaceHolder1_FileUpload1', function () {
        $(this).removeClass('fl1');
        $(this).addClass('fl');
    });

    datatable(); // bind data table on first page load
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datatable); // bind data table on every UpdatePanel refresh
});


function datatable() {
    var table = $('#example').DataTable({
        rowReorder: {
            selector: 'td:nth-child(2)'
        },
        responsive: true,
        aLengthMenu: [
            [5, 10, -1],
            [5, 10, "All"]
        ],
        iDisplayLength: 5
    });
}

function Validation() {
    var file = $('#ctl00_ContentPlaceHolder1_FileUpload1').val();

    if ($('#ctl00_ContentPlaceHolder1_txtName').val() == "") {
        $("#ctl00_ContentPlaceHolder1_txtName").css("border-color", "red !important");
        $('#ctl00_ContentPlaceHolder1_txtName').focus();
        return false;
    }

    else if (file == '') {
        $('#ctl00_ContentPlaceHolder1_FileUpload1').addClass('fl1');
        return false;
    }
}

function bgclear() {
    $("#ctl00_ContentPlaceHolder1_txtName").css("background-color", "transparent");
}