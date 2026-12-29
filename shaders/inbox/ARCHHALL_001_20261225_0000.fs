/*{ "ISFVSN": "2.0", "CATEGORIES": [ "ARCHHALL" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer4 / Main Visual] Infinite Neon Arch Corridor with Wet Mirror Floor", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.28318;
  vec3 col = vec3(0.0);
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  if (uv.y < 0.0) {
    uv.y = -uv.y;
    uv.x += sin(uv.y * 20.0 + t) * uReflectBlur;
  }
  float z = mod(uv.y * uScale + t * 2.0, uArchSpacing);
  float arch = abs(abs(uv.x) - 0.4) + abs(uv.y - 0.2);
  float intensity = (uGlow + audioLow * 0.01) / (arch + 0.01) * (1.0 - z / uArchSpacing);
  col += vec3(0.0, 0.8, 1.0) * intensity;
  col += vec3(0.8, 0.1, 0.9) * (uFogDensity * uv.y);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
