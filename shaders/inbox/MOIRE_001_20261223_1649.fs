/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High contrast razor-thin laser moire interference pattern.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float fft = shapeAudio(max(uAudioFFT, audioMed));
  
  vec2 center1 = vec2(cos(loop), sin(loop)) * uOffset * 0.3;
  vec2 center2 = -center1;
  
  float r1 = length(uv - center1);
  float r2 = length(uv - center2);
  
  float wave1 = sin(r1 * uDensity * (1.0 + 0.3 * fft) - loop * 2.0);
  float rot = loop * 0.5;
  vec2 rotUV = mat2(cos(rot), -sin(rot), sin(rot), cos(rot)) * uv;
  float grid = sin(rotUV.x * uDensity * 0.8 + rotUV.y * 5.0);
  
  float v = wave1 * grid + sin(r2 * uDensity * 0.6);
  float beam = exp(-abs(v) * uSharpness);
  beam /= max(fwidth(v) * 2.5, 0.005);
  beam = clamp(beam * 0.06, 0.0, 1.2);
  
  vec3 colCyan = vec3(0.0, 1.0, 0.8);
  vec3 colPink = vec3(1.0, 0.15, 0.6);
  vec3 col = mix(colCyan, colPink, sin(r1 * 8.0 - loop) * 0.5 + 0.5) * beam;
  col += vec3(0.9, 0.95, 1.0) * pow(beam, 4.0) * 0.5;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
