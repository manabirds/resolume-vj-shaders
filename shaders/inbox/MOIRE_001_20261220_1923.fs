/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Moire Interference Laser Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float ang = loopProg * 6.2831853;
  vec2 rotCenter = vec2(cos(ang), sin(ang)) * (uOffset * 0.35);
  
  float r = length(uv - rotCenter);
  float wave1 = sin(r * uDensity * 3.14159 - ang * 2.0);
  
  float gridRot = ang * 0.5;
  mat2 rotMat = mat2(cos(gridRot), -sin(gridRot), sin(gridRot), cos(gridRot));
  vec2 rotUV = rotMat * uv;
  float wave2 = sin(rotUV.x * uDensity * 3.14159);
  
  float audioKick = pow(clamp(uAudioFFT + audioBass, 0.0, 1.0), 2.5) * 1.5;
  float pattern = wave1 * wave2;
  float beam = exp(-abs(pattern) * (uSharpness + audioKick * 8.0));
  
  float fw = fwidth(pattern);
  beam = mix(beam, smoothstep(fw, 0.0, abs(pattern)), 0.35);
  
  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + 0.55 + r * 0.4), 0.8, 1.0));
  vec3 col = mix(baseCol, primaryColor.rgb, 0.4) * beam * 1.8;
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.09, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
