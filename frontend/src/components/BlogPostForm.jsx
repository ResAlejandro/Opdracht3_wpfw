import { useEffect, useState } from "react";

export default function BlogPostForm({ blogpost, onSave, onCancel, busy }) {
  // Bewaar de invoervelden en de validatiemelding in state.
  const [title, setTitle] = useState("");
  const [text, setText] = useState("");
  const [publicationDate, setPublicationDate] = useState("");
  const [error, setError] = useState("");
  // Vul bij wijzigen de gekozen blogpost in. Maak bij toevoegen de velden leeg.
  useEffect(() => {
    setTitle(blogpost?.title ?? "");
    setText(blogpost?.text ?? "");
    setPublicationDate(blogpost?.publicationDate?.slice(0, 10) ?? "");
    setError("");
  }, [blogpost]);

  // Voorkom herladen, controleer de invoer en geef titel en numeriek jaar door aan de ouder.
  async function submit(event) {
    event.preventDefault();
    if (title.trim().length < 2) {
      setError("Titel moet minimaal 2 tekens hebben.");
      return;
    }
    //Op basis van de eerste 10tekens (YYYY-mm-dd) in mijn datetime wil ik controleren of de datum in de toekomst ligt. Als dat zo is, geef ik een foutmelding.
   const today = new Date().toISOString().slice(0, 10);
if (publicationDate > today) {
  setError("De datum mag niet in de toekomst liggen.");
  return;
}
    setError("");
    await onSave({ title: title.trim(), text: text.trim(), publicationDate: publicationDate.trim() });
  }
  // Koppel ieder veld aan state en verbind verzenden met submit. Blokkeer de knoppen tijdens opslaan.
  return <form onSubmit={submit} className="form-card">
    <h3>{blogpost ? "Blogpost wijzigen" : "Blogpost toevoegen"}</h3>
    <label htmlFor="title">Titel</label>
    <input id="title" value={title} onChange={e => setTitle(e.target.value)}
      minLength="2" maxLength="150" required disabled={busy} />
    
    <label htmlFor="text">Tekst</label>
    <textarea id="text" value={text} onChange={e => setText(e.target.value)}
      minLength="10" maxLength="500" required disabled={busy} />

    <label htmlFor="publicationDate">Publicatiedatum</label>
    <input id="publicationDate" type="date" value={publicationDate} onChange={e => setPublicationDate(e.target.value)}
      required disabled={busy} max={new Date().toISOString().slice(0, 10)} />
   
    {error && <p role="alert">{error}</p>}
    <div className="actions">
      <button className="btn-primary" type="submit" disabled={busy}>{busy ? "Bezig…" : "Opslaan"}</button>
      <button className="btn-secondary" type="button" onClick={onCancel} disabled={busy}>Annuleren</button>
    </div>
  </form>;
}
