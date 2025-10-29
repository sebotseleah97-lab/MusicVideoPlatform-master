import React,{useState} from 'react';
import {useNavigate,useLocation} from 'react-router-dom';
import auth from '../services/auth';
export default function Login(){
  const [form,setForm]=useState({email:'',password:''});
  const [error,setError]=useState(null);
  const navigate=useNavigate(); const location=useLocation(); const from=location.state?.from?.pathname||'/';
  const onChange=e=>setForm({...form,[e.target.name]:e.target.value});
  const onSubmit=async e=>{ e.preventDefault(); try{ const r=await auth.login(form); if(r.success) navigate(from,{replace:true}); else setError((r.errors||[]).join(', ')); }catch(ex){ setError(ex.message); } };
  return (<div><h2>Login</h2>{error&&<div style={{color:'red'}}>{error}</div>}<form onSubmit={onSubmit}><div><label>Email</label><br/><input name="email" required value={form.email} onChange={onChange}/></div><div><label>Password</label><br/><input name="password" type="password" required value={form.password} onChange={onChange}/></div><div style={{marginTop:10}}><button type="submit">Login</button></div></form></div>);
}
