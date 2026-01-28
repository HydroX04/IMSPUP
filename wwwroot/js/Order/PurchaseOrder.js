
//
let purchaseOrderService;

//Product List
const tblProductItems = document.querySelector('#tblProductItems');
const tblProductItemsBody = document.querySelector('#tblProductItems tbody');


//Order Item List
const tblOrderedItems = document.querySelector('#tblOrderedItems');
const tblOrderedItemsBody = document.querySelector('#tblOrderedItems tbody');


//Summary
const txtOrderIDReference = document.querySelector('#txtOrderIDReference');
const txtTotalPrice = document.querySelector('#txtTotalPrice');


//buttons
const btnSubmitOrder = document.querySelector('#btnSubmitOrder');
const btnReset = document.querySelector('#btnReset');
const btnNewOrder = document.querySelector('#btnNewOrder');


document.addEventListener("DOMContentLoaded", async function () {

    console.log("Purchase Page");

    purchaseOrderService = await new PurchaseOrderService();


});

btnNewOrder.addEventListener('click', function (event) {

    event.preventDefault();


    reloadTables();



});

btnSubmitOrder.addEventListener('click', function (event) {

    event.preventDefault();


    if (purchaseOrderService.Purchase.length > 0) {
        submitOrder();
    } else {
        swal("Checkout!", "No orders yet!", "warning");
    }

});

btnReset.addEventListener('click', async function (event) {

    event.preventDefault();

    console.log('');

    await purchaseOrderService.resetOrder();

    reloadTables();
    txtTotalPrice.value = 0;

});
async function submitOrder() {

    var isConfirm = await confirmAction();

    if (!isConfirm) {
        return;
    }

    var result = await purchaseOrderService.SaveOrder();

    if (result.statusCode === 200) {

        swal({
            icon: 'success',
            title: 'Order Saved!',
            text: result.message

        }).then(() => {
            location.reload();
        });

    } else if (result.statusCode === 401) {

        swal("Unauthorized User!", result.message, "warning")
            .then(() => {
                forceLogout();
            });

    } else {
        swal("An error occured!", result.message, "warning");

    }
}


async function reloadTables() {

    loadInventoryTable(purchaseOrderService.Inventory);
    loadPurchaseTable(purchaseOrderService.Purchase);

    txtOrderIDReference.value = purchaseOrderService.ReferenceID;

}

async function loadInventoryTable(Products) {
    
    let rows = '';

    // If there are products available, create new rows
    if (Products) {

        Products.forEach(item => {
            rows += `
                <tr data-id="${item.id}">
                    <td>${item.id}</td>
                    <td>${item.productName}</td>
                    <td>${item.category}</td>
                    <td>₱ ${Number(item.buyingPrice).toLocaleString()}</td>
                    <td>${item.unit}</td>
                    <td>${item.quantity}</td>
                    <td>${new Date(item.expiryDate).toLocaleDateString()}</td>
                    <td>
                        <div class="input-group btn-group">
                            <input type="number" class="form-control quantity-input" placeholder="Enter Quantity">
                            <button type="button" class="btn btn-primary add-btn">Add</button>
                        </div>
                    </td>
                </tr>
            `;
        });

        // Prevent redundant event listeners by ensuring only one listener is active
        if (!tblProductItems.hasEventListener) {
            tblProductItems.addEventListener("click", handleAddButtonClick);
            tblProductItems.hasEventListener = true; // Custom flag to track if the listener is added
        }
    }

    // Set the new rows in the tbody
    tblProductItemsBody.innerHTML = rows;
    
}
async function handleAddButtonClick(event) {
    if (event.target.classList.contains("add-btn")) {
        const row = event.target.closest("tr");

        const itemId = row.getAttribute("data-id");
        const quantityInput = row.querySelector(".quantity-input");
        const quantity = parseInt(quantityInput.value, 10);

        if (isNaN(quantity) || quantity <= 0) {
            alert("Please enter a valid quantity.");
            return;
        }

        // Find the corresponding inventory item
        const item = purchaseOrderService.Inventory.find(i => i.id == itemId);

        if (item) {
            try {

                await purchaseOrderService.addToOrder(itemId, quantity);

                alert('Item added to order!');
                reloadTables();

                txtTotalPrice.value = `₱ ${Number(purchaseOrderService.Purchase.reduce((sum, product) => sum + (product.buyingPrice * product.quantity), 0)).toLocaleString()}`;


            } catch (error) {
                alert(error.message);
            }
        } else {
            alert("Item not found.");
        }

        // Clear the input field after processing
        quantityInput.value = 0;
    }
}

async function loadPurchaseTable(Products) {

    let rows = '';

    // If there are products available, create new rows
    if (Products) {

        Products.forEach(item => {
            rows += `
                <tr data-id="${item.id}" data-qty="${item.quantity}">
                    <td>${item.id}</td>
                    <td>${item.productName}</td>
                    <td>${item.category}</td>
                    <td>₱ ${Number(item.buyingPrice).toLocaleString()}</td>
                    <td>${item.unit}</td>
                    <td>${item.quantity}</td>
                    <td>₱ ${Number(item.buyingPrice * item.quantity).toLocaleString()}</td>
                    <td>
                        <div class="input-group btn-group">
                            <button type="button" class="btn btn-danger rmv-btn">Remove</button>
                        </div>
                    </td>
                </tr>
            `;
        });

        // Prevent redundant event listeners by ensuring only one listener is active
        if (!tblOrderedItems.hasEventListener) {
            tblOrderedItems.addEventListener("click", handleRemoveButtonClick);
            tblOrderedItems.hasEventListener = true; // Custom flag to track if the listener is added
        }

    }

    // Set the new rows in the tbody
    tblOrderedItemsBody.innerHTML = rows;


}
async function handleRemoveButtonClick(event) {
    if (event.target.classList.contains("rmv-btn")) {
        const row = event.target.closest("tr");

        const itemId = row.getAttribute("data-id");
        const itemQuantity = row.getAttribute("data-qty");

        // Find the corresponding inventory item
        const item = purchaseOrderService.Purchase.find(i => i.id == itemId);

        if (item) {
            try {
                await purchaseOrderService.removeToPurchase(itemId);

                alert('Removed');
                reloadTables();

                txtTotalPrice.value = `₱ ${Number(purchaseOrderService.Purchase.reduce((sum, product) => sum + (product.buyingPrice * product.quantity), 0)).toLocaleString()}`;


            } catch (error) {
                alert(error.message);
            }
        } else {
            alert("Item not found.");
        }
    }
}
async function confirmAction() {
    const response = await swal({
        title: `Checkout?`,
        text: 'Proceed Order?',
        icon:  "info",
        buttons: true,
        dangerMode: false,
    });

    return response;
}




