/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 centerShift = vec2(cos(t), sin(t)) * uOffset * 0.4;
  
  float d1 = length(uv - centerShift);
  float wave1 = sin(d1 * uDensity - t * 2.0);
  
  float ang = t * 0.5;
  vec2 rotUv = vec2(uv.x * cos(ang) - uv.y * sin(ang), uv.x * sin(ang) + uv.y * cos(ang));
  float wave2 = sin(rotUv.x * uDensity + sin(t));
  
  float moire = wave1 * wave2;
  float boost = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5) * 1.5;
  float sharp = uSharpness * (1.0 + boost);
  float lineVal = exp(-abs(moire) * sharp);
  
  vec3 baseCol = hsv2rgb(vec3(hueShift + length(uv) * 0.3 + sin(t)*0.1, 0.85, 1.0));
  vec3 col = baseCol * lineVal * (1.0 + boost * 0.8);
  
  col = smoothstep(0.02, 0.95, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
