import { Link } from 'react-router-dom';
import { getProjects } from '../api/projects';
import { useEffect, useState } from 'react';

export default function ProjectList() {
 const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    getProjects(controller.signal)
      .then(setProjects)
      .catch((error) => {
        if (error.name !== "AbortError") setError(error);
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, []);

  if (loading) return <p role="status">Projecten laden…</p>;
  if (error) return <p role="alert">Projecten konden niet worden geladen: {error.message}</p>;
  if (projects.length === 0) return <p>Er zijn nog geen projecten.</p>;

  return (
    <section>
      
      <ul>
        {projects.map((p) => (
          <li key={p.id}>
            <Link to={`/projects/${p.id}`}>{p.title}</Link> <br />({p.category})
          </li>
        ))}
      </ul>
    </section>
  );
}