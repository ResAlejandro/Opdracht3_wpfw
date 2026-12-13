// Fout met de statuscode en de veldfouten van de API erbij
export class ApiError extends Error {
  constructor(message, status, errors = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.errors = errors;
  }
}


// Het antwoord kan JSON, gewone tekst of leeg zijn
async function readBody(result) {
  if (result.status === 204) return null;
  const text = await result.text();
  if (!text) return null;
  try {
    return JSON.parse(text);
  } catch {
    return text;
  }
}


// Enige plek waar fetch wordt aangeroepen. Alle API-bestanden gaan hierdoor.
export async function apiRequest(path, { body, ...options } = {}) {
  const method = (options.method ?? "GET").toUpperCase();
  const headers = { ...options.headers };

  // Bij elke schrijfactie (POST, PUT, DELETE) eerst een vers CSRF-token ophalen.
  // Het token hoort bij de huidige gebruiker en gaat mee in de header.
  // De csrf-aanroep zelf is een GET, dus dit levert geen oneindige lus op.
  if (method !== "GET" && method !== "HEAD") {
    const { token } = await apiRequest("/security/csrf");
    headers["X-CSRF-TOKEN"] = token;
  }

  // Bij een body sturen we JSON mee, tenzij de aanroeper zelf een Content-Type heeft gezet
  if (body !== undefined && headers["Content-Type"] === undefined) {
    headers["Content-Type"] = "application/json";
  }


  // credentials: "include" zorgt dat de browser de cookies meestuurt
  const request = { ...options, credentials: "include", headers };
  if (body !== undefined) {
    request.body = JSON.stringify(body);
  }


  const result = await fetch(`/api${path}`, request);
  const details = await readBody(result);


  if (!result.ok) {
    // Standaardteksten voor als de server geen bruikbare melding meestuurt
    const fallbacks = {
      400: "400: Controleer de invoer.",
      401: "401: Niet ingelogd.",
      403: "403: Onvoldoende rechten, log in als een editor of admin",
      404: "404: Niet gevonden.",
      409: "409: Dit bestaat al."
    };


    let message;
    let errors = {};
    if (typeof details === "string") {
      message = details;                                  // tekst van controller
    } else if (Array.isArray(details)) {
      message = details.map((e) => e.description).join(" "); // Identity-fouten
    } else if (details) {
      errors = details.errors ?? {};                      // validatiefouten per veld
      // Eerst de veldfouten samenvoegen, anders message of title van de API
      message =
        Object.values(errors).flat().join(" ") || details.message || details.title;
    }
    throw new ApiError(message ?? fallbacks[result.status] ?? `HTTP ${result.status}`, result.status, errors);
  }


  return details;
}