# Setup do Multiplayer
## Escolher a Máquina a ser o Servidor
De preferência, escolha um computador desktop ou um laptop, pois celulares Android geralmente possuem problemas ao tentarem hostear qualquer coisa.
## Definir o IP do Servidor
Copie o IP da máquina escolhida a ser o servidor, e coloque este IP no campo "Address" do componente Unity Transport, que está dentro do objeto "NetworkManager" (na cena do menu do jogo).
## Port Forwarding
Antes de começar a hostear, certifique-se que a porta da máquina esteja aberta para aceitar as requisições dos clientes dentro da mesma rede.

Por padrão, o Unity deixa a porta 7777 como a porta padrão, mas ela pode ser alterada no campo "Port" do componente "Unity Transport", do objeto "NetworkManager".
## Gerar a Build do Projeto
Depois dessas configurações, salve e gere a build do projeto para a plataforma desejada.

# Como Hostear
1. Inicie o servidor através do menu do jogo ("Multiplayer" -> "Iniciar servidor") na máquina designada a ser o servidor.

2. Após isso, conecte os clientes dentro do jogo ("Multiplayer" -> "Conectar como cliente").

# Troubleshooting
- Certifique-se que o endereço IP do servidor foi escrito corretamente (dê Ctrl+C Ctrl+V no IP para evitar erros de digitação).

- Veja se a porta da máquina do servidor está aberta, pois sem isso, os clientes não conseguem se conectar.

- Cheque se todos os dispositivos estão conectados na mesma rede, seja Wifi ou a cabo, a final, o multiplayer do jogo é inteiramente LAN.