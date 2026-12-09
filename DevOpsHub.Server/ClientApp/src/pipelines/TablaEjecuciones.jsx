import EstadoEjecucion from './EstadoEjecucion.jsx'

export default function TablaEjecuciones({ ejecuciones, nombre, fecha, onDesplegar }) {
  return (
    <table>
      <thead>
        <tr><th>#</th><th>Proyecto</th><th>Estado</th><th>Etapa</th><th>Fecha</th>{onDesplegar && <th></th>}</tr>
      </thead>
      <tbody>
        {ejecuciones.map(e => (
          <tr key={e.id}>
            <td>{e.id}</td>
            <td>{nombre(e.proyectoId)}</td>
            <td><EstadoEjecucion estado={e.estado} /></td>
            <td>{e.etapa}</td>
            <td>{fecha(e.fecha)}</td>
            {onDesplegar && <td>
              {e.estado === 'Exitoso' && <button onClick={() => onDesplegar(e.id)}>Desplegar</button>}
            </td>}
          </tr>
        ))}
      </tbody>
    </table>
  )
}
