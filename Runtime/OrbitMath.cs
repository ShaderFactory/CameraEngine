using UnityEngine;

namespace CameraEngine
{
    public static class OrbitMath
    {
        /// <summary>
        /// Calcula a posição de um ponto em órbita ao redor de uma origem, com base em ângulos de inclinação (pitch), rotação (yaw) e distância.
        /// </summary>
        /// <param name="origin">Ponto central da órbita (posição do alvo).</param>
        /// <param name="pitch">Ângulo de inclinação em graus (rotação no eixo X).</param>
        /// <param name="yaw">Ângulo de rotação em graus (rotação no eixo Y).</param>
        /// <param name="distance">Distância do ponto de origem.</param>
        /// <returns>Posição calculada do ponto em órbita.</returns>
        public static Vector3 CalculateOrbit(Vector3 origin, float pitch, float yaw, float distance)
        {
            Quaternion orbitDirection = Quaternion.Euler(pitch, yaw, 0);
            Vector3 desiredOffset = orbitDirection * new Vector3(0, 0, distance);
            Vector3 positionResult = origin + desiredOffset;
            return positionResult;
        }
    }
}