/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer4 / Main Visual] Infinite glowing neon arches with wet mirror floor.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float z = mod(TIME * uSpeed * 2.0, 8.0);
  vec3 col = vec3(0.0);
  float audioB = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float yCoord = uv.y;
  if (yCoord < 0.0) {
    yCoord = -yCoord + uReflectBlur * sin(uv.x * 10.0 + TIME);
  }
  float depth = 1.0 / (abs(yCoord) + 0.1);
  float arch = abs(fract((uv.x * 2.0) * uArchSpacing + z) - 0.5);
  float archLine = smoothstep(0.05, 0.0, arch) * depth;
  vec3 neonCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.6), sin(z + uv.x) * 0.5 + 0.5);
  col += neonCol * archLine * (1.0 + audioB * 2.0);
  col *= exp(-uFogDensity * depth * 0.1);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
