export default function EstadoEjecucion({ estado }) {
  return <span className={`estado ${estado}`}>{estado}</span>
}
