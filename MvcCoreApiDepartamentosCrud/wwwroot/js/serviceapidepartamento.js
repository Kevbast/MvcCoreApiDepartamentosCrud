let url = "https://apicorecruddepartamentoskbs.azurewebsites.net/";//url de nuestro server
function getDepartamentosAsync(callBack) {
    let request = "api/Departamentos";
    $.ajax({
        url: url + request,
        type: "GET",
        dataType: "json",
        success: function (data) {
            console.log("Leyendo...");
            callBack(data);
        }
    })
}

function convertDeptToJson(id, nombre, localidad) {
    let dept = new Object();
    dept.idDepartamento = id;
    dept.nombre = nombre;
    dept.localidad = localidad
    var json = JSON.stringify(dept);
    return json;
}
//create
function createDepartamentoAsync(id, nombre, localidad,callBack) {
    var json = convertDeptToJson(id, nombre, localidad);

    var request = "api/Departamentos";
    $.ajax({
        url: url + request,
        type: "POST",
        data: json,
        contentType: "application/json",
        success: function (data) {
            console.log("DEPARTAMENTO INSERTADO")
            callBack();
        }
    })
}
//update
function updateDepartamentoAsync(id, nombre, localidad, callBack) {
    var json = convertDeptToJson(id, nombre, localidad);

    var request = "api/Departamentos";
    $.ajax({
        url: url + request,
        type: "PUT",
        data: json,
        contentType: "application/json",
        success: function (data) {
            console.log("DEPARTAMENTO ACTUALIZADO")
            callBack();
        }
    })
}

//DELETE
function deleteDepartamentoAsync(id, callBack) {
    var request = "api/Departamentos/" + id;
    $.ajax({
        url: url + request,
        type: "DELETE",
        success: function (data) {
            console.log("DEPARTAMENTO ELIMINADO")
            callBack();
        }
    })
}
