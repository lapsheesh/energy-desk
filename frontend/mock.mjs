import { mock } from './src/api/mockTickets.js'
import assert from 'node:assert/strict'

for (const mode of ['400', '500', 'offline']) {
  await assert.rejects(mock('GET', null, mode), error => {
    console.log(mode, 'GET', error.message)
    return error.message.startsWith(mode === 'offline' ? 'Нет связи' : mode)
  })
}
for (const mode of ['empty', 'ok']) {
  const rows = await mock('GET', null, mode)
  console.log(mode, 'GET', rows.length)
  assert.equal(rows.length, mode === 'empty' ? 0 : 2)
}
const ticket = await mock('POST', {
  title: 'Сверка показаний УУ-34',
  siteId: 2,
  description: 'Сопоставить номер и показания с ведомостью.'
})
assert.equal(ticket.status, 'New')
assert.equal((await mock('GET'))[0].number, ticket.number)
console.log('POST', ticket.number)
