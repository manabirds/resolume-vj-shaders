/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelZScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserBeat", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec3 edmPalette(float t, float s) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(s, s + 0.4, s + 0.7)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed * 0.5, 8.0);
  float progress = tLoop / 8.0;
  float beat = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.8) * laserBeat;

  float r = length(uv);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 14; i++) {
    float fi = float(i);
    float z = mod(fi * 0.65 - tLoop * tunnelZScale, 9.1);
    float depth = exp(-z * 0.35);
    float scale = (1.0 / (z + 0.25)) * 0.7;
    
    float angle = z * twist * 0.15 + sin(progress * 6.2831853) * 0.3;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 p = rot * uv / scale;

    float dHex = abs(sdHexagon(p, 0.8 + beat * 0.15));
    float beam = 0.012 / max(dHex, 0.002);
    vec3 gateColor = edmPalette(fi * 0.1 + progress, hueShift);
    col += gateColor * beam * depth * glowIntensity;
  }

  float fan = abs(uv.x) - abs(uv.y) * 0.58;
  col += vec3(0.0, 0.8, 1.0) * (0.003 / max(abs(fan), 0.005)) * beat * 0.5;
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
