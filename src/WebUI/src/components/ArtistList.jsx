import React, { useEffect, useState } from 'react';
import api from '../services/api';
export default function ArtistList() {
  const [artists, setArtists] = useState([]);
  useEffect(() => { (async () => { const resp = await api.get('/artists'); setArtists(resp.data); })(); }, []);
  return (
    <div>
      <h2>Artists</h2>
      <ul>{artists.map(a => <li key={a.id}>{a.name} — {a.bio}</li>)}</ul>
    </div>
  );
}
