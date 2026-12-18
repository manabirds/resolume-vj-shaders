/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 3.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c,-s,s,c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float audio = pow(clamp(max(uAudioFFT, audioHigh), 0.0, 1.0), 2.5);
  vec2 center1 = vec2(sin(t), cos(t)) * (uOffset * 0.4);
  vec2 center2 = -center1;
  
  float d1 = length(uv - center1);
  float d2 = length(uv - center2);
  
  float wave1 = sin(d1 * uDensity - t * 2.0);
  vec2 rotUV = rot(t * 0.5) * uv;
  float wave2 = sin(rotUV.x * uDensity + sin(d2 * 12.0));
  
  float interference = (wave1 + wave2) * 0.5;
  float beam = exp(-abs(interference) * (uSharpness + audio * 10.0));
  
  vec3 colA = vec3(0.05, 0.95, 1.0);
  vec3 colB = vec3(1.0, 0.05, 0.6);
  vec3 col = mix(colA, colB, sin(d1 * 4.0 + hueShift * 6.28) * 0.5 + 0.5) * beam * 1.6;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
