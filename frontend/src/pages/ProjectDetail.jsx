import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getProject } from "../api/projects";

export default function ProjectDetail() {
  const { id } = useParams();
  // key={id}: bij een ander id start React een nieuwe component met lege state
  return <ProjectDetailContent key={id} id={id} />;
}

function ProjectDetailContent({ id }) {
  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    getProject(id, controller.signal)
      .then(setProject)
      .catch((error) => {
        if (error.name !== "AbortError") setError(error);
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [id]);

  if (loading) return <p role="status">Project laden…</p>;
  if (error?.status === 404) return <p role="alert">Dit project bestaat niet.</p>;
  if (error) return <p role="alert">Project kon niet worden geladen: {error.message}</p>;

  return (
    <article>
      <h1>{project.title}</h1>
      <p>{project.description}</p>
      <p>Categorie: {project.category}</p>
      <p>Datum: {new Date(project.date).toLocaleDateString("nl-NL")}</p>
      <p>Url: <a href={project.gitHubUrl}>{project.gitHubUrl}</a></p>
      <br />
      <Link to="/projects">← Terug naar overzicht</Link>
    </article>
  );
}