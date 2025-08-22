$(function () {
    datatable(); // bind data table on first page load
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datatable); // bind data table on every UpdatePanel refresh

    $(document).on('change', '#ctl00_ContentPlaceHolder1_FileUpload2', function () {
        $(this).removeClass('fl1');
        $(this).addClass('fl');
    });
});

function Validation() {
    var file = $('#ctl00_ContentPlaceHolder1_FileUpload2').val();

    if ($('#ctl00_ContentPlaceHolder1_txtAdd').val() == "") {
        $("#ctl00_ContentPlaceHolder1_txtAdd").css("border-color", "red !important");
        $("#ctl00_ContentPlaceHolder1_lblMess").css('color', 'red');
        $("#ctl00_ContentPlaceHolder1_lblMess").text('Please Enter Title');
        $('#ctl00_ContentPlaceHolder1_txtAdd').focus();
        return false;
    }
    //else if ($("#ctl00_ContentPlaceHolder1_lnkSave").text('Submit')) {
    //    if (file == '') {
    //        $("#ctl00_ContentPlaceHolder1_lblMess").css('color', 'red');
    //        $("#ctl00_ContentPlaceHolder1_lblMess").text('Please Choose File');
    //        $('#ctl00_ContentPlaceHolder1_FileUpload2').addClass('fl1');
    //        return false;
    //    }
    //}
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
        "aoColumns": [null, null, null, null, null, null, null, { "bSortable": false }]
    });
}