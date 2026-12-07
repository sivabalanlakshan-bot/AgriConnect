import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function SupplyRequests() {
    const navigate = useNavigate();

    const [requests, setRequests] = useState([]);
    const [editingId, setEditingId] = useState(null);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const emptyForm = {
        itemName: "",
        quantity: "",
        deliveryLocation: "",
        preferredDate: ""
    };

    const [form, setForm] = useState(emptyForm);

    useEffect(() => {
        if (!localStorage.getItem("token")) {
            navigate("/login");
            return;
        }

        fetchRequests();
    }, []);

    // READ: Load supply requests
    const fetchRequests = async () => {
        try {
            const response = await api.get("/Farmer/supply-requests");
            setRequests(response.data);
            setError("");
        } catch (err) {
            setError("Unable to load supply requests.");
        }
    };

    // Handle form input
    const handleChange = (e) => {
        setForm({
            ...form,
            [e.target.name]: e.target.value
        });
    };

    // CREATE: Submit a new request
    const handleSubmit = async (e) => {
        e.preventDefault();

        try {
            if (editingId) {
                // UPDATE
                await api.put(
                    `/Farmer/supply-requests/${editingId}`,
                    {
                        ...form,
                        quantity: Number(form.quantity)
                    }
                );

                setMessage("Supply request updated successfully!");
            } else {
                // CREATE
                await api.post("/Farmer/supply-request", {
                    ...form,
                    quantity: Number(form.quantity)
                });

                setMessage("Supply request submitted successfully!");
            }

            setForm(emptyForm);
            setEditingId(null);
            setError("");

            await fetchRequests();

        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Operation failed. Please try again."
            );
            setMessage("");
        }
    };

    // Load request into form for editing
    const handleEdit = (request) => {
        setEditingId(request.id);

        setForm({
            itemName: request.itemName,
            quantity: request.quantity,
            deliveryLocation: request.deliveryLocation,
            preferredDate: request.preferredDate
                ? request.preferredDate.substring(0, 10)
                : ""
        });

        setMessage("");
        setError("");
    };

    // DELETE: Remove a request
    const handleDelete = async (requestId) => {
        if (!window.confirm("Are you sure you want to delete this request?")) {
            return;
        }

        try {
            await api.delete(
                `/Farmer/supply-requests/${requestId}`
            );

            setMessage("Supply request deleted successfully!");
            setError("");

            await fetchRequests();

        } catch (err) {
            setError("Unable to delete supply request.");
            setMessage("");
        }
    };

    const handleCancel = () => {
        setEditingId(null);
        setForm(emptyForm);
        setMessage("");
        setError("");
    };

    return (
        <div className="supply-page">

            <h1>Supply Request Management</h1>

            {message && <p className="success">{message}</p>}
            {error && <p className="error">{error}</p>}

            <section className="supply-form">

                <h2>
                    {editingId ? "Update Supply Request" : "Create Supply Request"}
                </h2>

                <form onSubmit={handleSubmit}>

                    <label>Item Name</label>
                    <input
                        type="text"
                        name="itemName"
                        value={form.itemName}
                        onChange={handleChange}
                        placeholder="Example: Organic Fertilizer"
                        required
                    />

                    <label>Quantity</label>
                    <input
                        type="number"
                        name="quantity"
                        value={form.quantity}
                        onChange={handleChange}
                        min="1"
                        required
                    />

                    <label>Delivery Location</label>
                    <input
                        type="text"
                        name="deliveryLocation"
                        value={form.deliveryLocation}
                        onChange={handleChange}
                        placeholder="Enter delivery location"
                        required
                    />

                    <label>Preferred Date</label>
                    <input
                        type="date"
                        name="preferredDate"
                        value={form.preferredDate}
                        onChange={handleChange}
                        required
                    />

                    <div className="supply-buttons">

                        <button type="submit">
                            {editingId ? "Save Changes" : "Submit Request"}
                        </button>

                        {editingId && (
                            <button
                                type="button"
                                onClick={handleCancel}
                            >
                                Cancel
                            </button>
                        )}

                    </div>

                </form>

            </section>

            <section className="supply-list">

                <h2>My Supply Requests</h2>

                {requests.length === 0 ? (
                    <p>No supply requests found.</p>
                ) : (

                    requests.map((request) => (

                        <div className="supply-card" key={request.id}>

                            <h3>{request.itemName}</h3>

                            <p>
                                <strong>Quantity:</strong> {request.quantity}
                            </p>

                            <p>
                                <strong>Delivery Location:</strong>{" "}
                                {request.deliveryLocation}
                            </p>

                            <p>
                                <strong>Preferred Date:</strong>{" "}
                                {request.preferredDate
                                    ? request.preferredDate.substring(0, 10)
                                    : "Not specified"}
                            </p>

                            <p>
                                <strong>Status:</strong> {request.status}
                            </p>

                            <button
                                type="button"
                                onClick={() => handleEdit(request)}
                            >
                                Edit
                            </button>

                            <button
                                type="button"
                                onClick={() => handleDelete(request.id)}
                            >
                                Delete
                            </button>

                        </div>

                    ))

                )}

            </section>

            <button
                type="button"
                onClick={() => navigate("/dashboard")}
            >
                Back to Dashboard
            </button>

        </div>
    );
}

export default SupplyRequests;