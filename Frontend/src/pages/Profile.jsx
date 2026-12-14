
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function Profile() {
    const [profile, setProfile] = useState({
        fullName: "",
        email: "",
        phoneNumber: "",
        address: ""
    });

    const [editing, setEditing] = useState(false);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(true);

    const navigate = useNavigate();

    const fetchProfile = async () => {
        try {
            const response = await api.get("/Farmer/profile");
            setProfile(response.data);
            setError("");
        } catch (err) {
            setError("Unable to load profile.");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (!localStorage.getItem("token")) {
            navigate("/login");
            return;
        }

        fetchProfile();
    }, []);

    const handleChange = (e) => {
        setProfile(previous => ({
            ...previous,
            [e.target.name]: e.target.value
        }));
    };

    const handleUpdate = async () => {
        try {
            const response = await api.put("/Farmer/profile", {
                fullName: profile.fullName,
                phoneNumber: profile.phoneNumber,
                address: profile.address
            });

            setProfile(response.data);

            localStorage.setItem(
                "farmerName",
                response.data.fullName
            );

            setMessage("Profile updated successfully!");
            setError("");
            setEditing(false);

        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Profile update failed."
            );
        }
    };

    const handleCancel = () => {
        setEditing(false);
        setMessage("");
        fetchProfile();
    };

    if (loading) {
        return <h2>Loading profile...</h2>;
    }

    return (
        <div className="profile-page">

            <h1>My Profile</h1>

            {message && <p className="success">{message}</p>}
            {error && <p className="error">{error}</p>}

            <label>Full Name</label>
            <input
                name="fullName"
                value={profile.fullName}
                onChange={handleChange}
                disabled={!editing}
            />

            <label>Email</label>
            <input
                value={profile.email}
                disabled
            />

            <label>Phone Number</label>
            <input
                name="phoneNumber"
                value={profile.phoneNumber}
                onChange={handleChange}
                disabled={!editing}
            />

            <label>Address</label>
            <input
                name="address"
                value={profile.address}
                onChange={handleChange}
                disabled={!editing}
            />

            <div className="profile-buttons">

                {!editing ? (
                    <button
                        type="button"
                        onClick={() => {
                            setMessage("");
                            setEditing(true);
                        }}
                    >
                        Edit Profile
                    </button>
                ) : (
                    <>
                        <button
                            type="button"
                            onClick={handleUpdate}
                        >
                            Save Changes
                        </button>

                        <button
                            type="button"
                            onClick={handleCancel}
                        >
                            Cancel
                        </button>
                    </>
                )}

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

export default Profile;
