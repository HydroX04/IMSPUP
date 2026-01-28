//import { InventoryService,Product } from './InventoryService.js';

// Declare the inventoryService instance globally
const inventoryService = new InventoryService();

//buttons
const btnAdd = document.querySelector('#btnAdd');


//Summary Inventory
const NoOfCategory = document.querySelector('#NoOfCategory');

const NoOfLowStock = document.querySelector('#NoOfLowStock');

const totalProducts = document.querySelector('#totalProducts');
const totalProductsCost = document.querySelector('#totalProductsCost');

const NoOfExpired = document.querySelector('#NoOfExpired');
const ExpiredCost = document.querySelector('#ExpiredCost');


//Table
const inventoryTbody = document.querySelector('#tblInventory tbody');
const tblInventory = document.querySelector('#tblInventory');
let dataTable;


//Modal
const btnSubmit = document.querySelector('#btnSubmit');
const modalTitle = document.querySelector('#modalTitle');
const modal = document.querySelector('#basicModal');

const txtProductID = document.querySelector('#txtProductID');
const txtProductName = document.querySelector('#txtProductName');
const txtCategory = document.querySelector('#txtCategory');
const txtPrice = document.querySelector('#txtPrice');
const txtQuantity = document.querySelector('#txtQuantity');
const txtUnit = document.querySelector('#txtUnit');
const txtExpiryDate = document.querySelector('#txtExpiryDate');
const txtThresholdValue = document.querySelector('#txtThresholdValue');

const txtAdjustQuantity = document.querySelector('#txtAdjustQuantity');
const divAdjustQuantity = document.querySelector('#divAdjustQuantity');

document.addEventListener("DOMContentLoaded", async function () {


    console.log("Inventory Page");

    await loadProducts(true);

    //Update Inventory's Summary
    await updateInventorySummary();



});

btnAdd.addEventListener('click', function (event) {
    event.preventDefault();

    resetModal();
});
btnSubmit.addEventListener('click', function (event) {
    event.preventDefault();

    var productID = txtProductID.value.trim();

    if (productID) {
        UpdateProduct();
    } else {

        AddProduct();
    }

});

async function AddProduct() {

    var product = await setProduct();

    console.log(product);
    var errors = await product.isValid(0);

    if (errors.length > 0) {
        displayInvalidFields(errors);
        return;
    }

    var isConfirm = await confirmAction("add");

    if (!isConfirm) {
        return;
    }

    var result = await inventoryService.AddProduct(product);

    if (result.statusCode === 200) {

        swal({
            icon: 'success',
            title: 'Product Added!',
            text: result.message
        }).then(() => {
            location.reload();
        });
        //await loadProducts(false);

        ////Update Inventory's Summary
        //await updateInventorySummary();

        //closeModal();

    } else if (result.statusCode === 401) {

        swal("Unauthorized User!", result.message, "warning")
            .then(() => {
                forceLogout();
            });

    } else {

        swal("An error occured!", result.message, "warning");

    }

}

async function UpdateProduct() {

    var product = await setProduct();

    var errors = await product.isValid(txtAdjustQuantity.value);

    product.quantity = await parseInt(product.quantity) + parseInt(txtAdjustQuantity.value);

    if (errors.length > 0) {
        displayInvalidFields(errors);
        return;
    }

    var isConfirm = await confirmAction("update");

    if (!isConfirm) {
        return;
    }

    var result = await inventoryService.UpdateProduct(product);

    if (result.statusCode === 200) {

        swal({
            icon: 'success',
            title: 'Product Updated!',
            text: result.message
        }).then(() => {
            location.reload();
        });

        //await loadProducts(false);

        ////Update Inventory's Summary
        //await updateInventorySummary();

        //closeModal();



    } else if (result.statusCode === 401) {

        swal("Unauthorized User!", result.message, "warning")
            .then(() => {
                forceLogout();
            });

    } else {
        swal("An error occured!", result.message, "warning");

    }
}

async function confirmAction(actionType) {
    const response = await swal({
        title: `Are you sure you want to ${actionType} this product?`,
        text: actionType === "delete"
            ? "Once deleted, you will not be able to recover this product's data!"
            : `This will ${actionType} the product's information.`,
        icon: actionType === "delete" ? "warning" : "info",
        buttons: true,
        dangerMode: actionType === "delete",
    });

    // Return the result of the confirmation
    return response; // true if confirmed, false if canceled
}

