import { test } from 'node:test'
import assert from 'node:assert/strict'
import { curveNames } from './curve-names.mjs'

const all = "'basis' | 'linear' | 'rounded'"
const flowchart = union => `export interface FlowchartDiagramConfig extends BaseDiagramConfig {
    /**
     * Defines how mermaid renders curves for flowcharts.
     *
     */
    curve?: ${union};
    padding?: number;
}
`
const grid = union => `export interface GridLayoutConfig {
    /**
     * Curve style used to render grid edges.
     */
    curve?: ${union};
}
`

test('reads the flowchart curve when it is the only one, as in mermaid 12.3.0', () => {
	assert.deepEqual(curveNames(flowchart(all)), ['basis', 'linear', 'rounded'])
})

test('reads the flowchart curve beside a grid curve with the same names, as in mermaid 12.4.1', () => {
	assert.deepEqual(curveNames(grid(all) + flowchart(all)), ['basis', 'linear', 'rounded'])
})

test('fails when no interface declares a curve', () => {
	assert.throws(() => curveNames('export interface FlowchartDiagramConfig {\n    padding?: number;\n}\n'), /0 curve types in FlowchartDiagramConfig; expected 1. Declarations: none/)
})

test('fails when only another interface declares a curve', () => {
	assert.throws(() => curveNames(grid(all)), /0 curve types in FlowchartDiagramConfig; expected 1. Declarations: GridLayoutConfig \(line 5\)/)
})

test('fails when another curve lists other names', () => {
	assert.throws(() => curveNames(grid("'basis' | 'linear'") + flowchart(all)), /GridLayoutConfig's curve \(line 5\) lists basis linear, FlowchartDiagramConfig's lists basis linear rounded/)
})

test('fails when another curve lists the names in another order', () => {
	assert.throws(() => curveNames(flowchart(all) + grid("'linear' | 'basis' | 'rounded'")), /GridLayoutConfig's curve/)
})

test('fails when a curve is not a union of names', () => {
	assert.throws(() => curveNames(flowchart('CurveName')), /line 6 declares curve as CurveName;, not a union of names/)
})
