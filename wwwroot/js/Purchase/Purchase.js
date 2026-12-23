function buildProductOptions() {

    let options = "<option value=''>-- Select Product --</option>";

    if (window.productsList) {

        window.productsList.forEach(p => {
            options += `<option value="${p.value}">${p.text}</option>`;
        });
    }

    return options;
}

function buildUnitOptions() {

    let options = "<option value=''>-- Select Unit --</option>";

    if (window.UnitsList) {

        window.UnitsList.forEach(p => {
            options += `<option value="${p.value}">${p.text}</option>`;
        });
    }

    return options;
}


let index = parseInt(document.getElementById("detailsCount").value) || 0;

var submitButton = document.getElementById('submitbtn');
submitButton.disabled = index == 0 ? true : false;


function addRow() {

    if (submitButton.disabled) {
        submitButton.disabled = false;
    }

    let productOptions = buildProductOptions();

    let UnitOptions = buildUnitOptions();

    if (document.getElementById("norecords") != null)
        document.getElementById("norecords").classList.add("grandTotalHide");

    if (document.getElementById("trgrandTotal") != null)
        document.getElementById("trgrandTotal").classList.remove("grandTotalHide");

    const row = `
        <tr>
            <td>
                <select name="Details[${index}].ProductID"
                        class="form-select product">
                    ${productOptions}
                </select>
                <span asp-validation-for="Details[${index}].ProductID" class="text-danger"></span>
            </td>

            <td>
                <input type="number"
                       name="Details[${index}].Quantity"
                       class="form-control text-end qty"
                       placeholder="Quantity" />
                 <span asp-validation-for="Details[${index}].Quantity" class="text-danger"></span>
            </td>

           <td>
                <select name="Details[${index}].Unit"
                        class="form-select unit">
                    ${UnitOptions}
                </select>
                <span asp-validation-for="Details[${index}].Unit" class="text-danger"></span>
            </td>

            <td>
                <input type="number"
                       step="0.01"
                       name="Details[${index}].Cost"
                       class="form-control text-end cost"
                       placeholder="Cost" />
            </td>

            <td>
                <input type="number"
                       step="0.01"
                       name="Details[${index}].Amount"
                       class="form-control text-end amount"
                       readonly placeholder="Amount" />
            </td>

            <td class="text-center">
                <button type="button"
                        class="btn btn-danger btn-sm"
                        onclick="removeRow(this)">X</button>
            </td>
        </tr>`;

    document.querySelector("#itemsTable tbody")
        .insertAdjacentHTML("beforeend", row);

    index++;
}


function removeRow(btn) {

    let row = btn.closest("tr");

    let detailIdInput = row.querySelector("input[name*='.DetailID']");
    let isDeletedInput = row.querySelector(".isDeleted");

    // If row already exists in DB
    if (detailIdInput && detailIdInput.value) {

        // Mark for deletion
        isDeletedInput.value = "true";

        // Hide row (don't remove from DOM)
        row.style.display = "none";
    }
    else {
        // New row → just remove completely
        row.remove();
    }

    calculateGrandTotal();
}

//document.addEventListener("change", function (e) {

//    if (e.target.classList.contains("product")) {

//        let productId = e.target.value;

//        if (!productId) return;

//        let allProducts = document.querySelectorAll(".product");

//        let count = 0;

//        allProducts.forEach(p => {
//            if (p.value === productId) {
//                count++;
//            }
//        });


//        if (count > 1) {
//            alert("This product is already selected in another row.");
//            e.target.value = "";
//            return;
//        }

//        let row = e.target.closest("tr");

//        fetch('/Purchase/GetProductDetails?productId=' + productId)
//            .then(response => response.json())
//            .then(data => {

//                row.querySelector(".units").value = data.units;
//            });
//    }
//});

function calculateRow(row) {

    let qty = row.querySelector(".qty") != null ? parseFloat(row.querySelector(".qty").value) || 0 : 0;
    let cost = row.querySelector(".cost") != null ? parseFloat(row.querySelector(".cost").value) || 0 : 0;

    let amount = qty * cost;

    if (row.querySelector(".amount") != null)
        row.querySelector(".amount").value = amount.toFixed(2);

    calculateGrandTotal();
}



document.addEventListener("input", function (e) {

    if (e.target.classList.contains("qty") ||
        e.target.classList.contains("cost")) {

        let row = e.target.closest("tr");

        let qty = row.querySelector(".qty") != null ? parseFloat(row.querySelector(".qty").value) || 0 : 0;
        let cost = row.querySelector(".cost") != null ? parseFloat(row.querySelector(".cost").value) || 0 : 0;

        let amount = qty * cost;

        if (row.querySelector(".amount") != null)
            row.querySelector(".amount").value = amount.toFixed(2);

        calculateGrandTotal();
    }
});

function calculateGrandTotal() {

    let total = 0;

    document.querySelectorAll("#itemsTable tbody tr:not([style*='display: none'])")
        .forEach(row => {

            let amount = row.querySelector(".amount") != null ? parseFloat(row.querySelector(".amount").value) || 0 : 0;
            total += amount;
        });

    if (document.getElementById("TotalAmount") != null)
        document.getElementById("TotalAmount").innerText = total.toFixed(2);


    GetVisibleRowCount();
}

function GetVisibleRowCount() {

    let hiddenCount = document.querySelectorAll("#itemsTable tbody tr:not([style*='display: none'])").length;

    if (hiddenCount == 1) {

        if (document.getElementById("norecords") != null) {
            document.getElementById("norecords").classList.remove("grandTotalHide");
            if (!submitButton.disabled) {
                submitButton.disabled = true;
            }
        }


        if (document.getElementById("trgrandTotal") != null)
            document.getElementById("trgrandTotal").classList.add("grandTotalHide");

    }
}