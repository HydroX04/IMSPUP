
// Declare the inventoryService instance globally
const orderService = new OrderService();

//buttons


//Summary Inventory
const totalOrder = document.querySelector('#totalOrder');

const totalOrdersReceived = document.querySelector('#totalOrdersReceived');
const totalOrdersReceivedCost = document.querySelector('#totalOrdersReceivedCost');

const totalProductsOrdered = document.querySelector('#totalProductsOrdered');
const totalProductOrderedCost = document.querySelector('#totalProductOrderedCost');






//Table
const tblOrderBody = document.querySelector('#tblOrder tbody');
const tblOrder = document.querySelector('#tblOrder');
let dataTable;

document.addEventListener("DOMContentLoaded", async function () {

    console.log("Order Page");

    await loadOrders(true);

    //Update Inventory's Summary
    await GetOrderSummary();



});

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
  
    return response; 
}

async function loadOrders() {
    // Wait for the product data to load
    var response = await orderService.GetAllOrders();

    if (response.statusCode === 401) {

        swal("Unauthorized User!", response.message, "warning")
            .then(() => {
                forceLogout();
            });

    }

    let rows = '';
    if (orderService.Orders) {

        orderService.Orders.forEach(order => {

            rows += `
                <tr">
                    <td>${order.getOrderID()}</td>
                    <td>${order.getTotalProducts()}</td>
                    <td>${order.getTotalQuantity()}</td>
                    <td>${order.calculateTotal()}</td>
                    <td>${order.getOrderDate()}</td>
                </tr>
            `;

        });
    }



    // Set the new rows in the tbody
    tblOrderBody.innerHTML = rows;

    dataTable = new simpleDatatables.DataTable(tblOrder);

}

async function GetOrderSummary() {

    const orders = orderService.Orders;

    var currentDate = new Date();

    var last7DaysDate = new Date(currentDate);

    last7DaysDate.setDate(currentDate.getDate() - 7);

    var orderslast7Days = orders.filter(order => order.orderDate >= last7DaysDate);

    //Overall Orders

    totalOrder.textContent = orders.length || 0;

    //last 7 days
    totalOrdersReceived.textContent = orderslast7Days.length || 0;
    totalOrdersReceivedCost.textContent = `₱ ${Number(orderslast7Days.reduce((sum, order) => sum + order.calculateTotal(),0)).toLocaleString()}`;
    totalProductsOrdered.textContent = `${orderslast7Days.reduce((sum, order) => sum + order.getTotalProducts(), 0)}`;
    totalProductOrderedCost.textContent = `₱ ${Number(orderslast7Days.reduce((sum, order) => sum + order.calculateTotal(), 0)).toLocaleString() }`;
 

}
              