/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp frequency nodes trace elliptical orbits across empty black darkness, linking automatically when in proximity to exchange razor-thin traveling telemetry pulses along glowing chord edges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 0.9 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdSegPulse(vec2 p, vec2 a, vec2 b, float pulseT, out float pGlow) {
  vec2 pa = p - a, ba = b - a;
  float l2 = max(dot(ba, ba), 1e-5);
  float h = clamp(dot(pa, ba) / l2, 0.0, 1.0);
  vec2 pulsePos = a + ba * fract(pulseT);
  pGlow = exp(-length(p - pulsePos) * 55.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);

  float bLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float bMid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  const int NODES = 12;
  vec2 nodePos[NODES];
  for (int i = 0; i < NODES; i++) {
    float fi = float(i);
    float spd = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.2;
    float phase = fi * 0.5235988;
    float rx = 0.35 + 0.28 * sin(fi * 1.7);
    float ry = 0.25 + 0.22 * cos(fi * 2.3);
    nodePos[i] = vec2(cos(tLoop * spd + phase) * rx, sin(tLoop * spd + phase * 1.5) * ry);
  }

  vec3 col = vec3(0.0);
  for (int i = 0; i < NODES; i++) {
    for (int j = i + 1; j < NODES; j++) {
      float dist = length(nodePos[i] - nodePos[j]);
      if (dist < uLinkDist) {
        float fade = smoothstep(uLinkDist, uLinkDist * 0.4, dist);
        float pulseGlow = 0.0;
        float pulseTime = tLoop * uPulseSpeed * 0.3 + float(i + j) * 0.2;
        float d = sdSegPulse(uv, nodePos[i], nodePos[j], pulseTime, pulseGlow);
        float lineCore = 0.0012 / max(d, 0.0003);
        vec3 edgeCol = 0.5 + 0.5 * cos(vec3(0.1, 0.4, 0.8) * 6.283 + float(i) * 0.4 + hueShift * 6.283);
        col += (edgeCol * lineCore * 0.8 + vec3(1.0) * pulseGlow * 2.5) * fade * (1.0 + bLow * 1.8);
      }
    }
  }

  for (int i = 0; i < NODES; i++) {
    float dn = length(uv - nodePos[i]);
    float dotCore = smoothstep(0.016, 0.0, dn);
    float ring = abs(dn - 0.028);
    float ringGlow = smoothstep(0.004, 0.0, ring) * (0.6 + bMid * 1.2);
    col += vec3(0.9, 0.95, 1.0) * dotCore * 2.0 + vec3(0.4, 0.8, 1.0) * ringGlow * 1.5;
  }

  col *= uGlow;
  if (uCenterDim > 0.0) {
    col *= smoothstep(uCenterDim, uCenterDim + 0.12, length(uv));
  }

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
