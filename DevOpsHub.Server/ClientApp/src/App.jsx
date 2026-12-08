import { useEffect, useState } from 'react'

const vistas = ['Panel', 'Proyectos', 'Pipelines', 'Despliegues']
const pendientes = ['Usuarios y roles', 'Reportes y registros']

async function api(url, body, method = 'GET') {
  const r = await fetch('/api' + url, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: body && JSON.stringify(body)
  })
  if (!r.ok) throw new Error('No se pudo completar la operación.')
  return r.json()
}

export default function App() {
  const [vista, setVista] = useState('Panel')
  const [datos, setDatos] = useState({ proyectos: [], ejecuciones: [], despliegues: [] })
  const [form, setForm] = useState({ nombre: '', repositorio: '', rama: 'main' })
  const [error, setError] = useState('')

  async function cargar() {
    const [proyectos, ejecuciones, despliegues] = await Promise.all(
      ['/proyectos', '/ejecuciones', '/despliegues'].map(u => api(u)))
    setDatos({ proyectos, ejecuciones, despliegues })
  }

  useEffect(() => { cargar().catch(e => setError(e.message)) }, [])

  async function accion(url, body) {
    try {
      setError('')
      await api(url, body, 'POST')
      await cargar()
    } catch (e) { setError(e.message) }
  }

  const { proyectos, ejecuciones, despliegues } = datos
  const nombre = id => proyectos.find(p => p.id === id)?.nombre ?? id
  const fecha = f => new Date(f).toLocaleString('es-DO', { dateStyle: 'short', timeStyle: 'short' })
  const estado = e => <span className={'estado ' + e}>{e}</span>

  const tablaEjecuciones = (lista, conAccion) => (
    <table>
      <thead><tr><th>#</th><th>Proyecto</th><th>Estado</th><th>Etapa</th><th>Fecha</th>{conAccion && <th></th>}</tr></thead>
      <tbody>{lista.map(e => (
        <tr key={e.id}>
          <td>{e.id}</td><td>{nombre(e.proyectoId)}</td><td>{estado(e.estado)}</td><td>{e.etapa}</td><td>{fecha(e.fecha)}</td>
          {conAccion && <td>{e.estado === 'Exitoso' &&
            <button onClick={() => accion(`/ejecuciones/${e.id}/desplegar`)}>Desplegar</button>}</td>}
        </tr>))}
      </tbody>
    </table>
  )

  return (
    <div className="app">
      <aside>
        <h1>DevOpsHub</h1>
        <nav>
          {vistas.map(v => <button key={v} className={v === vista ? 'activo' : ''} onClick={() => setVista(v)}>{v}</button>)}
          {pendientes.map(v => <button key={v} disabled>{v}<small>Próximas unidades</small></button>)}
        </nav>
      </aside>
      <main>
        <h2>{vista}</h2>
        <p className="aviso">Vista preliminar: las ejecuciones y los despliegues son simulados.</p>
        {error && <p role="alert" className="error">{error}</p>}

        {vista === 'Panel' && <>
          <div className="tarjetas">
            <div><b>{proyectos.length}</b>Proyectos</div>
            <div><b>{ejecuciones.length}</b>Ejecuciones</div>
            <div><b>{ejecuciones.filter(e => e.estado === 'Fallido').length}</b>Fallidas</div>
            <div><b>{despliegues.length}</b>Despliegues</div>
          </div>
          <h3>Actividad reciente</h3>
          {tablaEjecuciones(ejecuciones.slice(0, 5))}
        </>}

        {vista === 'Proyectos' && <>
          <form onSubmit={e => { e.preventDefault(); accion('/proyectos', form); setForm({ nombre: '', repositorio: '', rama: 'main' }) }}>
            {[['nombre', 'Nombre'], ['repositorio', 'Repositorio'], ['rama', 'Rama']].map(([k, t]) =>
              <label key={k}>{t}<input required value={form[k]} onChange={e => setForm({ ...form, [k]: e.target.value })} /></label>)}
            <button>Registrar proyecto</button>
          </form>
          <table>
            <thead><tr><th>Nombre</th><th>Repositorio</th><th>Rama</th><th></th></tr></thead>
            <tbody>{proyectos.map(p => (
              <tr key={p.id}><td>{p.nombre}</td><td>{p.repositorio}</td><td>{p.rama}</td>
                <td><button onClick={() => accion(`/proyectos/${p.id}/ejecutar`)}>Ejecutar pipeline</button></td></tr>))}
            </tbody>
          </table>
        </>}

        {vista === 'Pipelines' && <>
          <ol className="etapas"><li>Código</li><li>Compilación</li><li>Pruebas</li><li>Despliegue</li></ol>
          {tablaEjecuciones(ejecuciones, true)}
        </>}

        {vista === 'Despliegues' && <table>
          <thead><tr><th>#</th><th>Proyecto</th><th>Ejecución</th><th>Entorno</th><th>Fecha</th></tr></thead>
          <tbody>{despliegues.map(d => (
            <tr key={d.id}><td>{d.id}</td><td>{nombre(d.proyectoId)}</td><td>{d.ejecucionId}</td><td>{d.entorno}</td><td>{fecha(d.fecha)}</td></tr>))}
          </tbody>
        </table>}
      </main>
    </div>
  )
}
