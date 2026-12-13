import { useEffect, useState } from "react";
import ProjectCard from "../components/ProjectCard.jsx";
import ProjectForm from "../components/ProjectForm.jsx";
import { useAuth } from "../auth/AuthContext.jsx";
import { getProjects, createProject, updateProject, deleteProject } from "../api/projects.js";

export default function ProjectList() {
  // Lees de schrijfrechten en houd projecten, laadstatus, formulier en meldingen bij in React-state.
  const { canEdit } = useAuth();
  const [projects, setProjects] = useState([]);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [editing, setEditing] = useState(undefined);
  const [busy, setBusy] = useState(false);

  const showButton = true; // Om knop add,create en delete te tonen voor test mogelijkheden
  // Haal projecten op. Sla een geannuleerd antwoord over. Bewaar de lijst en kies success of empty.
  async function loadProjects(signal) {
    const data = await getProjects(signal);
    if (signal?.aborted) {
      return;
    }
    setProjects(data);
    if (data.length > 0) {
      setStatus("success");
    } else {
      setStatus("empty");
    }
  }
  // Start het ophalen na de eerste render. Toon echte fouten en annuleer bij opruimen.
  useEffect(() => {
    const controller = new AbortController();
    loadProjects(controller.signal).catch((error) => {
      if (error.name !== "AbortError") {
        setError(error.message);
        setStatus("error");
      }
    });
    return () => {
      controller.abort();
    };
  }, []);

  // Als editing een project is: wijzig die. Anders: voeg toe. Sluit bij succes het formulier en laad de lijst opnieuw.
  async function saveProject(project) {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      if (editing) {
        // editing bevat een bestaande project met een id: wijzigen (PUT).
        await updateProject(editing.id, project);
      } else {
        // editing is null: een nieuwe project toevoegen (POST).
        await createProject(project);
      }

      // Beide paden komen hier weer samen.
      setEditing(undefined);
      await loadProjects();
      setMessage("Project opgeslagen.");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }
  // Vraag bevestiging, verwijder op id en laad de lijst opnieuw. Toon de uitkomst.
  async function removeProject(project) {
    if (!window.confirm(`Weet je zeker dat je project '${project.title}' wilt verwijderen?`)) {
      return;
    }
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await deleteProject(project.id);
      await loadProjects();
      setMessage("Project verwijderd.");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  // Toon de laadstatus en meldingen. Toon per project een kaart en, bij schrijfrechten, beheerknoppen.
  return (
    <section aria-label="projects">
      
      {message && <p role="status" className="success">{message}</p>}
      {error && <p role="alert">{error}</p>}

      {showButton && (
        <>
          <button
            className="btn-primary mb-7"
            onClick={() => setEditing(null)}
            disabled={busy}
          >
            Nieuwe project toevoegen
          </button>

          {/* undefined = formulier dicht; null = nieuwe project; object = wijzigen */}
          {editing !== undefined && (
            <ProjectForm
              project={editing}
              onSave={saveProject}
              onCancel={() => setEditing(undefined)}
              busy={busy}
            />
          )}
        </>
      )}

      {status === "loading" && <p role="status">projects laden…</p>}
      {status === "error" && <p>De lijst is niet beschikbaar.</p>}
      {status === "empty" && <p>Er zijn nog geen projects.</p>}

      {status === "success" && (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {projects.map((project) => (
            <div key={project.id} className="grid content-start gap-2">
              <ProjectCard project={project} />

              {showButton && (
                <div className="actions">
                  <button
                    className="btn-secondary"
                    onClick={() => setEditing(project)}
                    disabled={busy}
                  >
                    Wijzigen
                  </button>
                  <button
                    className="btn-secondary"
                    onClick={() => removeProject(project)}
                    disabled={busy}
                  >
                    Verwijderen
                  </button>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </section>
  );
}
