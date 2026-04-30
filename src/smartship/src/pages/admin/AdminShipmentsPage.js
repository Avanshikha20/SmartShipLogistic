import React, { useEffect, useState } from 'react';
import api from '../../services/api';
import { driverApi } from '../../services/driverApi';

const STATUS_CLASS = {
  Delivered: 'delivered', InTransit: 'intransit', Delayed: 'delayed',
  Booked: 'booked', Exception: 'exception', Draft: 'booked',
  Packed: 'booked', AtHub: 'intransit', OutForDelivery: 'intransit', PickedUp: 'delivered',
};

/**
 * AdminShipmentsPage — all shipments across all users.
 * Uses /gateway/admin/shipments/all (Admin role required).
 */
const AdminShipmentsPage = () => {
  const [shipments, setShipments] = useState([]);
  const [hubs, setHubs]           = useState([]);
  const [loading, setLoading]     = useState(true);
  const [filter, setFilter]       = useState('');
  
  // Driver Assignment Modal State
  const [showDriverModal, setShowDriverModal] = useState(false);
  const [selectedShipmentId, setSelectedShipmentId] = useState(null);
  const [drivers, setDrivers] = useState([]);
  const [assignedDriver, setAssignedDriver] = useState(null);
  const [modalLoading, setModalLoading] = useState(false);

  useEffect(() => {
    Promise.all([
      api.get('/gateway/admin/shipments/all'),
      api.get('/gateway/admin/hubs')
    ])
      .then(([shipmentsRes, hubsRes]) => {
        setShipments(shipmentsRes.data ?? []);
        setHubs(hubsRes.data ?? []);
      })
      .catch(() => {
        setShipments([]);
        setHubs([]);
      })
      .finally(() => setLoading(false));
  }, []);

  const handleHubChange = async (shipmentId, hubId) => {
    try {
      await api.put(`/gateway/admin/shipments/${shipmentId}/hub`, { hubId: hubId || null });
      setShipments(shipments.map(s => s.id === shipmentId ? { ...s, assignedHubId: hubId || null } : s));
    } catch (err) {
      console.error(err);
      alert('Failed to update assigned hub.');
    }
  };

  const openDriverModal = async (shipmentId) => {
    setSelectedShipmentId(shipmentId);
    setShowDriverModal(true);
    setModalLoading(true);
    setAssignedDriver(null);
    
    try {
      // Load all drivers to select from
      const driversRes = await driverApi.getAllDrivers();
      setDrivers(driversRes.data || []);
      
      // Check if current shipment has a driver assigned
      try {
        const assignedRes = await driverApi.getShipmentDriver(shipmentId);
        setAssignedDriver(assignedRes.data);
      } catch (err) {
        // 404 means no driver assigned
        if (err.response?.status !== 404) {
          console.error('Error fetching assigned driver:', err);
        }
      }
    } catch (err) {
      console.error('Error loading drivers:', err);
      alert('Failed to load drivers.');
    } finally {
      setModalLoading(false);
    }
  };

  const handleAssignDriver = async (driverId) => {
    if (!driverId) return;
    try {
      setModalLoading(true);
      await driverApi.assignDriver(selectedShipmentId, driverId);
      // Reload assignment
      const assignedRes = await driverApi.getShipmentDriver(selectedShipmentId);
      setAssignedDriver(assignedRes.data);
      alert('Driver assigned successfully! Customer has been notified.');
    } catch (err) {
      console.error(err);
      alert('Failed to assign driver.');
    } finally {
      setModalLoading(false);
    }
  };

  const handleUnassignDriver = async () => {
    try {
      setModalLoading(true);
      await driverApi.unassignDriver(selectedShipmentId);
      setAssignedDriver(null);
      alert('Driver unassigned successfully.');
    } catch (err) {
      console.error(err);
      alert('Failed to unassign driver.');
    } finally {
      setModalLoading(false);
    }
  };

  const filtered = shipments.filter(
    (s) =>
      s.id.toLowerCase().includes(filter.toLowerCase()) ||
      s.status.toLowerCase().includes(filter.toLowerCase()) ||
      s.sender?.address?.toLowerCase().includes(filter.toLowerCase()) ||
      s.receiver?.address?.toLowerCase().includes(filter.toLowerCase()) ||
      s.sender?.name?.toLowerCase().includes(filter.toLowerCase()) ||
      s.receiver?.name?.toLowerCase().includes(filter.toLowerCase())
  );

  return (
    <div>
      <h2 style={{ fontFamily: 'Space Grotesk, sans-serif', color: '#c7d2fe', marginBottom: '0.4rem', fontSize: '1.25rem' }}>
        All Shipments
      </h2>
      <p style={{ color: '#64748b', fontSize: '0.85rem', marginBottom: '1.5rem' }}>
        Every shipment in the system across all users.
      </p>

      <div className="adm-section">
        <div style={{ display: 'flex', gap: '0.75rem', marginBottom: '1rem', alignItems: 'center', flexWrap: 'wrap' }}>
          <input
            className="adm-input"
            style={{ maxWidth: 340 }}
            placeholder="🔍  Search by ID, status, name, address…"
            value={filter}
            onChange={(e) => setFilter(e.target.value)}
          />
          <span style={{ color: '#475569', fontSize: '0.82rem' }}>
            {filtered.length} shipment{filtered.length !== 1 ? 's' : ''}
          </span>
        </div>

        {loading ? (
          <div style={{ display: 'flex', gap: '0.6rem', alignItems: 'center', color: '#64748b' }}>
            <div className="adm-spinner" /> Loading shipments…
          </div>
        ) : filtered.length === 0 ? (
          <div className="adm-empty">
            <span>📭</span>
            {filter ? 'No shipments matched your search.' : 'No shipments in the system yet.'}
          </div>
        ) : (
          <div style={{ overflowX: 'auto' }}>
            <table className="adm-table">
              <thead>
                <tr>
                  <th>Shipment ID</th>
                  <th>Status</th>
                  <th>Sender</th>
                  <th>Receiver</th>
                  <th>From Address</th>
                  <th>To Address</th>
                  <th>Created</th>
                  <th>Assigned Hub</th>
                  <th>Fleet</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map((item) => (
                  <tr key={item.id}>
                    <td style={{ fontFamily: 'monospace', fontSize: '0.78rem', color: '#818cf8', minWidth: 120 }}>
                      {item.id.slice(0, 12)}…
                    </td>
                    <td>
                      <span className={`adm-status ${STATUS_CLASS[item.status] || 'booked'}`}>
                        {item.status}
                      </span>
                    </td>
                    <td style={{ color: '#cbd5e1', fontSize: '0.85rem' }}>{item.sender?.name || '—'}</td>
                    <td style={{ color: '#cbd5e1', fontSize: '0.85rem' }}>{item.receiver?.name || '—'}</td>
                    <td style={{ maxWidth: 180, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap', color: '#64748b', fontSize: '0.8rem' }}>
                      {item.sender?.address || '—'}
                    </td>
                    <td style={{ maxWidth: 180, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap', color: '#64748b', fontSize: '0.8rem' }}>
                      {item.receiver?.address || '—'}
                    </td>
                    <td style={{ color: '#475569', fontSize: '0.78rem' }}>
                      {item.createdAtUtc ? new Date(item.createdAtUtc).toLocaleDateString() : '—'}
                    </td>
                    <td>
                      <select 
                        className="adm-input" 
                        style={{ padding: '0.2rem 0.4rem', fontSize: '0.75rem', maxWidth: 120, height: 'auto', backgroundColor: '#1e293b' }}
                        value={item.assignedHubId || ''} 
                        onChange={(e) => handleHubChange(item.id, e.target.value)}
                      >
                        <option value="">Unassigned</option>
                        {hubs.map(hub => (
                          <option key={hub.id} value={hub.id}>{hub.name}</option>
                        ))}
                      </select>
                    </td>
                    <td>
                      <button 
                        className="adm-btn-secondary" 
                        style={{ padding: '0.2rem 0.5rem', fontSize: '0.75rem' }}
                        onClick={() => openDriverModal(item.id)}
                      >
                        Driver
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Driver Assignment Modal */}
      {showDriverModal && (
        <div style={{
          position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
          background: 'rgba(15,23,42,0.8)', backdropFilter: 'blur(4px)',
          display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 999
        }}>
          <div style={{
            background: '#1e293b', border: '1px solid #334155', borderRadius: 16,
            width: '100%', maxWidth: 500, padding: '1.5rem', boxShadow: '0 25px 50px -12px rgba(0,0,0,0.5)'
          }}>
            <h3 style={{ color: '#f8fafc', margin: '0 0 1rem 0', fontFamily: 'Space Grotesk' }}>Manage Fleet Assignment</h3>
            <p style={{ color: '#94a3b8', fontSize: '0.85rem', marginBottom: '1.5rem' }}>
              Shipment ID: <span style={{ fontFamily: 'monospace', color: '#818cf8' }}>{selectedShipmentId}</span>
            </p>

            {modalLoading ? (
              <div style={{ display: 'flex', gap: '0.6rem', alignItems: 'center', color: '#64748b', padding: '2rem 0' }}>
                <div className="adm-spinner" /> Fetching details...
              </div>
            ) : (
              <div>
                {/* Current Assignment */}
                <div style={{ background: '#0f172a', padding: '1rem', borderRadius: 8, marginBottom: '1.5rem', border: '1px solid #334155' }}>
                  <h4 style={{ margin: '0 0 0.5rem 0', color: '#cbd5e1', fontSize: '0.9rem' }}>Current Assignment</h4>
                  {assignedDriver ? (
                    <div>
                      <div style={{ color: '#4ade80', fontWeight: 600, marginBottom: '0.2rem' }}>🚚 {assignedDriver.driverName}</div>
                      <div style={{ color: '#94a3b8', fontSize: '0.8rem' }}>
                        {assignedDriver.vehicleType} • {assignedDriver.vehicleNumber} • 📞 {assignedDriver.phoneNumber}
                      </div>
                      <button 
                        onClick={handleUnassignDriver}
                        style={{ marginTop: '0.75rem', background: 'transparent', border: '1px solid #ef4444', color: '#ef4444', padding: '0.3rem 0.6rem', borderRadius: 6, cursor: 'pointer', fontSize: '0.8rem' }}
                      >
                        Unassign Driver
                      </button>
                    </div>
                  ) : (
                    <div style={{ color: '#64748b', fontSize: '0.85rem' }}>No driver assigned to this shipment.</div>
                  )}
                </div>

                {/* Assign New */}
                {!assignedDriver && (
                  <div>
                    <h4 style={{ margin: '0 0 0.5rem 0', color: '#cbd5e1', fontSize: '0.9rem' }}>Assign Available Driver</h4>
                    <div style={{ display: 'flex', gap: '0.5rem' }}>
                      <select id="driverSelect" className="adm-input" style={{ flex: 1 }}>
                        <option value="">-- Select a Driver --</option>
                        {drivers.filter(d => d.status === 'Available').map(d => (
                          <option key={d.driverId} value={d.driverId}>
                            {d.name} ({d.vehicleType} - {d.vehicleNumber})
                          </option>
                        ))}
                      </select>
                      <button 
                        className="adm-btn-primary" 
                        onClick={() => handleAssignDriver(document.getElementById('driverSelect').value)}
                      >
                        Assign
                      </button>
                    </div>
                  </div>
                )}
              </div>
            )}
            
            <div style={{ marginTop: '1.5rem', textAlign: 'right' }}>
              <button onClick={() => setShowDriverModal(false)} className="adm-btn-secondary">
                Close
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminShipmentsPage;
