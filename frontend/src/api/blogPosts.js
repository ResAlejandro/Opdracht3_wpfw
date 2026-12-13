import { apiRequest } from "./client.js";

export const getBlogPosts = (signal) => apiRequest("/BlogPost/GetAll", { signal });
export const getBlogPost = (id, signal) => apiRequest(`/BlogPost/Get/${id}`, { signal });

export const createBlogPost = (post) =>
  apiRequest("/BlogPost/Add", { method: "POST", body: post });

export const updateBlogPost = (id, post) =>
  apiRequest(`/BlogPost/Update/${id}`, { method: "PUT", body: { ...post, id } });

export const deleteBlogPost = (id) =>
  apiRequest(`/BlogPost/Delete/${id}`, { method: "DELETE" });