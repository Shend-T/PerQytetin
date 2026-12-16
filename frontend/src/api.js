export async function api(path, { method = "GET", body } = {}) {
  const isFormData = body instanceof FormData;
  const res = await fetch(`/api${path}`, {
    method,
    credentials: "include",
    headers: isFormData
      ? undefined
      : body
        ? { "Content-Type": "application/json" }
        : undefined,
    body: isFormData ? body : body ? JSON.stringify(body) : undefined,
  });

  if (res.status === 204) return null;
  const data = await res.json().catch(() => null);

  if (!res.ok) {
    const message =
      data?.error ?? data?.errors?.join(" ") ?? `Gabim (${res.status})`;

    throw new Error(message);
  }
  return data;
}
