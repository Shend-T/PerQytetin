import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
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

export default function ReportDetails() {
  const { referenceCode } = useParams();
  const [report, setReport] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    api(`/reports/${referenceCode}`)
      .then(setReport)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [referenceCode]);

  if (loading) return <main className="page-content">Duke ngarkuar raportin...</main>;

  if (error || !report) {
    return (
      <main className="page-content">
        <Link to="/reports">Kthehu te raportet</Link>
        <p className="error" role="alert">{error || "Raporti nuk u gjet."}</p>
      </main>
    );
  }

  return (
    <main className="page-content report-details">
      <Link to="/reports">Kthehu te raportet</Link>
      <h1>{report.title}</h1>
      <p className="report-meta">{report.referenceCode}</p>
      <dl>
        <div><dt>Statusi:</dt><dd>{statusLabels[report.status] || report.status}</dd></div>
        <div><dt>Kategoria:</dt><dd>{report.categoryName}</dd></div>
        <div><dt>Data:</dt><dd>{new Date(report.createdAt).toLocaleString("sq-AL")}</dd></div>
      </dl>
      <p className="report-description">{report.description}</p>
      {report.photoUrl && (
        <img
          className="report-photo"
          src={report.photoUrl}
          alt={`Foto e raportit ${report.referenceCode}`}
        />
      )}
    </main>
  );
}
