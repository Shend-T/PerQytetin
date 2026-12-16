import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { api } from "../../api";
import "./Reports.css";

const statusLabels = {
  Submitted: "Dorëzuar",
  InReview: "Në shqyrtim",
  Assigned: "Caktuar",
  InProgress: "Në punë",
  Resolved: "Zgjidhur",
  Rejected: "Refuzuar",
};

export default function PublicReports() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [categories, setCategories] = useState([]);
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const categoryId = searchParams.get("categoryId") || "";
  const status = searchParams.get("status") || "";
  const page = Math.max(Number(searchParams.get("page")) || 1, 1);
  const totalPages = data ? Math.max(1, Math.ceil(data.totalCount / 20)) : 1;

  useEffect(() => {
    api("/categories").then(setCategories).catch((err) => setError(err.message));
  }, []);

  useEffect(() => {
    const params = new URLSearchParams();
    if (categoryId) params.set("categoryId", categoryId);
    if (status) params.set("status", status);
    params.set("page", String(page));

    api(`/reports?${params.toString()}`)
      .then((result) => {
        setData(result);
        setError("");
      })
      .catch((err) => {
        setData(null);
        setError(err.message);
      })
      .finally(() => setLoading(false));
  }, [searchParams, page, categoryId, status]);

  function updateFilters(nextCategory, nextStatus) {
    const params = {};
    if (nextCategory) params.categoryId = nextCategory;
    if (nextStatus) params.status = nextStatus;
    setLoading(true);
    setSearchParams(params);
  }

  function updatePage(nextPage) {
    setLoading(true);
    setSearchParams({ categoryId, status, page: String(nextPage) });
  }

  return (
    <main className="page-content">
      <h1>Raportet publike</h1>

      <section className="filters" aria-label="Filtrat e raporteve">
        <div className="form-field">
          <label htmlFor="filter-category">Kategoria</label>
          <select
            id="filter-category"
            value={categoryId}
            onChange={(event) => updateFilters(event.target.value, status)}
          >
            <option value="">Të gjitha</option>
            {categories.map((category) => (
              <option key={category.id} value={category.id}>{category.name}</option>
            ))}
          </select>
        </div>

        <div className="form-field">
          <label htmlFor="filter-status">Statusi</label>
          <select
            id="filter-status"
            value={status}
            onChange={(event) => updateFilters(categoryId, event.target.value)}
          >
            <option value="">Të gjitha</option>
            {Object.entries(statusLabels).filter(([value]) => value !== "Rejected").map(([value, label]) => (
              <option key={value} value={value}>{label}</option>
            ))}
          </select>
        </div>

        {(categoryId || status) && (
          <button type="button" className="outline" onClick={() => updateFilters("", "")}>
            Hiq filtrat
          </button>
        )}
      </section>

      {loading && <p>Duke ngarkuar raportet...</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && data?.items.length === 0 && (
        <p>Nuk u gjet asnjë raport me këto filtra.</p>
      )}

      {data && data.items.length > 0 && (
        <>
          <p>{data.totalCount} raporte</p>
          <ul className="report-list">
            {data.items.map((report) => (
              <li key={report.id} className="report-card">
                <article>
                  <h2><Link to={`/reports/${report.referenceCode}`}>{report.title}</Link></h2>
                  <p className="report-meta">{report.referenceCode}</p>
                  <p>Kategoria: {report.categoryName}</p>
                  <p>Statusi: {statusLabels[report.status] || report.status}</p>
                  <p>Data: {new Date(report.createdAt).toLocaleDateString("sq-AL")}</p>
                </article>
              </li>
            ))}
          </ul>

          <nav className="pagination" aria-label="Pagination">
            <button
              type="button"
              className="outline"
              disabled={page <= 1}
              onClick={() => updatePage(page - 1)}
            >
              Faqja e mëparshme
            </button>
            <span>Faqja {page} nga {totalPages}</span>
            <button
              type="button"
              className="outline"
              disabled={page >= totalPages}
              onClick={() => updatePage(page + 1)}
            >
              Faqja tjetër
            </button>
          </nav>
        </>
      )}
    </main>
  );
}
