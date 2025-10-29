import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import auth from '../services/auth';
export default function Register(){
  const [form,setForm]=useState({email:'',password:'',displayName:''});
  const [error,setError]=useState(null);
  const navigate=useNavigate();
  const onChange=e=>setForm({...form,[e.target.name]:e.target.value});
  const onSubmit=async e=>{ e.preventDefault(); try{ const r=await auth.register(form); if(r.success) navigate('/login'); else setError((r.errors||[]).join(', ')); }catch(ex){ setError(ex.message); } };
  return (<div><h2>Register</h2>{error&&<div style={{color:'red'}}>{error}</div>}<form onSubmit={onSubmit}><div><label>Email</label><br/><input name="email" required value={form.email} onChange={onChange}/></div><div><label>Display Name</label><br/><input name="displayName" value={form.displayName} onChange={onChange}/></div><div><label>Password</label><br/><input name="password" type="password" required value={form.password} onChange={onChange}/></div><div style={{marginTop:10}}><button type="submit">Register</button></div></form></div>);
}
