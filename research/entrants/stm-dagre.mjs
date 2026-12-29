// STM as this checkout builds it, with its port of dagre.
import { stmCommand } from '../lib/stm-command.mjs'

export default stmCommand({ name: 'stm-dagre', describe: "STM of this checkout with layout: dagre", config: { layout: 'dagre' } })
