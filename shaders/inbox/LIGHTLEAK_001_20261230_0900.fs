/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sweeping diagonal anamorphic flare shafts wash full-frame darkness in warm amber and cool teal bokeh discs that drift lazily past an unseen cinema prism before blooming brightly on shutter surges.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float beatBoost = shapeAudio(uAudioMid) * 1.5 + shapeAudio(audioMed) * 1.2;
  vec3 col = vec3(0.0);
  mat2 diagRot = mat2(0.9238, -0.3826, 0.3826, 0.9238);
  vec2 rotUV = diagRot * uv;

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float pOffset = fi * 1.04719755;
    vec2 pos = vec2(sin(t + pOffset * 1.3), cos(t * 0.8 + pOffset)) * vec2(0.85, 0.55);
    pos = diagRot * pos;
    vec2 d = rotUV - pos;

    float streakDist = length(vec2(d.x * (0.08 / max(uStreakLength, 0.1)), d.y * 3.5));
    float streak = exp(-streakDist * 16.0) * 1.4;

    float hexD = sdHex(d * 2.8, 0.22 + 0.08 * sin(t + fi));
    float bokeh = smoothstep(0.02, -0.05, hexD) * 0.8;
    bokeh += exp(-length(d) * 4.5) * 0.6;

    float tFactor = clamp(0.5 + 0.5 * sin(t * 0.5 + fi * 0.7) + (uWarmth - 0.5) * 0.8, 0.0, 1.0);
    vec3 coolCol = vec3(0.1, 0.55, 0.95);
    vec3 warmCol = vec3(1.0, 0.62, 0.22);
    vec3 nodeCol = mix(coolCol, warmCol, tFactor);

    vec2 caOffset = normalize(d + 1e-4) * 0.012;
    float caR = exp(-length(vec2((d.x + caOffset.x) * 0.1, d.y * 3.0)) * 14.0);
    float caB = exp(-length(vec2((d.x - caOffset.x) * 0.1, d.y * 3.0)) * 14.0);

    vec3 totalNode = nodeCol * (streak + bokeh) + vec3(caR * 0.3, 0.0, caB * 0.45);
    col += totalNode * (1.0 + beatBoost * 1.2);
  }

  col *= uGlow;
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
