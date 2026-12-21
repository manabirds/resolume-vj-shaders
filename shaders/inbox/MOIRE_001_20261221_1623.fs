/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Moire Laser Interference",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 6.2831853);
  float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float wave1 = sin(r * uDensity - t * 3.0);
  
  float angle = t * 0.2 + audioBoost * 0.2;
  mat2 rot = mat2(cos(angle), sin(angle), -sin(angle), cos(angle));
  vec2 rotUV = rot * (uv - vec2(uOffset, 0.0));
  float wave2 = sin(rotUV.x * uDensity);
  
  float pattern = wave1 * wave2;
  float val = exp(-abs(pattern) * (uSharpness + audioBoost * 10.0));
  
  vec3 col = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.0, 0.6), sin(r * 5.0 + t) * 0.5 + 0.5) * val;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
