
import Profile from "./pages/Profile";
import SupplyRequests from "./pages/SupplyRequests";
import {
    BrowserRouter,
    Routes,
    Route,
    Navigate
} from "react-router-dom";

import Login from "./pages/Login";
import Register from "./pages/Register";
import Dashboard from "./pages/Dashboard";
import CropListings from "./pages/CropListings";
import Orders from "./pages/Orders";

function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/orders" element={<Orders />} />
                <Route path="/crop-listings" element={<CropListings />} />
                <Route
    path="/supply-requests"
    element={<SupplyRequests />}
/>

                <Route path="/profile" element={<Profile />} />

                <Route
                    path="/"
                    element={<Navigate to="/login" />}
                />

                <Route
                    path="/login"
                    element={<Login />}
                />

                <Route
                    path="/register"
                    element={<Register />}
                />

                <Route
                    path="/dashboard"
                    element={<Dashboard />}
                />

            </Routes>
        </BrowserRouter>
    );
}

export default App;