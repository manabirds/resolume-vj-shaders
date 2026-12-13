/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "laserColorB", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.7, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.6 * audioBass);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  vec3 col = vec3(0.0);
  float numLayers = gateCount;

  for (float i = 0.0; i < 12.0; i++) {
    if (i >= numLayers) break;
    float z = fract(loopProgress + i / numLayers);
    float depth = 1.0 - z;
    float scale = exp(depth * 3.2);
    float rotAng = sin(tLoop + depth * 2.0) * tunnelTwist * 0.8;
    mat2 rMat = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
    vec2 p = rMat * uv * scale;

    float dHex = abs(sdHexagon(p, 1.25 + beat * 0.35)) - 0.035;
    float beam = 0.025 / (max(dHex, 0.001) + 0.02);
    beam *= smoothstep(0.05, 0.45, depth) * (1.0 - smoothstep(0.85, 1.0, depth));

    vec3 cGate = mix(laserColorA.rgb, laserColorB.rgb, 0.5 + 0.5 * sin(i * 1.5 + hueShift * 6.283 + tLoop));
    col += cGate * beam * glowIntensity * (0.8 + 0.4 * audioHigh);
  }

  float crossBeam = 0.015 / (abs(uv.x * uv.y) + 0.015);
  col += laserColorA.rgb * crossBeam * (0.15 + 0.3 * beat);
  col = col / (1.0 + col * 0.45);

  gl_FragColor = vec4(col, 1.0);
}
