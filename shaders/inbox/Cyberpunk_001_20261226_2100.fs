/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Volumetric magenta and cyan laser ribbons sweep symmetrically through a towering perspective gateway, casting bright atmospheric reflections against an absolute black stage floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uGateWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float z = fract(1.0 / (abs(uv.y) + 0.05) - t * 0.5);
  float gate = abs(uv.x) / (abs(uv.y) + 0.1);
  float pattern = smoothstep(0.4, 0.45, abs(fract(gate * 5.0 - t * 2.0) - 0.5));
  float bass = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), gate) * pattern * (1.0 / (abs(uv.y) + 0.2)) * (0.5 + bass);
  col *= uGlow;
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
