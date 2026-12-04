import { useState } from 'react'

type Message = { from: 'you' | 'agent'; text: string }

const sessionId = crypto.randomUUID()

export default function App() {
  const [messages, setMessages] = useState<Message[]>([])
  const [input, setInput] = useState('')
  const [reply, setReply] = useState('')

  async function send() {
    const message = input
    setInput('')
    setMessages(m => [...m, { from: 'you', text: message }])

    const response = await fetch('/api/chat', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ sessionId, message }),
    })

    const reader = response.body!.getReader()
    const decoder = new TextDecoder()
    let text = ''

    while (true) {
      const { done, value } = await reader.read()
      if (done) break
      text += decoder.decode(value, { stream: true })
      setReply(text)
    }

    setMessages(m => [...m, { from: 'agent', text }])
    setReply('')
  }

  return (
    <div className="min-h-screen bg-gray-100">
      <div className="mx-auto flex h-screen max-w-2xl flex-col p-4">
        <h1 className="mb-4 text-2xl font-bold text-gray-800">Customer service support</h1>

        <div className="flex-1 space-y-3 overflow-y-auto">
          {messages.map((m, i) => (
            <Bubble key={i} message={m} />
          ))}
          {reply && <Bubble message={{ from: 'agent', text: reply }} />}
        </div>

        <div className="mt-4 flex gap-2">
          <input
            value={input}
            onChange={e => setInput(e.target.value)}
            placeholder="Type your message..."
            className="flex-1 rounded-full border border-gray-300 bg-white px-4 py-2 outline-none focus:border-blue-500"
          />
          <button
            onClick={send}
            className="rounded-full bg-blue-600 px-5 py-2 font-medium text-white hover:bg-blue-700"
          >
            Send
          </button>
        </div>
      </div>
    </div>
  )
}

function Bubble({ message }: { message: Message }) {
  const isYou = message.from === 'you'

  return (
    <div className={isYou ? 'flex justify-end' : 'flex justify-start'}>
      <div
        className={
          isYou
            ? 'max-w-[75%] rounded-2xl rounded-br-sm bg-blue-600 px-4 py-2 text-white'
            : 'max-w-[75%] rounded-2xl rounded-bl-sm bg-white px-4 py-2 text-gray-800 shadow-sm'
        }
      >
        <p className="mb-1 text-xs font-semibold opacity-70">{isYou ? 'You' : 'Support agent'}</p>
        <p className="whitespace-pre-wrap">{message.text}</p>
      </div>
    </div>
  )
}