import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import auth from '../services/auth';
export default function Navbar(){
  const navigate = useNavigate(); const user = auth.getCurrentUser();
  const handleLogout = ()=>{ auth.logout(); navigate('/login'); };
  return (<nav style={{display:'flex',gap:10,padding:10,borderBottom:'1px solid #ddd'}}><Link to="/">Home</Link><Link to="/admin">Admin</Link><div style={{marginLeft:'auto'}}>{user ? (<><span style={{marginRight:10}}>{user.sub||user.name||user.email}</span><button onClick={handleLogout}>Logout</button></>) : (<><Link to="/login">Login</Link>{' | '}<Link to="/register">Register</Link></>)}</div></nav>);
}
