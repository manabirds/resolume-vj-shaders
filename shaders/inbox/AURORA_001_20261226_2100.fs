/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Shimmering emerald and deep violet aurora curtains undulate across the full viewport, driven by layered multi-frequency noise functions that ripple organically from top to bottom.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
float noise(vec2 p) { return sin(p.x) * cos(p.y); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float n = 0.0;
  float amp = 1.0;
  vec2 p = vec2(uv.x * uScale, uv.y * 0.4 + t);
  for (int i = 0; i < 3; i++) {
    n += noise(p) * amp;
    p *= 2.0;
    amp *= 0.5;
  }
  float wave = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.2);
  float audioBoost = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = mix(vec3(0.05, 0.8, 0.5), vec3(0.4, 0.1, 0.9), uv.y + 0.5) * wave * uIntensity * (1.0 + audioBoost);
  gl_FragColor = vec4(col, 1.0);
}
