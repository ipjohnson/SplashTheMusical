// An entrant that is an `stm` command: this checkout's build, or the stm of a release whose path `command` gives.
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { execFile } from 'node:child_process'
import { promisify } from 'node:util'
import { repo } from './paths.mjs'

const run = promisify(execFile)
const built = path.join(repo, '.artifacts/bin/SplashTheMusical.Cli/release/stm')

export function stmCommand({ name, describe, command = process.env.STM_RESEARCH_STM ?? built, config }) {
	let configFile
	const need = () => {
		if (!fs.existsSync(command)) throw new Error(`${name}: no stm at ${command}. Run: dotnet build src/SplashTheMusical.Cli -c Release`)
	}
	return {
		name,
		describe,
		async version() {
			need()
			return (await run(command, ['version'])).stdout.trim().split('\n')[0]
		},
		// The SVG text of a source file. A refused source throws with stm's message.
		async svg(sourceFile) {
			need()
			const args = ['render', sourceFile]
			if (config) {
				if (!configFile) {
					configFile = path.join(fs.mkdtempSync(path.join(os.tmpdir(), 'stm-research-')), 'config.json')
					fs.writeFileSync(configFile, JSON.stringify(config))
				}
				args.push('--config', configFile)
			}
			return (await run(command, args, { maxBuffer: 256 * 1024 * 1024, timeout: 60000 })).stdout
		},
	}
}
