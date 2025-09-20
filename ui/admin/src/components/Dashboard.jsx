import React from 'react';
import DLQReplay from './dlq/DLQReplay';

export default function Dashboard() {
  return (
    <div>
      <h2>Order Flows</h2>
      {/* TODO: Show live order lifecycles, topic offsets, DLQ replay */}
      <p>Order lifecycle, offsets, and DLQ replay UI coming soon.</p>
      <DLQReplay />
    </div>
  );
}
