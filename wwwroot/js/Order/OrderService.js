class OrderItem {
    constructor(productId, quantity, buyingPrice) {
        if (!productId || quantity <= 0 || buyingPrice <= 0) {
            throw new Error("Invalid values: ProductId, Quantity, and BuyingPrice must be valid.");
        }

        this.productId = productId;  // Product ID
        this.quantity = quantity;   // Quantity of the product
        this.buyingPrice = buyingPrice; // Buying price
    }
}

class Order {
    constructor(orderId,orderDate,products = []) {

        this.orderId = orderId;        // Unique Order ID
        this.orderDate = orderDate;   // Date when the order was placed
        this.products = products;     // Array of OrderItem instances
        this.totalPrice = this.calculateTotal();
    }

    generateOrderId() {
        const now = new Date();
        const year = now.getFullYear();
        const month = String(now.getMonth() + 1).padStart(2, '0');
        const day = String(now.getDate()).padStart(2, '0');
        const hours = String(now.getHours()).padStart(2, '0');
        const minutes = String(now.getMinutes()).padStart(2, '0');
        const seconds = String(now.getSeconds()).padStart(2, '0');

        return `ORD-${year}${month}${day}${hours}${minutes}${seconds}`;
    }


    //addProduct(productId, quantity, buyingPrice) {
    //    const orderItem = new OrderItem(productId, quantity, buyingPrice);
    //    this.products.push(orderItem);

    //    this.totalPrice = calculateTotal();
    //}

    // Method to calculate the total price of the order
    calculateTotal() {
        return this.products.reduce((total, item) => {
            return total + item.quantity * item.buyingPrice;
        }, 0);
    }

    getTotalProducts() {
        return this.products.length || 0;
    }
   
    getTotalQuantity() {

    return this.products.reduce((sum, product) => { return sum + product.quantity }, 0);

    }

    getOrderID() {
        return this.orderId;
    }

    getOrderDate() {
        return this.orderDate.toLocaleDateString();
    }

    // Method to display order details
    getOrderDetails() {
        const productDetails = this.products.map(
            (p, index) =>
                `Product ${index + 1}: ProductId=${p.productId}, Quantity=${p.quantity}, Price=${p.buyingPrice}`
        ).join("\n");

        return `
        Order ID: ${generateOrderId()}
        Order Date: ${this.orderDate.toLocaleDateString()}
        Products:\n${productDetails}
        `;
    }
}

class OrderService {

    Orders = [];
    constructor() {

        this.Orders = []; // In-memory storage for users
    }

    endpointOrdersList = '/Orders/GetAllOrders';
    endpointAddOrder = '/Orders/AddOrder';
    endpointGetGetOrderByOrderId = '/Orders/GetOrderByOrderId/{orderId}';

    async GetAllOrders() {

        const accessToken = sessionStorage.getItem('Access_Token');

        var response = await this.apiRequest(accessToken, this.endpointOrdersList, 'GET', null);

        var Orders = response.data;

        if (response.statusCode === 200) {

            this.Orders = response.data.map(order => {

                // Map each order's products to OrderItem instances
                const products = order.products.map(product =>
                    new OrderItem(product.productId, product.quantity, product.buyingPrice)
                );

                // Create an Order instance with mapped products
                const orderInstance = new Order(order.orderId, new Date(order.orderDate), products);

                // Return the order details
                return orderInstance;
            });

        } else if (response.statusCode === 401) {

            swal("Unauthorized User!", response.message, "warning")
                .then(() => {
                    forceLogout();
                });

        }

        return response;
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


}
