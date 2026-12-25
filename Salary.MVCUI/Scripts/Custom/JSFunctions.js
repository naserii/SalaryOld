function htmlEncode(value) {
    return $('<div/>').text(value).html();
}

function htmlDecode(value) {
    return $('<div/>').html(value).text();
}

function LoadGridSettings(GridName, ToolbarTemplateID ) {

    var Controller = $("#hidCurrentController").val();
    var Action = $("#hidCurrentAction").val();
    //var GridName = "grid";

    var Data = { "C": Controller, "A": Action, "GridName": GridName };
    $.get("/GridSettings/GetList", Data, function (data) {
        var grid = $("#" + GridName).data("kendoGrid");
        var Settings = Base64.decode(data);
        if (Settings) {
            var parsedOptions = JSON.parse(Settings);
            parsedOptions.toolbar = [{ template: $("#" + ToolbarTemplateID).html() }];
            $("#" + GridName).data("kendoGrid").setOptions(parsedOptions);
        }
    });

}

function SaveGridSettings(GridName, AjaxResultDivID) {

    var grid = $("#" + GridName).data("kendoGrid");
    var Settings = Base64.encode(kendo.stringify(grid.getOptions()));
    var Controller = $("#hidCurrentController").val();
    var Action = $("#hidCurrentAction").val();
    //var GridName = "grid";

    var Data = {
        "Controller": Controller,
        "Action": Action,
        "GridName": GridName,
        "Settings": Settings
    };

    $("#" + AjaxResultDivID).load("/GridSettings/Save", Data, function (response, status, xhr) { });


}