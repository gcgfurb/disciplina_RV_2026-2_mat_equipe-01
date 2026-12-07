# Setup do Multiplayer
## Escolher a Máquina a ser o Servidor
De preferência, escolha um computador desktop ou um laptop. Não é recomendado utilizar um celular para hostear, devido a possibilidade de uma conexão mais instável (especialmente se ele estiver sendo utilizado enquanto roda o servidor).
## Definir o IP do Servidor
Copie o IP da máquina escolhida a ser o servidor, e coloque este IP no campo "<i>Address</i>" do componente Unity Transport, que está dentro do objeto "NetworkManager" (na cena do menu do jogo).
## Port Forwarding
Antes de começar a hostear, certifique-se que a porta da máquina esteja aberta para aceitar as requisições dos clientes dentro da mesma rede.

Por padrão, o Unity deixa a porta 7777 como a porta padrão, mas ela pode ser alterada no campo "Port" do componente "Unity Transport", do objeto "NetworkManager".
## Gerar a Build do Projeto
Depois dessas configurações, salve e gere a build do projeto para a plataforma desejada.

# Como Hostear
<b>Existem duas opções de hostear o jogo:</b>

1. <b>Servidor dedicado:</b> Iniciando um servidor dedicado através do menu do jogo ("Multiplayer" -> "Iniciar servidor dedicado") na máquina designada a ser o servidor. <b>A máquina designada a ser o servidor dedicado apenas roda o jogo</b>.

2. <b>Iniciar como host:</b> Iniciando um servidor como host através do menu do jogo ("Multiplayer" -> "Iniciar como host") na máquina designada a ser o servidor. Neste caso, <b>a máquina inicia um servidor, e entra como cliente ao mesmo tempo</b> (assim você pode jogar com os outros enquanto roda um servidor na mesma máquina!).

Após uma dessas opções, conecte os clientes dentro do jogo ("Multiplayer" -> "Conectar como cliente").

# Troubleshooting
- <b>Certifique-se que o endereço IP do servidor foi escrito corretamente</b> (dê Ctrl+C Ctrl+V no IP para evitar erros de digitação).

- <b>Veja se a porta da máquina do servidor está aberta</b>, pois sem isso, os clientes não conseguem se conectar.

- <b>Cheque se todos os dispositivos estão conectados na mesma rede</b>, seja <i>wifi</i> ou a cabo, a final, o multiplayer do jogo é inteiramente LAN.