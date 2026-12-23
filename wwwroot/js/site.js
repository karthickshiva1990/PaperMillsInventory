window.setTimeout(function () {
    $(".alert").fadeTo(500, 0).slideUp(500, function () {
        $(this).remove();
    })
}, 3000);

$(document).ready(function () {
    $('#DivConfirmModalDialogHolder').modal({
        backdrop: 'static',
        keyboard: false
    })

    var lMastermenuState = localStorage.getItem('MastermenuState')
    if (lMastermenuState != null && lMastermenuState=="show") {
        var arg = document.getElementById("mastermenutag");
        EnablMasterMenuFilter(arg);
    }

    var lReportmenuState = localStorage.getItem('ReportmenuState')
    if (lReportmenuState != null && lReportmenuState == "show") {
        var arg = document.getElementById("reportmenutag");
        EnablReportMenuFilter(arg);
    }

    var lSettingsmenuState = localStorage.getItem('SettingsmenuState')
    if (lSettingsmenuState != null && lSettingsmenuState == "show") {
        var arg = document.getElementById("settingmenutag");
        EnablSettingsMenuFilter(arg);
    }
});

function DeleteteConfirmationModel(arg) {

    var action = $(arg).attr("data-action");
    var oMode = $(arg).attr("data-mode")
    var oDisplay = $(arg).attr("data-display")

    $("#deletdID").val($(arg).attr("data-id"));
    $("#IsActiveValue").val(oMode);
    $("#IsActiveAction").val(action);
    ShowDeleteModalForm(action, oMode, oDisplay);
    return false;
}

function ShowDeleteModalForm(action, mode, oDisplay) {

    var strMode = mode == '0' ? "Active to Inactive" : "Inactive to Active";
    $("#hdrFormID").html(action == "Delete" ? "Do you want to delete this " + oDisplay + " ?" : "Do you want to " + strMode + " ?");
    $("#DivConfirmModalDialogHolder").modal("show");
    return;
}

function DeleteModalForm() {

    var path = window.location.pathname;

    var DELIMITER = "/";
    var parts = path.split(DELIMITER);
    parts[2] = "Delete";
    var string = parts.join(DELIMITER);

    var id = $('#deletdID').val();
    var oActive = $('#IsActiveValue').val();
    var oAction = $('#IsActiveAction').val();
    $.post(string, { id: id, strMode: oAction, IsActive: oActive }, function (data) {
        window.location.reload();
    });
}

const collapseEl = document.getElementById('filterCollapse');
const collapsesubSettingmenu = document.getElementById('subSettingmenu');
const collapsesubMastermenu = document.getElementById('subMastermenu');
const collapsesubReportmenu = document.getElementById('subReportmenu');
const icon = document.querySelector('.bi-chevron-down');
const iconUsercaret = document.querySelector('.userCaret');
const iconmasterCaret = document.querySelector('.masterCaret');
const iconreportCaret = document.querySelector('.reportCaret');

if (icon != null) {

    if (collapseEl != null) {

        collapseEl.addEventListener('hide.bs.collapse', () => {
            icon.classList.replace('bi-chevron-up', 'bi-chevron-down');
        });

        collapseEl.addEventListener('show.bs.collapse', () => {
            icon.classList.replace('bi-chevron-down', 'bi-chevron-up');
        });
    }

    if (collapsesubSettingmenu != null) {
        collapsesubSettingmenu.addEventListener('hide.bs.collapse', () => {
            iconUsercaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        });

        collapsesubSettingmenu.addEventListener('show.bs.collapse', () => {
            iconUsercaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        });
    }

    if (collapsesubMastermenu != null) {
        collapsesubMastermenu.addEventListener('hide.bs.collapse', () => {
            iconmasterCaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        });

        collapsesubMastermenu.addEventListener('show.bs.collapse', () => {
            iconmasterCaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        });
    }

    if (collapsesubReportmenu != null) {
        collapsesubReportmenu.addEventListener('hide.bs.collapse', () => {
            iconreportCaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        });

        collapsesubReportmenu.addEventListener('show.bs.collapse', () => {
            iconreportCaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        });
    }
}


function EnableFilter(arg) {
    var iconDown = document.querySelector('.bi-chevron-down');
    var iconUp = document.querySelector('.bi-chevron-up');
    var collapseEl = document.getElementById('filterCollapse');

    if (iconDown != null) {
        icon.classList.replace('bi-chevron-down', 'bi-chevron-up');
        collapseEl.classList.add("show");
    }

    if (iconUp != null) {
        icon.classList.replace('bi-chevron-up', 'bi-chevron-down');
        collapseEl.classList.remove("show");
    }
}

function EnablSettingsMenuFilter(arg) {
    var iconDown = arg.querySelector('.bi-caret-down-fill');
    var iconUp = arg.querySelector('.bi-caret-up-fill');
    var collapsesubmenu = document.getElementById('subSettingmenu');

    if (iconDown != null) {
        iconUsercaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        collapsesubmenu.classList.add("show");
        localStorage.setItem('SettingsmenuState', "show");
    }

    if (iconUp != null) {
        iconUsercaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        collapsesubmenu.classList.remove("show");
        localStorage.setItem('SettingsmenuState', "hide");
    }
}

function EnablMasterMenuFilter(arg) {
    var iconDown = arg.querySelector('.bi-caret-down-fill');
    var iconUp = arg.querySelector('.bi-caret-up-fill');
    var collapsesubMastermenu = document.getElementById('subMastermenu');

    if (iconDown != null) {
        iconmasterCaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        collapsesubMastermenu.classList.add("show");
        localStorage.setItem('MastermenuState', "show");
    }

    if (iconUp != null) {
        iconmasterCaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        collapsesubMastermenu.classList.remove("show");
        localStorage.setItem('MastermenuState', "hide");
    }
}

function EnablReportMenuFilter(arg) {
    var iconDown = arg.querySelector('.bi-caret-down-fill');
    var iconUp = arg.querySelector('.bi-caret-up-fill');
    var collapsesubReportmenu = document.getElementById('subReportmenu');

    if (iconDown != null) {
        iconreportCaret.classList.replace('bi-caret-down-fill', 'bi-caret-up-fill');
        collapsesubReportmenu.classList.add("show");
        localStorage.setItem('ReportmenuState', "show");
    }

    if (iconUp != null) {
        iconreportCaret.classList.replace('bi-caret-up-fill', 'bi-caret-down-fill');
        collapsesubReportmenu.classList.remove("show");
        localStorage.setItem('ReportmenuState', "hide");
    }
}