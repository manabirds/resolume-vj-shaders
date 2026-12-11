/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy Brutalist Industrial Blast Gate Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "monolithScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.5, "MAX": 7.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.15, 1.0] },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  float gateSlide = sin(t) * 0.18 + (audioBass * 0.06);

  vec2 p = uv * monolithScale;
  vec2 leftGateUV = p - vec2(-0.8 - gateSlide, 0.0);
  vec2 rightGateUV = p - vec2(0.8 + gateSlide, 0.0);

  float dLeft = boxSDF(leftGateUV, vec2(0.75, 1.5));
  float dRight = boxSDF(rightGateUV, vec2(0.75, 1.5));
  float dGate = min(dLeft, dRight);

  vec2 gN = vec2(dLeft < dRight ? leftGateUV.x : rightGateUV.x, p.y);
  vec3 normal = normalize(vec3(gN * 0.8, 0.7));
  vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.9));
  float spec = pow(max(dot(normal, lightDir), 0.0), 16.0) * metallicRoughness;

  float gateShape = smoothstep(0.02, 0.0, dGate);
  float ribLines = smoothstep(0.04, 0.0, abs(fract(p.y * 3.0) - 0.5) - 0.35) * gateShape;
  vec3 metal = steelColor.rgb * (0.3 + ribLines * 0.2 + spec * 0.7) * gateShape;

  float centerLaser = 0.005 / (abs(p.x) + 0.02) * laserGlow;
  float horizBeam = 0.003 / (abs(p.y - sin(t * 2.0) * 0.8) + 0.02) * laserGlow;
  vec3 laser = laserColor.rgb * (centerLaser + horizBeam) * (1.1 + audioBass * 0.6);

  vec3 col = metal + laser;
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
