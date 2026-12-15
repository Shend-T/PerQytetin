import { Link } from "react-router-dom";
import { useAuth } from "../../auth/AuthContext";
import "./Home.css";

export default function Home() {
  const { user, logout } = useAuth();

  if (user === undefined) return <p className="center">Duke u ngarkuar...</p>;

  return (
    <div className="center">
      <h1>PerQytetin</h1>
      {user ? (
        <>
          <p>
            Mir se vini, <b>{user.fullName}</b>
          </p>
          <button onClick={logout}>Dil</button>
        </>
      ) : (
        <div className="links">
          <Link to="/login" className="button">
            Kycu
          </Link>
          <Link to="/register" className="button outline">
            Regjistrohu
          </Link>
        </div>
      )}
    </div>
  );
}