async function setProduct() {

    return new Product(
        txtProductID.value || 0,
        txtProductName.value,
        txtCategory.value,
        txtPrice.value,
        txtQuantity.value,
        txtThresholdValue.value,
        txtUnit.value,
        //new Date(expiryDate.value).toISOString().split('T')[0],
        new Date(txtExpiryDate.value),
        null
    );


}

async function updateInventorySummary() {

    var products = inventoryService.Products;

    NoOfCategory.textContent = [...new Set(products.map(product => product.category))].length;

    NoOfLowStock.textContent = products.filter(product => product.quantity <= product.threshold && new Date() < new Date(product.expiryDate)).length;

    totalProducts.textContent = products.length;
    totalProductsCost.textContent = `₱  ${Number(products.reduce((sum, product) => sum + (product.quantity * product.buyingPrice), 0)).toLocaleString()}`;

    NoOfExpired.textContent = products.filter(product => new Date() >= new Date(product.expiryDate)).length;
    ExpiredCost.textContent = `₱  ${Number(products.reduce(
        (cost, product) => cost +
            (new Date() >= new Date(product.expiryDate) ? (product.quantity * product.buyingPrice) : 0), 0)).toLocaleString()}`;

}
// Assume you have a reference to the table (tblInventory) and DataTable instance (dataTable)
async function loadProducts() {
    // Wait for the product data to load
    var response = await inventoryService.GetAllProducts();

    if (response.statusCode === 401) {

        swal("Unauthorized User!", response.message, "warning")
            .then(() => {
                forceLogout();
            });

    }

    let rows = '';

    // If there are products available, create new rows
    if (inventoryService.Products) {

        inventoryService.Products.forEach(item => {
            rows += `
                <tr class="${new Date() >= new Date(item.expiryDate) ? 'table-danger'
                    : item.quantity <= item.threshold ? 'table-warning' : ''
                }">
                    <td>${item.id}</td>
                    <td>${item.productName}</td>
                    <td>${item.category}</td>
                    <td>${item.buyingPrice}</td>
                    <td>${item.quantity}</td>
                    <td>${item.unit}</td>
                    <td>${item.threshold}</td>
                    <td>${new Date(item.expiryDate).toISOString().split('T')[0]}</td>
                    <td>
                        <button type="button" class="btn btn-primary btn-sm" data-bs-toggle="modal" data-bs-target="#basicModal" onclick="populateDataToModal(${item.id})">
                            <i class="bi bi-pencil-square">&nbsp;Edit</i>
                        </button>
                    </td>
                </tr>
            `;
        });
    }

    // Set the new rows in the tbody
    inventoryTbody.innerHTML = rows;

    dataTable = new simpleDatatables.DataTable(tblInventory);

}

async function populateDataToModal(productID) {

    console.log(productID);

    modalTitle.textContent = "Update Product";
    btnSubmit.innerHTML = '<i class="bi bi-pencil-square">&nbsp;Update</i>';

    const product = await inventoryService.Products.find(product => product.id == productID); // Await here to get the user

    if (product) {
        

        txtProductID.value = product.id || 0;
        txtProductName.value = product.productName;
        txtCategory.value = product.category;
        txtPrice.value = product.buyingPrice;

        //Set value and readOnly
        txtQuantity.value = product.quantity;
        txtQuantity.setAttribute('readonly', true);

        //Show Adjust Quantity
        divAdjustQuantity.hidden = false;

        txtUnit.value = product.unit;
        txtThresholdValue.value = product.threshold;
        //txtExpiryDate.value = new Date(product.expiryDate).toLocaleDateString();
        txtExpiryDate.value = new Date(product.expiryDate).toISOString().split('T')[0];

    }

}

async function resetModal() {

    modalTitle.textContent = "New Product";
    btnSubmit.innerHTML = '<i class="bi bi-pencil-square">&nbsp;Save</i>';

    txtQuantity.removeAttribute('readonly');
    divAdjustQuantity.hidden = true;

    txtProductID.value = '';
    txtProductName.value = '';
    txtCategory.value = '';
    txtPrice.value = 0;
    txtQuantity.value = 0;
    txtUnit.value = '';
    txtThresholdValue.value = 0;
    txtExpiryDate.value = '';
    txtAdjustQuantity.value = 0;
    txtQuantity.value = 0;

}

function displayInvalidFields(errors) {

    swal({
        icon: 'warning',
        title: 'Invalid fields',
        text: errors.join('\n')
    });

}

function closeModal() {

    const bootstrapModal = bootstrap.Modal.getInstance(modal);
    bootstrapModal.hide();


    resetModal();

}
