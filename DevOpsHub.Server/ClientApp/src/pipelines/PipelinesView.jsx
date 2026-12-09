import EtapasPipeline from './EtapasPipeline.jsx'
import TablaEjecuciones from './TablaEjecuciones.jsx'

export default function PipelinesView(props) {
  return (
    <>
      <EtapasPipeline />
      <TablaEjecuciones {...props} />
    </>
  )
}
