<script setup>
import { presets } from './playground-examples.js'

// The playground's rows of presets: each preset's name, the viewer's question, and a button per diagram type that
// loads the example into the editor.
defineProps({ active: { type: String, default: '' } })
const emit = defineEmits(['pick'])
</script>

<template>
	<table class="pg-presets" aria-label="Animation presets">
		<tbody>
			<tr v-for="preset in presets" :key="preset.name">
				<th scope="row"><code>{{ preset.name.toLowerCase() }}</code></th>
				<td class="pg-question">{{ preset.question }}</td>
				<td>
					<div class="pg-examples" role="group" :aria-label="`${preset.name} examples`">
						<button
							v-for="item in preset.examples"
							:key="item.file"
							:class="{ active: item.file === active }"
							@click="emit('pick', item)"
						>
							{{ item.name }}
						</button>
					</div>
				</td>
			</tr>
		</tbody>
	</table>
</template>
