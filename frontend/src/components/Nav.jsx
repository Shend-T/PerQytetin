import { Link } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";

export default function Nav() {
  const { user } = useAuth();

  return (
    <nav className="main-nav" aria-label="Main navigation">
      <Link to="/">PerQytetin</Link>
      <Link to="/reports">Raportet</Link>
      {user?.roles?.includes("Citizen") && <Link to="/reports/new">Dorëzo raport</Link>}
      {!user && (
        <>
          <Link to="/login">Kyçu</Link>
          <Link to="/register">Regjistrohu</Link>
        </>
      )}
    </nav>
  );
}
