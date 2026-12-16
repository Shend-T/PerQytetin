import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../api";
import { useAuth } from "../../auth/AuthContext";
import "./EngagementComponents.css";

export default function SubscribeButton({ reportId }) {
  const { user } = useAuth();
  const [subscribed, setSubscribed] = useState(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!user || !reportId) return;

    api(`/reports/${reportId}/subscription`)
      .then((result) => setSubscribed(result.subscribed))
      .catch((err) => setError(err.message));
  }, [user, reportId]);

  async function toggle() {
    setBusy(true);
    setError("");
    try {
      await api(`/reports/${reportId}/subscription`, {
        method: subscribed ? "DELETE" : "POST",
      });
      setSubscribed(!subscribed);
    } catch (err) {
      setError(err.message === "ReportNotFound" ? "Ky raport nuk mund të ndiqet." : err.message);
    } finally {
      setBusy(false);
    }
  }

  if (user === undefined) return null;

  if (!user) {
    return (
      <div className="subscribe">
        <button type="button" disabled>
          Ndiq
        </button>
        <Link to="/login">Kyçu për të ndjekur</Link>
      </div>
    );
  }

  return (
    <div className="subscribe">
      <button
        type="button"
        className={subscribed ? "subscribe-active" : undefined}
        disabled={busy || subscribed === null}
        onClick={toggle}
      >
        {subscribed ? "Mos ndiq" : "Ndiq"}
      </button>
      {error && <span className="error" role="alert">{error}</span>}
    </div>
  );
}
