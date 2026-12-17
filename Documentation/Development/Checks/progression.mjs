// Leave a Light reference model. Node only. Optional first argument is the
// editor's Library/Storm/places.txt export. Does not load or execute Unity.
// Each bit represents a fully acquired document/reward. Reading a prompt,
// backing out and changing a local answer never set one of these bits.
import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'

const names = [
  'ShelterNotice', 'MarketRota', 'WestLetter', 'BedtimeDrawing', 'PaperWindow',
  'HookDrawer', 'StopTicket', 'ClockCards', 'EastChit', 'ShedDial', 'OutboundSheet',
  'PlateEnvelopes', 'VisorLetter', 'TracingNote', 'Tracing', 'DispatchFolio',
  'ShelterSignal', 'TallySlot', 'HallRegister', 'LookoutLog', 'RelayTranscript',
  'PumpLog', 'RangerReport'
]
const ids = names.map((_, i) => i)
const flag = id => 1 << id
const mask = list => list.reduce((m, i) => m | flag(i), 0)
const has = (state, id) => !!(state & flag(id))
const optional = [0, 1, 18, 19, 20, 21, 22]
const ends = mask([16, 17])

// Physical gates only. Both leaves of an exterior door share the same token.
// A successful seat entry for a player on either side supplies the visor note.
const gates = [
  [2,  '159 River Road',    253, 254],
  [5,  '111 Cedar Avenue',   47,  48],
  [9,  '175 River Road',    317, 318],
  [11, 'Cedar 20 · FN 384',  19],
  [12, '183 River Road',    349, 350],
  [14, '167 River Road',    285, 286]
]
const gateKey = new Map()
for (const [leaf, , ...doors] of gates) for (const door of doors) gateKey.set(door, leaf)
assert.equal(gateKey.size, 11)

function inspectScene(path) {
  const registry = readFileSync(path, 'utf8').trim().split(/\r?\n/).map(line => line.split('|'))
  function verify(id, kind, label, locked, lamp) {
    const row = registry[id]
    assert.equal(Number(row[0]), id)
    assert.equal(row[1], kind)
    assert.equal(row[2].replace(/\s+/g, ' '), label)
    assert.equal(row[3] === 'True', locked)
    if (lamp !== undefined) assert.equal(row[6] === 'True', lamp)
  }
  for (const [, label, ...doors] of gates)
    for (const id of doors) verify(id, doors.length === 2 ? 'Door' : 'Car', label, true)
  for (const [id, address] of [[29,'107 Cedar Avenue'],[229,'153 River Road'],[301,'171 River Road']]) {
    verify(id, 'Door', address, false)
    verify(id + 1, 'Door', address, false)
  }
  verify(219, 'Door', '149 Cedar Avenue shed', false)
  const rooms = ['sitting room', 'kitchen', 'bedroom', 'washroom']
  for (let i = 0; i < 4; i++) verify(257+i, 'Lamp', '159 River Road ' + rooms[i], false, false)
  for (const [id, label] of [[0,'Community Hall'],[3,'Hemlock Lookout'],[5,'Mill tally office'],
    [7,'North Spur Relay'],[9,'Pump House'],[11,'Ranger Office']]) verify(id, 'Door', label, false)
  console.log('PASS scene export. Five linked locks, one locked vehicle, four room switches, open starts, shed and public buildings.')
}
if (process.argv[2]) inspectScene(process.argv[2])

// Prerequisites include physical access and carried paper evidence.
// No shelter, market or remote evidence required.
const needs = {
  3:[2], 4:[2,3], 5:[4], 6:[5], 7:[5,6],
  9:[8], 10:[9], 11:[9,10], 12:[11], 13:[12], 14:[12,13],
  15:[6,7,13,14], 16:[15], 17:[15]
}
const required = ids.map(id => mask(needs[id] ?? []))

// Four bits for room switches, two for aimed + lit, zero-based option indices.
// For 12 the test value is the index of the newly occupied front seat.
// For 16 and 17 the test value is 1 only on explicit final confirmation.
function acquire(state, id, value) {
  if (state & ends || has(state,id)) return state
  if ((state & required[id]) !== required[id]) return state
  switch(id) {
    case 4:  if (value !== 0b1010) return state; break
    case 5:  if (value !== 2) return state; break
    case 7:  if (value !== 1) return state; break
    case 9:  if (value !== 496) return state; break
    case 11: if (value !== 0) return state; break
    case 12: if (value !== 0 && value !== 1) return state; break
    case 14: if (value !== 3) return state; break
    case 15: if (value !== 1) return state; break
    case 16: case 17: if (value !== 1) return state; break
  }
  return state | flag(id)
}

