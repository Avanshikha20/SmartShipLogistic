import React, { useState, useRef, useEffect, useCallback } from 'react';
import api from '../../services/api';
import './ChatAssistant.css';

// ── Helpers ──────────────────────────────────────────────────────────────────

const formatDate = (dateStr) => {
  if (!dateStr) return '—';
  return new Date(dateStr).toLocaleDateString('en-US', {
    month: 'short', day: 'numeric', year: 'numeric',
  });
};

const getStatusClass = (status) => {
  if (!status) return 'status-draft';
  return `status-${status.toLowerCase().replace(/\s+/g, '')}`;
};

// ── Shipment card shown inside chat messages ──────────────────────────────────

const ShipmentCard = ({ shipment }) => {
  const [expanded, setExpanded] = useState(false);

  return (
    <div
      className={`chat-shipment-card ${expanded ? 'expanded' : ''}`}
      onClick={() => setExpanded((v) => !v)}
      role="button"
      tabIndex={0}
      onKeyDown={(e) => e.key === 'Enter' && setExpanded((v) => !v)}
      aria-expanded={expanded}
    >
      <div className="chat-shipment-card-header">
        <span className="chat-shipment-id">#{shipment.id.slice(0, 8)}</span>
        <span className={`chat-shipment-status ${getStatusClass(shipment.status)}`}>
          {shipment.status || 'Draft'}
        </span>
      </div>

      <div className="chat-shipment-route">
        <span>{shipment.from || 'Origin'}</span>
        <span>→</span>
        <span>{shipment.to || 'Destination'}</span>
      </div>

      <div className="chat-shipment-date">{formatDate(shipment.createdAt)}</div>

      {expanded && shipment.detail && (
        <ShipmentDetailExpanded detail={shipment.detail} />
      )}

      {!expanded && (
        <div style={{ fontSize: '0.72rem', color: '#94a3b8', marginTop: '0.2rem' }}>
          Click to {expanded ? 'collapse' : 'expand'} details
        </div>
      )}
    </div>
  );
};

// ── Expanded detail view ──────────────────────────────────────────────────────

const ShipmentDetailExpanded = ({ detail }) => (
  <div className="chat-shipment-detail">
    <div className="chat-detail-row">
      <div className="chat-detail-box">
        <div className="chat-detail-box-label">Sender</div>
        <div className="chat-detail-box-value">
          {detail.sender?.name}<br />
          <span style={{ color: '#64748b', fontSize: '0.72rem' }}>{detail.sender?.address}</span>
        </div>
      </div>
      <div className="chat-detail-box">
        <div className="chat-detail-box-label">Receiver</div>
        <div className="chat-detail-box-value">
          {detail.receiver?.name}<br />
          <span style={{ color: '#64748b', fontSize: '0.72rem' }}>{detail.receiver?.address}</span>
        </div>
      </div>
    </div>

    {detail.package && (
      <div className="chat-detail-box">
        <div className="chat-detail-box-label">Package</div>
        <div className="chat-detail-box-value">
          {detail.package.weight}kg · {detail.package.dimensions}
          {detail.package.description && (
            <span style={{ color: '#64748b' }}> · {detail.package.description}</span>
          )}
        </div>
      </div>
    )}

    {detail.trackingInfo && (
      <div className="chat-tracking-badge">
        <span>📍</span>
        {detail.trackingInfo}
      </div>
    )}

    <div style={{ fontSize: '0.72rem', color: '#94a3b8' }}>
      Created: {formatDate(detail.createdAt)}
    </div>
  </div>
);

// ── Message bubble ────────────────────────────────────────────────────────────

