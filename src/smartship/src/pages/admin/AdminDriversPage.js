import React, { useEffect, useState } from 'react';
import { driverApi } from '../../services/driverApi';

const AdminDriversPage = () => {
  const [drivers, setDrivers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [filter, setFilter] = useState('');

  // Form State
  const [showModal, setShowModal] = useState(false);
  const [formData, setFormData] = useState({
    name: '',
    phoneNumber: '',
    vehicleNumber: '',
    vehicleType: '',
    status: 'Available'
  });

  const loadDrivers = () => {
    setLoading(true);
    driverApi.getAllDrivers()
      .then(r => {
        setDrivers(r.data || []);
        setError('');
      })
      .catch(err => {
        console.error(err);
        setError('Failed to load drivers. Make sure AdminService and ApiGateway are running.');
      })
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    loadDrivers();
  }, []);

  const handleInputChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    driverApi.createDriver({
      driverId: '00000000-0000-0000-0000-000000000000',
      ...formData
    })
      .then(() => {
        setShowModal(false);
        setFormData({ name: '', phoneNumber: '', vehicleNumber: '', vehicleType: '', status: 'Available' });
        loadDrivers();
      })
      .catch(err => {
        console.error(err);
        alert('Failed to create driver');
      });
  };

  const handleDelete = (id) => {
    if (window.confirm('Are you sure you want to delete this driver?')) {
      driverApi.deleteDriver(id)
        .then(() => loadDrivers())
        .catch(err => {
          console.error(err);
          alert('Failed to delete driver');
        });
    }
  };

  const filtered = drivers.filter(d => 
    d.name?.toLowerCase().includes(filter.toLowerCase()) ||
    d.vehicleNumber?.toLowerCase().includes(filter.toLowerCase()) ||
    d.status?.toLowerCase().includes(filter.toLowerCase())
  );

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '0.4rem' }}>
        <h2 style={{ fontFamily: 'Space Grotesk, sans-serif', color: '#c7d2fe', fontSize: '1.25rem', margin: 0 }}>
          Fleet / Driver Management
        </h2>
        <button className="adm-btn-primary" onClick={() => setShowModal(true)}>
          + Add Driver
        </button>
      </div>
      <p style={{ color: '#64748b', fontSize: '0.85rem', marginBottom: '1.5rem' }}>
        Manage your fleet of drivers and their vehicles.
      </p>

      {error && (
        <div style={{ background: 'rgba(239,68,68,0.07)', border: '1px solid rgba(239,68,68,0.2)', borderRadius: 12, padding: '0.9rem 1.2rem', marginBottom: '1.4rem' }}>
          <div style={{ fontWeight: 700, color: '#f87171', fontSize: '0.88rem' }}>⚠️ {error}</div>
        </div>
      )}

      <div className="adm-section">
        <div style={{ display: 'flex', gap: '0.75rem', marginBottom: '1rem', alignItems: 'center' }}>
          <input
            className="adm-input"
            style={{ maxWidth: 300 }}
            placeholder="🔍 Search name, vehicle, status..."
            value={filter}
            onChange={(e) => setFilter(e.target.value)}
          />
        </div>

        {loading ? (
          <div style={{ display: 'flex', gap: '0.6rem', alignItems: 'center', color: '#64748b' }}>
            <div className="adm-spinner" /> Loading fleet...
          </div>
        ) : !error && filtered.length === 0 ? (
          <div className="adm-empty"><span>🚚</span>No drivers found.</div>
        ) : !error ? (
          <div style={{ overflowX: 'auto' }}>
            <table className="adm-table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Contact</th>
                  <th>Vehicle Type</th>
                  <th>Vehicle No.</th>
                  <th>Status</th>
                  <th style={{ textAlign: 'right' }}>Actions</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(d => (
                  <tr key={d.driverId}>
                    <td style={{ color: '#e2e8f0', fontWeight: 500 }}>{d.name}</td>
                    <td style={{ color: '#94a3b8' }}>{d.phoneNumber}</td>
                    <td style={{ color: '#cbd5e1' }}>{d.vehicleType}</td>
                    <td style={{ fontFamily: 'monospace', color: '#818cf8' }}>{d.vehicleNumber}</td>
                    <td>
                      <span className="adm-status" style={{
                        background: d.status === 'Available' ? 'rgba(34,197,94,0.15)' : d.status === 'Busy' ? 'rgba(245,158,11,0.15)' : 'rgba(148,163,184,0.15)',
                        color: d.status === 'Available' ? '#4ade80' : d.status === 'Busy' ? '#fbbf24' : '#94a3b8'
                      }}>
                        {d.status}
                      </span>
                    </td>
                    <td style={{ textAlign: 'right' }}>
                      <button 
                        onClick={() => handleDelete(d.driverId)}
                        style={{ background: 'transparent', border: 'none', color: '#ef4444', cursor: 'pointer', fontSize: '0.85rem' }}
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : null}
      </div>

      {showModal && (
        <div style={{
          position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
          background: 'rgba(15,23,42,0.8)', backdropFilter: 'blur(4px)',
          display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 999
        }}>
          <div style={{
            background: '#1e293b', border: '1px solid #334155', borderRadius: 16,
            width: '100%', maxWidth: 450, padding: '1.5rem', boxShadow: '0 25px 50px -12px rgba(0,0,0,0.5)'
          }}>
            <h3 style={{ color: '#f8fafc', margin: '0 0 1rem 0', fontFamily: 'Space Grotesk' }}>Add New Driver</h3>
            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
              <div>
                <label style={{ display: 'block', color: '#94a3b8', fontSize: '0.8rem', marginBottom: '0.3rem' }}>Full Name</label>
                <input required name="name" value={formData.name} onChange={handleInputChange} className="adm-input" placeholder="e.g. Rahul Kumar" style={{ width: '100%' }} />
              </div>
              <div>
                <label style={{ display: 'block', color: '#94a3b8', fontSize: '0.8rem', marginBottom: '0.3rem' }}>Phone Number</label>
                <input required name="phoneNumber" value={formData.phoneNumber} onChange={handleInputChange} className="adm-input" placeholder="e.g. 9876543210" style={{ width: '100%' }} />
              </div>
              <div style={{ display: 'flex', gap: '1rem' }}>
                <div style={{ flex: 1 }}>
                  <label style={{ display: 'block', color: '#94a3b8', fontSize: '0.8rem', marginBottom: '0.3rem' }}>Vehicle Type</label>
                  <select name="vehicleType" value={formData.vehicleType} onChange={handleInputChange} className="adm-input" style={{ width: '100%' }}>
                    <option value="">Select...</option>
                    <option value="Bike">Bike</option>
                    <option value="Van">Van</option>
                    <option value="Truck">Truck</option>
                  </select>
                </div>
                <div style={{ flex: 1 }}>
                  <label style={{ display: 'block', color: '#94a3b8', fontSize: '0.8rem', marginBottom: '0.3rem' }}>Vehicle Number</label>
                  <input required name="vehicleNumber" value={formData.vehicleNumber} onChange={handleInputChange} className="adm-input" placeholder="e.g. MH01AB1234" style={{ width: '100%' }} />
                </div>
              </div>
              
              <div style={{ display: 'flex', gap: '0.75rem', marginTop: '1rem', justifyContent: 'flex-end' }}>
                <button type="button" onClick={() => setShowModal(false)} className="adm-btn-secondary">
                  Cancel
                </button>
                <button type="submit" className="adm-btn-primary">
                  Save Driver
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminDriversPage;
