import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../api";
import { useAuth } from "../../auth/AuthContext";
import "./Engagement.css";

const statusLabels = {
  Submitted: "Dorëzuar",
  InReview: "Në shqyrtim",
  Assigned: "Caktuar",
  InProgress: "Në punë",
  Resolved: "Zgjidhur",
  Rejected: "Refuzuar",
};

function formatDuration(value) {
  const match = /^(?:(\d+)\.)?(\d+):(\d+)/.exec(value ?? "");
  if (!match) return null;
  return `${Number(match[1] ?? 0)} d ${Number(match[2])} h`;
}

export default function Dashboard() {
  const { user } = useAuth();
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const canView = user?.roles?.some((role) => role === "Staff" || role === "Admin");

  useEffect(() => {
    if (!canView) return;

    api("/dashboard")
      .then(setData)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [canView]);

  if (user === undefined) return <main className="page-content">Duke ngarkuar...</main>;

  if (!user) {
    return (
      <main className="page-content">
        <p>
          Duhet të <Link to="/login">kyçeni</Link> për të parë panelin.
        </p>
      </main>
    );
  }

  if (!canView) {
    return (
      <main className="page-content">
        <p className="error" role="alert">Paneli është vetëm për stafin dhe administratorët.</p>
      </main>
    );
  }

  if (loading) return <main className="page-content">Duke ngarkuar panelin...</main>;

  if (error || !data) {
    return (
      <main className="page-content">
        <p className="error" role="alert">{error || "Paneli nuk u ngarkua."}</p>
      </main>
    );
  }

  const maxCategory = Math.max(1, ...data.countsByCategory.map((c) => c.count));
  const averageResolution = formatDuration(data.averageResolutionTime);

  return (
    <main className="page-content dashboard">
      <h1>Paneli</h1>

      <section>
        <h2>Raportet sipas statusit</h2>
        <div className="dashboard-tiles">
          {Object.keys(statusLabels).map((status) => (
            <div key={status} className="dashboard-tile">
              <span className="dashboard-number">{data.countsByStatus[status] ?? 0}</span>
              <span>{statusLabels[status]}</span>
            </div>
          ))}
        </div>
      </section>

      <section>
        <h2>Raportet sipas kategorisë</h2>
        {data.countsByCategory.length === 0 ? (
          <p>Nuk ka kategori aktive.</p>
        ) : (
          <ul className="dashboard-bars">
            {data.countsByCategory.map((category) => (
              <li key={category.categoryId}>
                <span className="dashboard-bar-label">{category.categoryName}</span>
                <span className="dashboard-bar-track">
                  <span
                    className="dashboard-bar"
                    style={{ width: `${(category.count / maxCategory) * 100}%` }}
                  />
                </span>
                <span className="dashboard-bar-count">{category.count}</span>
              </li>
            ))}
          </ul>
        )}
      </section>

      <section>
        <h2>Koha mesatare e zgjidhjes</h2>
        <p className="dashboard-number">
          {averageResolution ?? "Ende nuk ka raporte të zgjidhura"}
        </p>
      </section>
    </main>
  );
}
