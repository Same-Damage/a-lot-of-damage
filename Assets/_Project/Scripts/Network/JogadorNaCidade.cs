using System.Collections.Generic;
using ALotOfDamage.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALotOfDamage.Network
{
    // Um jogador na sala da cidade: só dados, sem visual. Cada um escreve os próprios; a CidadeOnline desenha os outros
    public class JogadorNaCidade : NetworkBehaviour
    {
        public static readonly List<JogadorNaCidade> Presentes = new List<JogadorNaCidade>();

        static NetworkVariable<T> Meu<T>() => new NetworkVariable<T>(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        readonly NetworkVariable<Vector3> destino = Meu<Vector3>();
        readonly NetworkVariable<FixedString64Bytes> jogadorId = Meu<FixedString64Bytes>();
        readonly NetworkVariable<FixedString64Bytes> nome = Meu<FixedString64Bytes>();
        readonly NetworkVariable<FixedString64Bytes> guilda = Meu<FixedString64Bytes>();
        readonly NetworkVariable<FixedString64Bytes> aparencia = Meu<FixedString64Bytes>();
        readonly NetworkVariable<FixedString64Bytes> follower = Meu<FixedString64Bytes>();

        // Duelo ao vivo (RegrasDoDuelo): quem eu desafio (id do jogador), quando vi o par formado e meus pontos
        readonly NetworkVariable<FixedString64Bytes> desafio = Meu<FixedString64Bytes>();
        readonly NetworkVariable<double> prontoEm = Meu<double>();
        readonly NetworkVariable<int> pontos = Meu<int>();

        // Xadrez na taverna: a mesa onde o jogador mexeu por último e um contador que sobe a cada ação aceita pelo servidor.
        // Quem olha a mesma mesa pede a situação nova ao servidor quando o contador muda
        readonly NetworkVariable<FixedString64Bytes> mesa = Meu<FixedString64Bytes>();
        readonly NetworkVariable<int> versaoDaMesa = Meu<int>();

        public string Mesa => mesa.Value.ToString();
        public int VersaoDaMesa => versaoDaMesa.Value;

        public void AvisarMesa(string id)
        {
            if (!IsSpawned || !IsOwner) return;
            Definir(mesa, id);
            versaoDaMesa.Value++;
        }

        public string Desafio => desafio.Value.ToString();
        public double ProntoEm => prontoEm.Value;
        public int Pontos => pontos.Value;

        public void EscreverDuelo(string alvo, double pronto, int meusPontos)
        {
            if (!IsSpawned || !IsOwner) return;
            Definir(desafio, alvo);
            if (prontoEm.Value != pronto) prontoEm.Value = pronto;
            if (pontos.Value != meusPontos) pontos.Value = meusPontos;
        }

        public bool EhMeu => IsOwner;
        public Vector3 Destino => destino.Value;

        public override void OnNetworkSpawn() => Presentes.Add(this);
        public override void OnNetworkDespawn() => Presentes.Remove(this);
        public override void OnDestroy()
        {
            Presentes.Remove(this);
            base.OnDestroy();
        }

        public PresencaNaCidade Presenca() => new PresencaNaCidade
        {
            JogadorId = jogadorId.Value.ToString(), Nome = RegrasDaCidade.NomeParaMostrar(nome.Value.ToString()), Guilda = RegrasDaCidade.NomeParaMostrar(guilda.Value.ToString()),
            Aparencia = aparencia.Value.ToString(), FollowerId = follower.Value.ToString(),
        };

        public void Escrever(Vector3 posicao)
        {
            if (IsSpawned && IsOwner) destino.Value = posicao;
        }

        public void Escrever(PresencaNaCidade p)
        {
            if (!IsSpawned || !IsOwner) return;
            Definir(jogadorId, p.JogadorId);
            Definir(nome, p.Nome);
            Definir(guilda, p.Guilda);
            Definir(follower, p.FollowerId);
            Definir(aparencia, p.Aparencia);
        }

        static void Definir(NetworkVariable<FixedString64Bytes> v, string texto)
        {
            var f = new FixedString64Bytes();
            f.CopyFromTruncated(texto ?? "");
            if (!v.Value.Equals(f)) v.Value = f;
        }
    }
}
