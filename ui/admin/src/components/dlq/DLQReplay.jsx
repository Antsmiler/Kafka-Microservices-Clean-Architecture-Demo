import React, { useState } from 'react';

// Dummy data for DLQ messages
const initialDLQ = [
  { id: 1, topic: 'orders-dlq', key: 'order-1', value: '{"orderId":"order-1","error":"poison-pill"}', timestamp: '2025-09-20T12:00:00Z' },
  { id: 2, topic: 'inventory-dlq', key: 'order-2', value: '{"orderId":"order-2","error":"timeout"}', timestamp: '2025-09-20T12:01:00Z' }
];

export default function DLQReplay() {
  const [dlqMessages, setDlqMessages] = useState(initialDLQ);
  const [replayed, setReplayed] = useState([]);

  const handleReplay = (msg) => {
    // Simulate replay by removing from DLQ and adding to replayed
    setDlqMessages(dlqMessages.filter(m => m.id !== msg.id));
    setReplayed([...replayed, msg]);
    // TODO: Call backend API to actually replay message to original topic
  };

  return (
    <div>
      <h3>Dead Letter Queue Replay</h3>
      <table border="1" cellPadding="4">
        <thead>
          <tr>
            <th>Topic</th>
            <th>Key</th>
            <th>Value</th>
            <th>Timestamp</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          {dlqMessages.map(msg => (
            <tr key={msg.id}>
              <td>{msg.topic}</td>
              <td>{msg.key}</td>
              <td><pre>{msg.value}</pre></td>
              <td>{msg.timestamp}</td>
              <td><button onClick={() => handleReplay(msg)}>Replay</button></td>
            </tr>
          ))}
        </tbody>
      </table>
      <h4>Replayed Messages</h4>
      <ul>
        {replayed.map(msg => (
          <li key={msg.id}>{msg.topic} - {msg.key} (replayed)</li>
        ))}
      </ul>
    </div>
  );
}
