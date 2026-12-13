import { useEffect, useState } from "react";

export default function ProjectForm({ project, onSave, onCancel, busy }) {
  // Bewaar de invoervelden en de validatiemelding in state.
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [category, setCategory] = useState("");
  const [githuburl, setGithuburl] = useState("");
  const [date, setDate] = useState("");
  const [error, setError] = useState("");
  // Vul bij wijzigen de gekozen project in. Maak bij toevoegen de velden leeg.
  useEffect(() => {
    setTitle(project?.title ?? "");
    setDescription(project?.description ?? "");
    setCategory(project?.category ?? "");
    setGithuburl(project?.gitHubUrl ?? "");
    setDate(project?.date?.slice(0, 10) ?? "");
    setError("");
  }, [project]);

  // Voorkom herladen, controleer de invoer en geef titel en numeriek jaar door aan de ouder.
  async function submit(event) {
    event.preventDefault();
    if (title.trim().length < 2) {
      setError("Titel moet minimaal 2 tekens hebben.");
      return;
    }
    //Op basis van de eerste 10tekens (YYYY-mm-dd) in mijn datetime wil ik controleren of de datum in de toekomst ligt. Als dat zo is, geef ik een foutmelding.
   const today = new Date().toISOString().slice(0, 10);
if (date > today) {
  setError("De datum mag niet in de toekomst liggen.");
  return;
}
    setError("");
    await onSave({ title: title.trim(), description: description.trim(), category: category.trim(), gitHubUrl: githuburl.trim(), date: date.trim() });
  }
  // Koppel ieder veld aan state en verbind verzenden met submit. Blokkeer de knoppen tijdens opslaan.
  return <form onSubmit={submit} className="form-card">
    <h3>{project ? "Project wijzigen" : "Project toevoegen"}</h3>
    <label htmlFor="title">Titel</label>
    <input id="title" value={title} onChange={e => setTitle(e.target.value)}
      minLength="2" maxLength="150"  disabled={busy} />

    <label htmlFor="description">Beschrijving</label>
    <textarea id="description" value={description} onChange={e => setDescription(e.target.value)}
      maxLength="500"  disabled={busy} />

    <label htmlFor="category">Categorie</label>
    <input id="category" value={category} onChange={e => setCategory(e.target.value)}
      maxLength="100"  disabled={busy} />

    <label htmlFor="githuburl">GitHub URL</label>
    <input id="githuburl" type="url" value={githuburl} onChange={e => setGithuburl(e.target.value)}
      maxLength="200"  disabled={busy} />
      
    <label htmlFor="date">Datum</label>
    <input id="date" type="date" value={date} onChange={e => setDate(e.target.value)}
       disabled={busy} max={new Date().toISOString().slice(0, 10)} />
   
    {error && <p role="alert">{error}</p>}
    <div className="actions">
      <button className="btn-primary" type="submit" disabled={busy}>{busy ? "Bezig…" : "Opslaan"}</button>
      <button className="btn-secondary" type="button" onClick={onCancel} disabled={busy}>Annuleren</button>
    </div>
  </form>;
}
