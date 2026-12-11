import { apiRequest } from "./client.js";

export const getProjects = (signal) => apiRequest("/Project/GetAll", { signal });
export const getProject = (id, signal) => apiRequest(`/Project/Get/${id}`, { signal });

export const createProject = (project) =>
  apiRequest("/Project/Add", { method: "POST", body: project });

export const updateProject = (id, project) =>
  apiRequest(`/Project/Update/${id}`, { method: "PUT", body: { ...project, id } });

export const deleteProject = (id) =>
  apiRequest(`/Project/Delete/${id}`, { method: "DELETE" });