import { useEffect, useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import api from "../services/api";

function Dashboard() {
    const [dashboard, setDashboard] = useState(null);
    const [error, setError] = useState("");
    const navigate = useNavigate();

    useEffect(() => {
        const token = localStorage.getItem("token");

        if (!token) {
            navigate("/login");
            return;
        }

        const fetchDashboard = async () => {
            try {
                const response = await api.get("/Farmer/dashboard");
                setDashboard(response.data);
            } catch (err) {
                setError("Unable to load dashboard.");
            }
        };

        fetchDashboard();
    }, [navigate]);

    const handleLogout = () => {
        localStorage.removeItem("token");
        localStorage.removeItem("farmerId");
        localStorage.removeItem("farmerName");

        navigate("/login");
    };

    if (error) return <h2>{error}</h2>;

    if (!dashboard) return <h2>Loading dashboard...</h2>;

    return (
        <div className="dashboard">

            <header>
                <h1>AgriConnect</h1>

                <button onClick={handleLogout}>
                    Logout
                </button>
            </header>

            <main>
                <h2>Farmer Dashboard</h2>

                <h3>
                    Welcome, {dashboard.farmerName}!
                </h3>

                <p>Manage your agricultural activities here.</p>

                <div className="dashboard-cards">

                    <div className="card">
                        <h3>Supply Requests</h3>
                        <h1>{dashboard.totalSupplyRequests}</h1>
                        <p>Total requests submitted</p>
                    </div>

                    <div className="card">
                        <h3>Crop Listings</h3>
                        <h1>{dashboard.totalCropListings}</h1>
                        <p>Total crops listed</p>
                    </div>

                    <div className="card">
                        <h3>Orders</h3>
                        <h1>{dashboard.totalOrders}</h1>
                        <p>Total orders placed</p>
                    </div>

                </div>

                <div className="dashboard-navigation">

                    <Link to="/profile">My Profile</Link>

                    <Link to="/supply-requests">
                        Supply Requests
                    </Link>

                    <Link to="/crop-listings">
                        Crop Listings
                    </Link>

                    <Link to="/orders">My Orders</Link>

                </div>
            </main>

        </div>
    );
}

export default Dashboard;