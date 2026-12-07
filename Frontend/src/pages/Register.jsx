import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import api from "../services/api";

function Register() {
    const [formData, setFormData] = useState({
        fullName: "",
        email: "",
        phoneNumber: "",
        password: "",
        address: ""
    });

    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const navigate = useNavigate();

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const handleRegister = async (e) => {
        e.preventDefault();

        try {
            await api.post("/Farmer/register", formData);

            setMessage("Registration successful!");

            setTimeout(() => {
                navigate("/login");
            }, 1500);
        } catch (err) {
            setError(
                err.response?.data?.message || "Registration failed."
            );
        }
    };

    return (
        <div>
            <h1>AgriConnect</h1>
            <h2>Farmer Registration</h2>

            <form onSubmit={handleRegister}>
                <input name="fullName" placeholder="Full Name"
                    value={formData.fullName} onChange={handleChange} required />

                <br /><br />

                <input name="email" type="email" placeholder="Email"
                    value={formData.email} onChange={handleChange} required />

                <br /><br />

                <input name="phoneNumber" placeholder="Phone Number"
                    value={formData.phoneNumber} onChange={handleChange} required />

                <br /><br />

                <input name="password" type="password" placeholder="Password"
                    value={formData.password} onChange={handleChange} required />

                <br /><br />

                <input name="address" placeholder="Address"
                    value={formData.address} onChange={handleChange} required />

                <br /><br />

                <button type="submit">Register</button>
            </form>

            {message && <p>{message}</p>}
            {error && <p>{error}</p>}

            <p>
                Already registered? <Link to="/login">Login</Link>
            </p>
        </div>
    );
}

export default Register;