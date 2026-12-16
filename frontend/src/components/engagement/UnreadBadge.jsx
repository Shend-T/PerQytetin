import { useEffect, useState } from "react";
import { Link, useLocation } from "react-router-dom";
import { api } from "../../api";
import { useAuth } from "../../auth/AuthContext";
import { onNotificationsChanged } from "./notificationEvents";
import "./EngagementComponents.css";

const REFRESH_MS = 60_000;

export default function UnreadBadge() {
  const { user } = useAuth();
  const location = useLocation();
  const [count, setCount] = useState(0);

  useEffect(() => {
    if (!user) return;

    let active = true;
    const load = () =>
      api("/notifications/unread-count")
        .then((result) => active && setCount(result.count))
        .catch(() => {});

    load();
    const timer = setInterval(load, REFRESH_MS);
    const unsubscribe = onNotificationsChanged(load);

    return () => {
      active = false;
      clearInterval(timer);
      unsubscribe();
    };
  }, [user, location.pathname]);

  if (!user) return null;

  return (
    <Link to="/notifications" className="unread-link">
      Njoftimet
      {count > 0 && (
        <span className="unread-badge" aria-label={`${count} njoftime të palexuara`}>
          {count > 99 ? "99+" : count}
        </span>
      )}
    </Link>
  );
}
