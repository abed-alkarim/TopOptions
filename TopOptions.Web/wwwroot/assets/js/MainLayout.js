function formatDate(date) {
    var d = new Date(date),
        month = '' + (d.getMonth() + 1),
        day = '' + d.getDate(),
        year = d.getFullYear();
    if (month.length < 2) month = '0' + month;
    if (day.length < 2) day = '0' + day;

    return [year, month, day].join('-');
}
$(document).on("submit", ".ajaxForm", function (e) {
    e.preventDefault();
    var form = $(this);
    var tname = form.attr("tname") || "#kt_datatable";

    form.ajaxSubmit({
        success: function (json) {
            form.find(":submit").prop("disabled", false);
            if (json != null) {
                if (json.status == 1) {
                    if (typeof RefreshData === "function") {
                        RefreshData(tname);
                    }
                    if (!$("#tblItems").hasClass("autohide")) {
                        if (json.close == 1)
                            form.resetForm();
                        $("#tblItems tbody tr").remove();
                        $("#tblItems").addClass("hidden").next().show();
                    }
                    else {
                        $(".select2").val('').change();
                    }
                }

                if (json.msg != null)
                    ShowMessage(json.msg, json.errors);

                if (json.redirect != null) {
                    setTimeout(() => { window.location = json.redirect; }, 2000);
                }

                if (json.close == 1)
                    $("#PopUp").modal("hide");
            }
        },
        beforeSubmit: function () {
            form.find(":submit").prop("disabled", true);
        }
    });
    return false;
});

$(document).on("click", ".PopUp", function () {
    $("#PopUp").modal("show");
    $("#PopUp .modal-body").html('<h3 class="text-center text-danger"><i class="fa fa-spinner fa-spin fa-3x fa-fw"></i></h3>');
    $("#PopUp .modal-body").load($(this).attr("href"), function () {
        setTimeout(function () { $("#PopUp [autofocus]").focus().select(); }, 500);
    });
    $("#PopUp .modal-title").text($(this).attr("title"));
    return false;
});

$(document).on("click", ".Confirm", function () {
    debugger;
    $("#Confirm").modal("show");
    $("#Confirm .btn-danger").attr("href", $(this).attr("href"));
    $("#Confirm .btn-danger").attr("tname", $(this).attr("tname"));
    return false;
});

$("#Confirm .btn-danger").click(function () {
    debugger;
    var tname = $(this).attr("tname");
    var fname = $('.ajaxForm').attr("fname");
    var url = $(this).attr("href");
    debugger;
    $.ajax({
        url: url,
        success: function (json) {
            debugger;
            if (json.status == 1) {
                debugger;
                if (tname != null) {
                    RefreshData(tname);
                }
            }
            if (!$("#tblItems").hasClass("autohide")) {

                $("#tblItems tbody tr").remove();
                $("#tblItems").addClass("hidden").next().show();
            }
            ShowMessage(json.msg);
        }
    });
    $("#Confirm").modal("hide");
    return false;
});

toastr.options = {
    "closeButton": true,
    "debug": false,
    "newestOnTop": false,
    "progressBar": true,
    "positionClass": "toast-top-right",
    "preventDuplicates": false,
    "onclick": null,
    "showDuration": "300",
    "hideDuration": "1000",
    "timeOut": "5000",
    "extendedTimeOut": "1000",
    "showEasing": "swing",
    "hideEasing": "linear",
    "showMethod": "fadeIn",
    "hideMethod": "fadeOut"
};

function ShowMessage(msg, errors) {
    console.log(msg);
    var cls = "info";
    if (msg.indexOf("s:") == 0) { cls = "success"; msg = msg.substring(2); }
    if (msg.indexOf("w:") == 0) { cls = "warning"; msg = msg.substring(2); }
    if (msg.indexOf("e:") == 0) { cls = "error"; msg = msg.substring(2); }
    if (msg.indexOf("i:") == 0) { cls = "info"; msg = msg.substring(2); }

    toastr[cls](msg);

    if (errors) {
        for (var key in errors) {
            if (errors.hasOwnProperty(key)) {
                errors[key].forEach(function (error) {
                    toastr.error(error);
                });
            }
        }
    }
}

function PageLoadActions() {
    // Note: ajaxForm handling is now handled via delegation on $(document).on("submit", ".ajaxForm", ...)
}