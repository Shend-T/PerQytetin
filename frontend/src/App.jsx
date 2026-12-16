import { Route, Routes } from "react-router-dom";
import Home from "./pages/Home/Home";
import Login from "./pages/Auth/Login";
import Register from "./pages/Auth/Register";
import SubmitReport from "./pages/reports/SubmitReport";
import PublicReports from "./pages/reports/PublicReports";
import ReportDetails from "./pages/reports/ReportDetails";
import Nav from "./components/Nav";
import "./App.css";

export default function App() {
  return (
    <>
      <Nav />
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/reports/new" element={<SubmitReport />} />
        <Route path="/reports" element={<PublicReports />} />
        <Route path="/reports/:referenceCode" element={<ReportDetails />} />
      </Routes>
    </>
  );
}
