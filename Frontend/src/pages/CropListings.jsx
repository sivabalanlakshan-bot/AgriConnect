import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function CropListings() {
    const navigate = useNavigate();

    const emptyForm = {
        cropName: "",
        quantity: "",
        pricePerUnit: "",
        location: "",
        harvestDate: ""
    };

    const [form, setForm] = useState(emptyForm);
    const [listings, setListings] = useState([]);
    const [editingId, setEditingId] = useState(null);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const fetchListings = async () => {
        try {
            const response = await api.get("/Farmer/crop-listings");
            setListings(response.data);
            setError("");
        } catch {
            setError("Unable to load crop listings.");
        }
    };

    useEffect(() => {
        if (!localStorage.getItem("token")) {
            navigate("/login");
            return;
        }

        fetchListings();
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
                ...form,
                quantity: Number(form.quantity),
                pricePerUnit: Number(form.pricePerUnit)
            };

            if (editingId) {
                await api.put(
                    `/Farmer/crop-listings/${editingId}`,
                    data
                );
                setMessage("Crop listing updated successfully!");
            } else {
                await api.post("/Farmer/crop-listing", data);
                setMessage("Crop listing created successfully!");
            }

            setForm(emptyForm);
            setEditingId(null);
            setError("");
            fetchListings();

        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Unable to save crop listing."
            );
        }
    };

    const handleEdit = (listing) => {
        setForm({
            cropName: listing.cropName,
            quantity: listing.quantity,
            pricePerUnit: listing.pricePerUnit,
            location: listing.location,
            harvestDate: listing.harvestDate?.split("T")[0] || ""
        });

        setEditingId(listing.id);
        setMessage("");
    };

    const handleDelete = async (id) => {
        if (!window.confirm("Are you sure you want to delete this listing?")) {
            return;
        }

        try {
            await api.delete(`/Farmer/crop-listings/${id}`);
            setMessage("Crop listing deleted successfully!");
            fetchListings();
        } catch {
            setError("Unable to delete crop listing.");
        }
    };

    return (
        <div className="crop-page">
            <h1>My Crop Listings</h1>

            {message && <p className="success">{message}</p>}
            {error && <p className="error">{error}</p>}

            <form className="crop-form" onSubmit={handleSubmit}>
                <h2>{editingId ? "Edit Crop Listing" : "Add New Crop"}</h2>

                <input
                    name="cropName"
                    placeholder="Crop Name"
                    value={form.cropName}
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
                    name="pricePerUnit"
                    placeholder="Price Per Unit"
                    value={form.pricePerUnit}
                    onChange={handleChange}
                    min="0"
                    step="0.01"
                    required
                />

                <input
                    name="location"
                    placeholder="Location"
                    value={form.location}
                    onChange={handleChange}
                    required
                />

                <label>Harvest Date</label>

                <input
                    type="date"
                    name="harvestDate"
                    value={form.harvestDate}
                    onChange={handleChange}
                    required
                />

                <button type="submit">
                    {editingId ? "Update Listing" : "Add Listing"}
                </button>

                {editingId && (
                    <button
                        type="button"
                        onClick={() => {
                            setEditingId(null);
                            setForm(emptyForm);
                        }}
                    >
                        Cancel
                    </button>
                )}
            </form>

            <h2>My Listed Crops</h2>

            {listings.length === 0 && <p>No crop listings yet.</p>}

            <div className="crop-list">
                {listings.map((listing) => (
                    <div className="crop-card" key={listing.id}>
                        <h3>{listing.cropName}</h3>

                        <p>Quantity: {listing.quantity}</p>
                        <p>Price per unit: {listing.pricePerUnit}</p>
                        <p>Location: {listing.location}</p>
                        <p>Harvest Date: {listing.harvestDate?.split("T")[0]}</p>

                        <button onClick={() => handleEdit(listing)}>
                            Edit
                        </button>

                        <button onClick={() => handleDelete(listing.id)}>
                            Delete
                        </button>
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

export default CropListings;