// Independent solution from evidence. A puzzle must have one unique answer.
function unique(options, predicate) {
  assert.equal(options.filter(predicate).length, 1)
  return options.findIndex(predicate)
}
const stamps = {Ax:6, Pine:4, Moon:9}
const outbound = ['FN 384','FN 349','FM 394']
const westSeats = [7,14,12], eastSeats = [8,13,14]
const solution = {
  4: mask([1,3]),  // kitchen, washroom
  5: unique([[1,1],[2,2],[2,1]], ([holes,nicks]) => holes===2 && nicks===1),
  7: unique([33,14,21], minute => minute < 20),
  9: Number(['Pine','Moon','Ax'].map(mark => stamps[mark]).join('')),
  11: unique(['FN 384','FN 348','FM 384'], plate => outbound.includes(plate)),
  12: 0,
  14: 1 | 2, // aimed AND lit
  15: unique([7,14,13], seat => westSeats.includes(seat) && eastSeats.includes(seat)),
  16: 1, 17: 1
}
const domains = {4:16, 5:3, 7:3, 9:1000, 11:3, 12:2, 14:4, 15:3, 16:2, 17:2}
const answer = id => solution[id] ?? 0
const submit = (state, id) => acquire(state, id, answer(id))
console.log('PASS unique solutions.', Object.entries(solution).map(([id,v]) => names[id]+'='+v).join(' '))

// Independent oracle. Every core state is a prefix of each of two rounds.
// Additional optional records commute with both. An ending freezes the round.
const west = [2,3,4,5,6,7], east = [8,9,10,11,12,13,14]
const core = mask([...west,...east])
const allowedStates = new Map()
for (let subset=0; subset<2**optional.length; subset++) {
  const side = mask(optional.filter((_,i) => has(subset,i)))
  const free = mask(optional) & ~side
  for (let w=0; w<=west.length; w++) for (let e=0; e<=east.length; e++) {
    const state = side | mask(west.slice(0,w)) | mask(east.slice(0,e))
    const next = w === west.length && e === east.length ? flag(15)
      : (w < west.length ? flag(west[w]) : 0) | (e < east.length ? flag(east[e]) : 0)
    allowedStates.set(state, free | next)
  }
  const ready = side | core | flag(15)
  allowedStates.set(ready, free | ends)
  allowedStates.set(ready | flag(16), 0)
  allowedStates.set(ready | flag(17), 0)
}

// Discover every state from a clean start, checking all proper and improper inputs.
// BFS processes states in order by total successful acquisitions.
const paths = new Map([[0,1n]])
const edges = new Map()
let checks = 0, transitions = 0, races = 0, completed = 0n, shortest = 0n
for (const [state, ways] of paths) {
  const allowed = allowedStates.get(state)
  assert.ok(allowed !== undefined, 'unexpected reachable state '+state)
  if (state & ends) {
    completed += ways
    if (!(state & mask(optional))) shortest += ways
  }
  const next = []
  let actual = 0
  for (const id of ids) {
    const expected = has(allowed,id) ? state | flag(id) : state
    for (let v=0; v<(domains[id] ?? 1); v++) {
      const valid = id === 12 || v === answer(id)
      const result = acquire(state,id,v)
      if (result !== (valid ? expected : state))
        assert.fail('state='+state+' action='+names[id]+' input='+v+' next='+result)
      checks++
    }
    const dest = submit(state,id)
    if (dest===state) continue
    assert.equal(submit(dest,id),dest,'a repeated request must be idempotent')
    assert.equal(dest & state,state,'no shared evidence may disappear')
    assert.notEqual(dest & ends,ends,'one ending only')
    actual |= flag(id)
    next.push(dest)
    paths.set(dest, (paths.get(dest) ?? 0n) + ways)
    transitions++
  }
  assert.equal(actual,allowed)
  edges.set(state,next)

  // Two simultaneous valid actions, serialized by the host. Different endings
  // are exclusive. The first ending freezes the round, including side records.
  const enabled = ids.filter(id => has(actual,id))
  for (const a of enabled) for (const b of enabled) {
    const ab = submit(submit(state,a),b)
    const ba = submit(submit(state,b),a)
    if (has(ends,a) && has(ends,b)) {
      assert.equal(ab,state|flag(a))
      assert.equal(ba,state|flag(b))
    } else if (has(ends,a) || has(ends,b)) {
      const boundary = has(ends,a) ? a : b
      const side = boundary === a ? b : a
      assert.ok(optional.includes(side))
      assert.equal(submit(submit(state,boundary),side),state | flag(boundary))
      assert.equal(submit(submit(state,side),boundary),state | flag(boundary) | flag(side))
    } else assert.equal(ab,ba)
    races++
  }
  // Every front/back pair must become accessible together and stay that way.
  for (const [key, , ...doors] of gates) for (const door of doors)
    assert.equal(has(state,gateKey.get(door)),has(state,key))
}
assert.equal(paths.size, allowedStates.size)
assert.equal(shortest, 3432n) // C(13,6) ways to interleave rounds x two endings.

// Backward reachability tests each unfinished state for both endings.
const reachableEnds = new Map()
for (const [state, children] of [...edges].reverse()) {
  const finish = children.reduce((m,next) => m | reachableEnds.get(next), state & ends)
  assert.equal(finish, (state & ends) || ends, 'blocked ending at '+state)
  reachableEnds.set(state,finish)
}
console.log('PASS',paths.size,'states,',transitions,'progress edges,',checks,'input checks,',races,'ordered same-state action pairs.')
console.log('PASS',shortest.toString(),'shortest routes,',completed.toString(),'full or partial optional-record permutations.')
console.log('PASS both endings reachable from every unfinished state. Confirmed endings absorb further progress.')

