import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function Orders() {
    const navigate = useNavigate();

    const emptyForm = {
        supplierId: "",
        quotationId: "",
        itemName: "",
        quantity: "",
        totalPrice: ""
    };

    const [form, setForm] = useState(emptyForm);
    const [orders, setOrders] = useState([]);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const fetchOrders = async () => {
        try {
            const response = await api.get("/Farmer/orders");
            setOrders(response.data);
            setError("");
        } catch {
            setError("Unable to load orders.");
        }
    };

    useEffect(() => {
        if (!localStorage.getItem("token")) {
            navigate("/login");
            return;
        }

        fetchOrders();
    }, []);

    const handleChange = (e) => {
        setForm({
            ...form,
            [e.target.name]: e.target.value
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        try {
            const data = {
                supplierId: Number(form.supplierId),
                quotationId: Number(form.quotationId),
                itemName: form.itemName,
                quantity: Number(form.quantity),
                totalPrice: Number(form.totalPrice)
            };

            await api.post("/Farmer/orders", data);

            setMessage("Order created successfully!");
            setError("");
            setForm(emptyForm);

            fetchOrders();

        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to create order."
            );
        }
    };

    return (
        <div className="orders-page">

            <h1>My Orders</h1>

            {message && <p className="success">{message}</p>}
            {error && <p className="error">{error}</p>}

            <form className="orders-form" onSubmit={handleSubmit}>

                <h2>Create New Order</h2>

                <input
                    type="number"
                    name="supplierId"
                    placeholder="Supplier ID"
                    value={form.supplierId}
                    onChange={handleChange}
                    min="1"
                    required
                />

                <input
                    type="number"
                    name="quotationId"
                    placeholder="Quotation ID"
                    value={form.quotationId}
                    onChange={handleChange}
                    min="1"
                    required
                />

                <input
                    type="text"
                    name="itemName"
                    placeholder="Item Name"
                    value={form.itemName}
                    onChange={handleChange}
                    required
                />

                <input
                    type="number"
                    name="quantity"
                    placeholder="Quantity"
                    value={form.quantity}
                    onChange={handleChange}
                    min="1"
                    required
                />

                <input
                    type="number"
                    name="totalPrice"
                    placeholder="Total Price"
                    value={form.totalPrice}
                    onChange={handleChange}
                    min="0"
                    step="0.01"
                    required
                />

                <button type="submit">
                    Place Order
                </button>

            </form>

            <h2>Order History</h2>

            {orders.length === 0 && (
                <p>No orders found.</p>
            )}

            <div className="orders-list">

                {orders.map((order) => (
                    <div className="order-card" key={order.id}>

                        <h3>{order.itemName}</h3>

                        <p>Supplier ID: {order.supplierId}</p>
                        <p>Quotation ID: {order.quotationId}</p>
                        <p>Quantity: {order.quantity}</p>
                        <p>Total Price: {order.totalPrice}</p>
                        <p>Status: {order.status}</p>

                        <p>
                            Order Date:{" "}
                            {order.orderDate?.split("T")[0]}
                        </p>

                    </div>
                ))}

            </div>

            <button
                type="button"
                onClick={() => navigate("/dashboard")}
            >
                Back to Dashboard
            </button>

        </div>
    );
}

export default Orders;