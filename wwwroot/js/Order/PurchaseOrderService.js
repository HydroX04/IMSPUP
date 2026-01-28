class PurchaseOrderService {
    constructor() {
        this.Inventory = []; // Will be filled by InventoryService
        this.Purchase = []; // Holds the products added to purchase
        this.ReferenceID = this.generateReferenceOrderID();
        this.DateOrder = new Date();

        // Simulate async fetch of inventory data
        this.initializeInventory();

    }

    async initializeInventory() {

        console.log('reinitialize');

         const inventoryService = new InventoryService();

         var response = await inventoryService.GetAllProducts()

         if (response.statusCode === 401) {

             swal("Unauthorized User!", response.message, "warning")
                 .then(() => {
                     forceLogout();
                 });

         }

         this.Inventory = inventoryService.Products; // Return Product objects
    }

    async getInventoryItems() {

        return await this.Inventory;

    }

    async getPurchaseItems() {

        return await this.Purchase;

    }

    async addToOrder(itemID, itemQuantity) {

        // Find item in inventory
        const inventoryItem = this.Inventory.find(item => item.id == itemID);

        if (!inventoryItem) {
            throw new Error("Item not found in inventory.");
        }

        if (new Date(inventoryItem.expiryDate) <= new Date()) {
            throw new Error(`Item Expired : ${new Date(inventoryItem.expiryDate).toLocaleDateString()}`);
        }

        // Check if there's enough stock to add
        if (inventoryItem.quantity < itemQuantity) {
            throw new Error(`Not enough stock. Available: ${inventoryItem.quantity}`);
        }

        // Check if item already exists in Purchase
        const purchaseItem = this.Purchase.find(item => item.id == itemID);

        if (purchaseItem) {
            // Increase quantity of existing purchase item  
            purchaseItem.quantity += itemQuantity;
        } else {
            // Add new item to Purchase
            const newItem = { ...inventoryItem, quantity: itemQuantity }; // Clone and adjust quantity
            this.Purchase.push(newItem);
        }

        // Deduct quantity from inventory
        inventoryItem.quantity -= itemQuantity;

        return true;
    }

    async removeToPurchase(itemID) {
        // Find item in Purchase
        const purchaseIndex = this.Purchase.findIndex(item => item.id == itemID);

        if (purchaseIndex === -1) {
            throw new Error("Item not found in purchase list.");
        }

        // Return quantity to inventory
        const purchaseItem = this.Purchase[purchaseIndex];
        const inventoryItem = this.Inventory.find(item => item.id == itemID);

        if (inventoryItem) {
            inventoryItem.quantity += purchaseItem.quantity; // Restore stock
        }

        // Remove item from Purchase
        this.Purchase.splice(purchaseIndex, 1);

        return true;
    }

    async resetOrder() {
        await this.initializeInventory();
        this.Purchase = [];
    }

    async SaveOrder() {

        const accessToken = sessionStorage.getItem('Access_Token');

        var body = this.getProductContent();
        console.log(body);

        var response = await this.apiRequest(accessToken, '/Orders/AddOrder', 'POST', body);

        return response;
    }

    getProductContent() {
        const PurchaseOrderModel = {
            orderId: this.ReferenceID,
            orderData: this.DateOrder,
            products: this.Purchase.map(product => ({
                id: product.id,
                productId: product.id,
                quantity: product.quantity,
                buyingPrice: product.buyingPrice
            }))
        };

        return PurchaseOrderModel;
    }

    async apiRequest(AccessToken, Endpoint, Method, Body) {

        try {

            const response = await fetch(Endpoint, {
                method: Method,
                headers: {
                    'Content-Type': 'application/json',
                    'Access_Token': AccessToken
                },
                body: Body ? JSON.stringify(Body) : undefined
                //body: (Method === 'POST' || Method === 'PUT') && Body ? JSON.stringify(Body) : undefined
            });

            var result = await response.json();

            return result;


        } catch (e) {

            return { statusCode: 500, message: "The System encounters an internal error, please try again." };

        }
    }

    generateReferenceOrderID() {
        const date = new Date();

        let year = date.getFullYear();
        let month = ('0' + (date.getMonth() + 1)).slice(-2);
        let day = ('0' + date.getDate()).slice(-2);
        let hours = ('0' + date.getHours()).slice(-2);
        let minutes = ('0' + date.getMinutes()).slice(-2);
        let seconds = ('0' + date.getSeconds()).slice(-2);

        return `ORD-${year}${month}${day}${hours}${minutes}${seconds}`;
    }
}