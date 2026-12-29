/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-octave domain-warped perspective wireframe terrain with valley-masked mountain ridges, iso-contours, and horizon bloom",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;
const int OCTAVES = 4;

float warpedTerrain(vec2 p, float breathePhase) {
  vec2 q = p;
  float amp = 0.55;
  float elev = 0.0;
  for (int i = 0; i < OCTAVES; i++) {
    float fi = float(i);
    q += vec2(sin(q.y * 0.65 + breathePhase + fi), cos(q.x * 0.55 - breathePhase)) * 0.35;
    float wave = sin(q.x * (1.1 + fi * 0.6)) * cos(q.y * (0.9 + fi * 0.5));
    elev += wave * amp;
    amp *= 0.52;
    q *= 1.65;
  }
  float breath = 1.0 + 0.14 * sin(breathePhase);
  float valleyMask = smoothstep(0.35, 2.2, abs(p.x));
  return (elev * 0.5 + 0.5) * valleyMask * breath;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float loop8 = TIME * (TAU / 8.0);
  float horizonY = 0.08;

  vec3 col = vec3(0.0);

  if (uv.y < horizonY) {
    float depthDenom = max(horizonY - uv.y, 0.001);
    vec2 p = vec2(uv.x, 1.0) / depthDenom;
    p.y -= TIME * uSpeed;

    float elev = warpedTerrain(p * 0.75, loop8) * uMountainHeight;
    vec2 dispUv = vec2(uv.x, uv.y - elev * 0.14 / (1.0 + p.y * 0.02));
    vec2 pTerrain = vec2(dispUv.x, 1.0) / max(horizonY - dispUv.y, 0.001);
    pTerrain.y -= TIME * uSpeed;

    vec2 gCoord = pTerrain * uGridDensity;
    vec2 gridF = abs(fract(gCoord - 0.5) - 0.5) / max(fwidth(gCoord), vec2(0.0005));
    float lineGrid = 1.0 - min(min(gridF.x, gridF.y), 1.0);

    float isoCoord = elev * 4.5;
    float isoF = abs(fract(isoCoord - 0.5) - 0.5) / max(fwidth(isoCoord), 0.0005);
    float isoFilament = (1.0 - clamp(isoF, 0.0, 1.0)) * smoothstep(0.05, 0.35, elev);

    float forwardPulse = pow(0.5 + 0.5 * sin(pTerrain.y * 0.9 + loop8 * 2.0), 4.0) * (0.3 + bass * 2.2);
    float distFade = exp(-depthDenom * 1.45) * smoothstep(0.002, 0.035, depthDenom);

    vec3 cCyan = vec3(0.10, 0.90, 1.00);
    vec3 cIce = vec3(0.45, 0.76, 1.00);
    vec3 cWhite = vec3(0.95, 0.98, 1.00);

    vec3 wireCol = mix(cCyan, cIce, clamp(elev, 0.0, 1.0));
    wireCol = mix(wireCol, cWhite, clamp(forwardPulse * 0.65, 0.0, 1.0));

    col += wireCol * (lineGrid * 0.85 + isoFilament * 0.75) * (0.65 + forwardPulse) * (0.35 + 0.65 * distFade);
  }

  float horizonBloom = exp(-abs(uv.y - horizonY) * (24.0 / max(uHorizonGlow, 0.25)));
  col += mix(vec3(0.12, 0.72, 1.0), vec3(0.9, 0.97, 1.0), bass) * horizonBloom * uHorizonGlow * (0.45 + bass * 0.9);

  float vignette = 1.0 - smoothstep(0.65, 1.15, length(uv));
  col *= vignette;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
