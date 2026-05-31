import jwt, datetime
import pyperclip

secret = "E49D6D29-3298-4159-8CEB-F68BE7B4D256"

payload = {
    "sub": "23345",
    "name": "Иван Петров",
    "iss": "https://google.com",
    "aud": "report-service",
    "exp": datetime.datetime.utcnow() + datetime.timedelta(hours=1)
}

token = jwt.encode(payload, secret, algorithm="HS256")
print(token)
pyperclip.copy(token)
