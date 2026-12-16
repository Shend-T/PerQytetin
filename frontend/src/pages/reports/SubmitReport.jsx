import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../api";
import { useAuth } from "../../auth/AuthContext";
import "./Reports.css";

export default function SubmitReport() {
  const { user } = useAuth();
  const isCitizen = user?.roles?.includes("Citizen");
  const [categories, setCategories] = useState([]);
  const [categoryId, setCategoryId] = useState("");
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [photo, setPhoto] = useState(null);
  const [categoriesError, setCategoriesError] = useState("");
  const [categoriesLoading, setCategoriesLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [result, setResult] = useState(null);

  useEffect(() => {
    if (!isCitizen) {
      return;
    }

    api("/categories")
      .then((data) => {
        setCategories(data);
        setCategoriesError("");
      })
      .catch((err) => setCategoriesError(err.message))
      .finally(() => setCategoriesLoading(false));
  }, [isCitizen]);

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setResult(null);
    setSubmitting(true);

    const formData = new FormData();
    formData.append("Title", title);
    formData.append("Description", description);
    formData.append("CategoryId", categoryId);
    formData.append("photo", photo);

    try {
      const response = await api("/reports", { method: "POST", body: formData });
      setResult(response);
      event.target.reset();
      setTitle("");
      setDescription("");
      setCategoryId("");
      setPhoto(null);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  if (user === undefined) return <p>Duke u ngarkuar...</p>;

  if (!user) {
    return (
      <main className="page-content">
        <p>Duhet të kyçeni për të dorëzuar një raport.</p>
        <Link to="/login" className="button">Kyçu</Link>
      </main>
    );
  }

  if (!isCitizen) {
    return <main className="page-content">Vetëm qytetarët mund të dorëzojnë raporte.</main>;
  }

  return (
    <main className="page-content">
      <h1>Dorëzo një raport</h1>
      <p>Përshkruaj problemin e infrastrukturës dhe bashkëngjit një fotografi.</p>

      {categoriesLoading && <p>Duke ngarkuar kategoritë...</p>}
      {categoriesError && <p className="error" role="alert">{categoriesError}</p>}

      {!categoriesLoading && !categoriesError && (
        <form className="form-card" onSubmit={handleSubmit} aria-busy={submitting}>
          <div className="form-field">
            <label htmlFor="title">Titulli i problemit</label>
            <input
              id="title"
              name="title"
              type="text"
              value={title}
              onChange={(event) => setTitle(event.target.value)}
              maxLength={200}
              required
            />
          </div>

          <div className="form-field">
            <label htmlFor="description">Përshkrimi</label>
            <textarea
              id="description"
              name="description"
              rows={5}
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              maxLength={4000}
              required
            />
          </div>

          <div className="form-field">
            <label htmlFor="category">Kategoria</label>
            <select
              id="category"
              name="categoryId"
              value={categoryId}
              onChange={(event) => setCategoryId(event.target.value)}
              required
            >
              <option value="" disabled>Zgjidh kategorinë</option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
          </div>

          <div className="form-field">
            <label htmlFor="photo">Fotografia</label>
            <input
              id="photo"
              name="photo"
              type="file"
              accept=".jpg,.jpeg,.png,image/jpeg,image/png"
              aria-describedby="photo-hint"
              onChange={(event) => setPhoto(event.target.files[0] || null)}
              required
            />
            <small id="photo-hint">JPG ose PNG, maksimumi 5 MB.</small>
          </div>

          {error && <p className="error" role="alert">{error}</p>}
          <button type="submit" disabled={submitting}>
            {submitting ? "Duke dërguar..." : "Dorëzo raportin"}
          </button>
        </form>
      )}

      {result && (
        <section className="success" role="status">
          Raporti u dorëzua me sukses. Kodi i raportit: <strong>{result.referenceCode}</strong>
        </section>
      )}
    </main>
  );
}
