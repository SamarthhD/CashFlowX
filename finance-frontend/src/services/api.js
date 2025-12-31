import axios from 'axios';

const API_BASE_URL = 'http://localhost:5038/api';

// Create axios instance
const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests if available
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auth APIs
export const authAPI = {
  register: (data) => api.post('/auth/register', data),
  login: (data) => api.post('/auth/login', data),
};

// Transaction APIs
export const transactionAPI = {
  getAll: (userId, params) => api.get(`/transactions?userId=${userId}`, { params }),
  getById: (id, userId) => api.get(`/transactions/${id}?userId=${userId}`),
  create: (userId, data) => api.post(`/transactions?userId=${userId}`, data),
  update: (id, userId, data) => api.put(`/transactions/${id}?userId=${userId}`, data),
  delete: (id, userId) => api.delete(`/transactions/${id}?userId=${userId}`),
};

// Category APIs
export const categoryAPI = {
  getAll: (userId) => api.get(`/categories?userId=${userId}`),
  create: (userId, data) => api.post(`/categories?userId=${userId}`, data),
  delete: (id, userId) => api.delete(`/categories/${id}?userId=${userId}`),
};

// Budget APIs
export const budgetAPI = {
  getAll: (userId, params) => api.get(`/budgets?userId=${userId}`, { params }),
  getById: (id, userId) => api.get(`/budgets/${id}?userId=${userId}`),
  create: (userId, data) => api.post(`/budgets?userId=${userId}`, data),
  update: (id, userId, data) => api.put(`/budgets/${id}?userId=${userId}`, data),
  delete: (id, userId) => api.delete(`/budgets/${id}?userId=${userId}`),
};

// Dashboard APIs
export const dashboardAPI = {
  getSummary: (userId, params) => api.get(`/dashboard/summary?userId=${userId}`, { params }),
  getCategoryBreakdown: (userId, params) => api.get(`/dashboard/category-breakdown?userId=${userId}`, { params }),
  getMonthlyTrends: (userId, params) => api.get(`/dashboard/monthly-trends?userId=${userId}`, { params }),
  getRecentTransactions: (userId, params) => api.get(`/dashboard/recent-transactions?userId=${userId}`, { params }),
};

export default api;