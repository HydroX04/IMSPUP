
class Product {
    constructor(id, productName, category, buyingPrice, quantity, threshold, unit, expiryDate, imageLink) {
        this.id = id ?? 0;
        this.productName = productName ?? "";
        this.category = category ?? "";
        this.buyingPrice = buyingPrice ?? 0.0;
        this.quantity = quantity ?? 0;
        this.unit = unit ?? "";
        this.threshold = threshold ?? 0;
        this.expiryDate = new Date(expiryDate).toISOString().split('T')[0] ?? null;
        this.imageLink = imageLink ?? "wwwroot\\img\\defaultProductImg.png";
    } 

    getTotalPrice() {
        return this.buyingPrice * this.quantity;
    }

    async isValid(AdjustedQuantity) {

        const errors = [];

        // Validation for Product Name
        if (!this.productName) {
            errors.push("Product Name is required.");
        }

        // Validation for Category
        if (!this.category) {
            errors.push("Category is required.");
        }

        // Validation for Buying Price
        if (this.buyingPrice === null || this.buyingPrice < 0) {
            errors.push("Price must be a non-negative value.");
        } else if (isNaN(this.buyingPrice)) {
            errors.push("Price must be a valid number.");
        }

        // Validation for Quantity
        if (this.quantity === null || this.quantity < 0) {
            errors.push("Quantity must be a non-negative value.");
        } else if (isNaN(this.quantity)) {
            errors.push("Quantity must be a valid number.");
        }

        // Validation for Quantity
        if (AdjustedQuantity === null || AdjustedQuantity < 0) {
            errors.push("Adjusted Quantity must be a non-negative value.");
        } else if (isNaN(AdjustedQuantity)) {
            errors.push("Adjusted Quantity must be a valid number.");
        }
        // Validation for Threshold
        if (this.threshold === null || this.threshold < 0) {
            errors.push("Threshold must be a non-negative value.");
        } else if (isNaN(this.threshold)) {
            errors.push("Threshold must be a valid number.");
        }

        // Validation for Unit
        if (!this.unit) {
            errors.push("Unit is required.");
        }

        // Validation for Expiry Date
        if (!this.expiryDate) {
            errors.push("Expiry Date is required.");
        } else if (isNaN(new Date(this.expiryDate))) {
            errors.push("Invalid Expiry Date format.");
        } else if (new Date(this.expiryDate) <= new Date()) {
            errors.push("Expiry Date must be future date.");
        }

        return errors;

    }


    getDetails() {
        return {
            id: this.id,
            productName: this.productName,
            category: this.category,
            buyingPrice: this.buyingPrice,
            quantity: this.quantity,
            threshold: this.threshold,
            unit: this.unit,
            expiryDate: this.expiryDate,
            imageLink: this.imageLink,
        };

    }
}

class InventoryService {

    Products = [];
    constructor() {

        this.Products = []; // In-memory storage for users
    }

    endpointAddProduct = '/Inventory/AddProduct';
    endpointUpdateProduct = '/Inventory/UpdateProduct';
    endpointGetAllProducts = '/Inventory/GetAllProducts';
    endpointGetProductById = '/Inventory/"GetProductById/{id}';

    async GetAllProducts() {

        const accessToken = sessionStorage.getItem('Access_Token');

        var response = await this.apiRequest(accessToken, this.endpointGetAllProducts, 'GET', null);

        if (response.statusCode === 200) {

            this.Products = response.data.map(item => new Product(
                item.id,
                item.productName,
                item.category,
                item.buyingPrice,
                item.quantity,
                item.threshold,
                item.unit,
                item.expiryDate,
                item.imageLink

            ).getDetails());

        }

        return response;
    }

    async AddProduct(product) {

        const accessToken = sessionStorage.getItem('Access_Token');

        var response = await this.apiRequest(accessToken, this.endpointAddProduct, 'POST', product);

        return response;

    }

    async UpdateProduct(product) {

        const accessToken = sessionStorage.getItem('Access_Token');

        var response = await this.apiRequest(accessToken, this.endpointUpdateProduct, 'POST', product);

        return response;

    }

    async DeleteProduct(ProductID) {

    }

    async GetProductByID(ProductID) {

        return this.Products.find(product => product.id === ProductID);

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
