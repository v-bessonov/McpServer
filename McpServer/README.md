https://ollama.com/download/windows

Run a model locally:


ollama pull embeddinggemma
ollama run llama3

ollama serve

http://localhost:11434


/?


ollama run qwen3.5:0.8b


curl http://localhost:11434/api/chat -d '{
"model": "qwen3.5:0.8b",
"messages": [
{ "role": "user", "content": "hello" }
],
"think": false,
"stream": false
}'


curl http://localhost:11434/api/embed \
-d '{
"model": "embeddinggemma",
"input": "Why is the sky blue?"
}'