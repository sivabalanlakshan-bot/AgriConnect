import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import api from "../services/api";

function Login() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const navigate = useNavigate();

    const handleLogin = async (e) => {
        e.preventDefault();

        try {
            const response = await api.post("/Farmer/login", {
                email,
                password
            });

            localStorage.setItem("token", response.data.token);
            localStorage.setItem("farmerId", response.data.farmerId);
            localStorage.setItem("farmerName", response.data.fullName);

            navigate("/dashboard");
        } catch (err) {
            setError(
                err.response?.data?.message || "Invalid email or password."
            );
        }
    };

    return (
        <div>
            <h1>AgriConnect</h1>
            <h2>Farmer Login</h2>

            <form onSubmit={handleLogin}>
                <input
                    type="email"
                    placeholder="Email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                />

                <br /><br />

                <input
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                />

                <br /><br />

                <button type="submit">Login</button>
            </form>

            {error && <p>{error}</p>}

            <p>
                Don't have an account? <Link to="/register">Register</Link>
            </p>
        </div>
    );
}

export default Login;