const MessageBubble = ({ msg }) => {
  const isUser = msg.role === 'user';

  return (
    <div className={`chat-msg ${isUser ? 'user' : 'assistant'}`}>
      <div className="chat-msg-avatar">
        {isUser ? '👤' : '🤖'}
      </div>
      <div style={{ display: 'flex', flexDirection: 'column', gap: '0.4rem', maxWidth: '100%' }}>
        <div className="chat-msg-bubble">{msg.content}</div>

        {/* Shipment list cards */}
        {msg.shipments && msg.shipments.length > 0 && (
          <div className="chat-shipments-list">
            {msg.shipments.map((s) => (
              <ShipmentCard key={s.id} shipment={s} />
            ))}
          </div>
        )}

        {/* Single shipment detail */}
        {msg.shipmentDetail && !msg.shipments && (
          <div className="chat-shipments-list">
            <div className="chat-shipment-card expanded">
              <div className="chat-shipment-card-header">
                <span className="chat-shipment-id">#{msg.shipmentDetail.id.slice(0, 8)}</span>
                <span className={`chat-shipment-status ${getStatusClass(msg.shipmentDetail.status)}`}>
                  {msg.shipmentDetail.status}
                </span>
              </div>
              <ShipmentDetailExpanded detail={msg.shipmentDetail} />
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

// ── Typing indicator ──────────────────────────────────────────────────────────

const TypingIndicator = () => (
  <div className="chat-msg assistant">
    <div className="chat-msg-avatar">🤖</div>
    <div className="chat-typing">
      <span /><span /><span />
    </div>
  </div>
);

// ── Quick action chips ────────────────────────────────────────────────────────

const QUICK_ACTIONS = [
  { label: '📦 My orders', message: 'Show my orders' },
  { label: '📍 Track order', message: 'Track my orders' },
  { label: '➕ New shipment', message: 'How do I create a shipment?' },
  { label: '❓ Help', message: 'What can you help me with?' },
];

// ── Main ChatAssistant component ──────────────────────────────────────────────

const ChatAssistant = () => {
  const [open, setOpen] = useState(false);
  const [messages, setMessages] = useState([
    {
      id: 'welcome',
      role: 'assistant',
      content: "Hi! I'm your SmartShip assistant. I can show your orders, track shipments, and answer questions. How can I help?",
    },
  ]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [unread, setUnread] = useState(0);
  const messagesEndRef = useRef(null);
  const inputRef = useRef(null);

  // Scroll to bottom on new messages
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages, loading]);

  // Focus input when panel opens
  useEffect(() => {
    if (open) {
      setUnread(0);
      setTimeout(() => inputRef.current?.focus(), 100);
    }
  }, [open]);

  const sendMessage = useCallback(async (text) => {
    const trimmed = (text || input).trim();
    if (!trimmed || loading) return;

    const userMsg = { id: Date.now(), role: 'user', content: trimmed };
    setMessages((prev) => [...prev, userMsg]);
    setInput('');
    setLoading(true);

    try {
      const res = await api.post('/gateway/chat/message', { message: trimmed });
      const data = res.data;

      // Map backend ShipmentSummary list to card-friendly shape
      const shipments = data.shipments?.map((s) => ({
        id: s.id,
        status: s.status,
        from: s.from,
        to: s.to,
        createdAt: s.createdAt,
        // detail will be fetched on expand — or we can embed it if backend returns it
        detail: null,
      }));

      // Map backend ShipmentDetail to card-friendly shape
      const shipmentDetail = data.shipmentDetail
        ? {
            id: data.shipmentDetail.id,
            status: data.shipmentDetail.status,
            sender: data.shipmentDetail.sender,
            receiver: data.shipmentDetail.receiver,
            package: data.shipmentDetail.package,
            createdAt: data.shipmentDetail.createdAt,
            trackingInfo: data.shipmentDetail.trackingInfo,
          }
        : null;

      const assistantMsg = {
        id: Date.now() + 1,
        role: 'assistant',
        content: data.response,
        shipments: shipments?.length ? shipments : undefined,
        shipmentDetail: shipmentDetail || undefined,
      };

      setMessages((prev) => [...prev, assistantMsg]);

      if (!open) setUnread((n) => n + 1);
    } catch (err) {
      const status = err?.response?.status;
      let content;
      if (status === 401 || status === 403) {
        content = "Your session may have expired. Please log out and log back in.";
      } else if (status >= 500) {
        content = "The assistant service encountered an error. Please try again in a moment.";
      } else if (!status) {
        content = "Can't reach the assistant service (port 5008). Run: dotnet run inside ChatAssistantService.API.";
      } else {
        content = `Unexpected error (${status}). Please try again.`;
      }
      const errorMsg = { id: Date.now() + 1, role: 'assistant', content };
      setMessages((prev) => [...prev, errorMsg]);
    } finally {
      setLoading(false);
    }
  }, [input, loading, open]);

  const handleKeyDown = (e) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  };

  return (
    <>
      {/* Floating action button */}
      <button
        className="chat-fab"
        onClick={() => setOpen((v) => !v)}
        aria-label="Open SmartShip Assistant"
        title="SmartShip Assistant"
      >
        {open ? (
          <svg viewBox="0 0 24 24"><path d="M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z" /></svg>
        ) : (
          <svg viewBox="0 0 24 24"><path d="M20 2H4c-1.1 0-2 .9-2 2v18l4-4h14c1.1 0 2-.9 2-2V4c0-1.1-.9-2-2-2zm-2 12H6v-2h12v2zm0-3H6V9h12v2zm0-3H6V6h12v2z" /></svg>
        )}
        {!open && unread > 0 && (
          <span className="chat-fab-badge">{unread}</span>
        )}
      </button>

      {/* Chat panel */}
      {open && (
        <div className="chat-panel" role="dialog" aria-label="SmartShip Assistant">
          {/* Header */}
          <div className="chat-header">
            <div className="chat-header-avatar">🤖</div>
            <div className="chat-header-info">
              <div className="chat-header-name">SmartShip Assistant</div>
              <div className="chat-header-status">Online · Powered by Ollama</div>
            </div>
            <button
              className="chat-header-close"
              onClick={() => setOpen(false)}
              aria-label="Close chat"
            >
              ✕
            </button>
          </div>

          {/* Messages */}
          <div className="chat-messages" role="log" aria-live="polite">
            {messages.map((msg) => (
              <MessageBubble key={msg.id} msg={msg} />
            ))}
            {loading && <TypingIndicator />}
            <div ref={messagesEndRef} />
          </div>

          {/* Quick action chips */}
          <div className="chat-quick-actions">
            {QUICK_ACTIONS.map((action) => (
              <button
                key={action.label}
                className="chat-chip"
                onClick={() => sendMessage(action.message)}
                disabled={loading}
              >
                {action.label}
              </button>
            ))}
          </div>

          {/* Input */}
          <div className="chat-input-area">
            <textarea
              ref={inputRef}
              className="chat-input"
              placeholder="Ask about your orders, tracking, or anything..."
              value={input}
              onChange={(e) => setInput(e.target.value)}
              onKeyDown={handleKeyDown}
              rows={1}
              disabled={loading}
              aria-label="Chat message input"
            />
            <button
              className="chat-send-btn"
              onClick={() => sendMessage()}
              disabled={!input.trim() || loading}
              aria-label="Send message"
            >
              <svg viewBox="0 0 24 24">
                <path d="M2.01 21L23 12 2.01 3 2 10l15 2-15 2z" />
              </svg>
            </button>
          </div>
        </div>
      )}
    </>
  );
};

export default ChatAssistant;
