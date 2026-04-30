import api from './api';

export const driverApi = {
  // Admin Driver Management
  getAllDrivers: () => api.get('/gateway/admin/drivers'),
  getDriverById: (id) => api.get(`/gateway/admin/drivers/${id}`),
  createDriver: (data) => api.post('/gateway/admin/drivers', data),
  updateDriver: (id, data) => api.put(`/gateway/admin/drivers/${id}`, data),
  deleteDriver: (id) => api.delete(`/gateway/admin/drivers/${id}`),
  
  // Driver Assignment
  assignDriver: (shipmentId, driverId) => api.post('/gateway/admin/drivers/assign', { shipmentId, driverId }),
  unassignDriver: (shipmentId) => api.delete(`/gateway/admin/drivers/unassign/${shipmentId}`),
  
  // Customer View
  getShipmentDriver: (shipmentId) => api.get(`/gateway/driver/shipment/${shipmentId}`)
};
