import { useEffect, useState } from "react";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { api } from "../../api";
import { useAuth } from "../../auth/AuthContext";
import { notifyNotificationsChanged } from "../../components/engagement/notificationEvents";
import "./Engagement.css";

export default function Notifications() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [searchParams, setSearchParams] = useSearchParams();
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const page = Math.max(Number(searchParams.get("page")) || 1, 1);
  const totalPages = data ? Math.max(1, Math.ceil(data.totalCount / data.pageSize)) : 1;
  const hasUnread = data?.items.some((n) => !n.isRead);

  useEffect(() => {
    if (!user) return;

    api(`/notifications?page=${page}`)
      .then((result) => {
        setData(result);
        setError("");
      })
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [user, page]);

  async function openNotification(notification) {
    if (!notification.isRead) {
      await api(`/notifications/${notification.id}/read`, { method: "PATCH" }).catch(() => {});
      notifyNotificationsChanged();
    }
    navigate(`/reports/${notification.reportReferenceCode}`);
  }

  async function markAllRead() {
    try {
      await api("/notifications/read-all", { method: "PATCH" });
      setData((current) => ({
        ...current,
        items: current.items.map((n) => ({ ...n, isRead: true })),
      }));
      notifyNotificationsChanged();
    } catch (err) {
      setError(err.message);
    }
  }

  function goToPage(nextPage) {
    setLoading(true);
    setSearchParams({ page: String(nextPage) });
  }

  if (user === undefined) return <main className="page-content">Duke ngarkuar...</main>;

  if (!user) {
    return (
      <main className="page-content">
        <p>
          Duhet të <Link to="/login">kyçeni</Link> për të parë njoftimet.
        </p>
      </main>
    );
  }

  return (
    <main className="page-content">
      <div className="engagement-header">
        <h1>Njoftimet</h1>
        {hasUnread && (
          <button type="button" onClick={markAllRead}>
            Shëno të gjitha si të lexuara
          </button>
        )}
      </div>

      {error && <p className="error" role="alert">{error}</p>}

      {loading ? (
        <p>Duke ngarkuar njoftimet...</p>
      ) : !data || data.items.length === 0 ? (
        <p>Nuk keni ende njoftime.</p>
      ) : (
        <ul className="notification-list">
          {data.items.map((n) => (
            <li key={n.id}>
              <button
                type="button"
                className={`notification-item ${n.isRead ? "is-read" : "is-unread"}`}
                onClick={() => openNotification(n)}
              >
                <span className="notification-message">{n.message}</span>
                <span className="notification-date">
                  {new Date(n.createdAt).toLocaleString("sq-AL")}
                </span>
              </button>
            </li>
          ))}
        </ul>
      )}

      {totalPages > 1 && (
        <div className="engagement-pagination">
          <button type="button" disabled={page <= 1} onClick={() => goToPage(page - 1)}>
            Mbrapa
          </button>
          <span>
            Faqja {page} nga {totalPages}
          </span>
          <button type="button" disabled={page >= totalPages} onClick={() => goToPage(page + 1)}>
            Para
          </button>
        </div>
      )}
    </main>
  );
}
