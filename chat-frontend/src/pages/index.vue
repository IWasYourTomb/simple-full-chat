<template>
  <v-container>
    <v-card class="pa-4" max-width="600">
      <v-select
        v-model="roomId"
        :items="rooms"
        label="Выбери комнату"
      />
      <v-divider/>

      <v-card-text>
        <div style="height: 300px; overflow: auto;">
          <div v-for="(msg, index) in messages" :key="index">
             <strong>{{msg.User}}:</strong> {{msg.Text}}
             <span style="font-size: 12px; color: gray;">
               ({{new Date(msg.SentAt).toLocaleTimeString()}})
             </span>
          </div>
        </div>
      </v-card-text>
    <v-card-actions>
      <v-text-field
          v-model="message"
          label="Сообщение"
          @keyup.enter="sendMessage"
          dense
          hide-details
      />
      <v-btn color="primary" @click="sendMessage">Отправить</v-btn>
    </v-card-actions>
    </v-card>
  </v-container>
</template>

<script setup>
  import { ref, watch } from "vue"

  const user = "User" + Math.floor(Math.random() * 1000)
  const message = ref("")
  const messages = ref([])
  const roomId = ref(null)

  const rooms = ref([
    {title: 'Комната 1', value: 1},
    {title: 'Комната 2', value: 2}
  ])

  let socket

  function connectRoom(id) {
    if(socket) socket.close()

    messages.value = []

    socket = new WebSocket(`ws://localhost:5065/ws/${id}`)

    socket.onmessage = (event) => {
      const msg = JSON.parse(event.data)
      messages.value.push(msg)
    }
  }

  function sendMessage() {
    if (!message.value.trim() || !socket) return

    const msg = {User: user, Text: message.value}

    socket.send(JSON.stringify(msg))
    message.value = ''
  }

  watch(roomId, (newVal) => {
    if (newVal !== null) connectRoom(newVal)
  })

</script>
