const ETAPAS = ['Código', 'Compilación', 'Pruebas', 'Despliegue']

export default function EtapasPipeline() {
  return <ol className="etapas">{ETAPAS.map(etapa => <li key={etapa}>{etapa}</li>)}</ol>
}
