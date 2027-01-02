/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Symmetrical glowing rounded light arches recede infinitely over a glossy wet mirror floor reflecting neon hues.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = TIME * uSpeed * 1.5;
  vec3 col = vec3(0.0);
  
  if (uv.y < 0.0) {
    uv.y = -uv.y - uReflectBlur * 0.1;
  }
  
  float z = uArchSpacing / (abs(uv.y) + 0.1) + t;
  float slice = fract(z);
  float archShape = abs(abs(uv.x) - 0.6);
  
  float audioBeat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float archGlow = smoothstep(0.05, 0.0, archShape) * smoothstep(0.1, 0.0, abs(slice - 0.5));
  
  vec3 archColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.7), sin(z * 0.5) * 0.5 + 0.5);
  col += archColor * archGlow * uGlow * (1.0 + audioBeat * 2.0);
  
  float fog = exp(-uFogDensity * abs(uv.y));
  col *= fog;
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
