/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 liquidPalette(float t) {
  vec3 a = vec3(0.5, 0.45, 0.55);
  vec3 b = vec3(0.5, 0.45, 0.45);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float ribCoord = uv.x * uRibs;
  float ribFract = fract(ribCoord) - 0.5;
  float lensNorm = ribFract * 2.0;
  float normalZ = sqrt(max(1.0 - lensNorm * lensNorm, 0.01));
  
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  vec2 refrUV = uv + vec2(lensNorm * uRefraction * (1.0 + audio * 0.4), 0.0);
  
  vec2 flowP = refrUV * 1.8;
  float f1 = sin(flowP.y * 3.0 + t + sin(flowP.x * 2.0));
  float f2 = cos(flowP.x * 2.5 - t * 0.8 + f1);
  float pattern = f1 * 0.5 + f2 * 0.5;
  
  vec3 col = liquidPalette(pattern * uIridescence + refrUV.y * 0.5);
  float spec = pow(max(normalZ * 0.8 + 0.2 * lensNorm, 0.0), 16.0);
  col += vec3(1.0, 0.95, 0.9) * spec * 0.7;
  
  float groove = smoothstep(0.48, 0.42, abs(ribFract));
  col *= (0.7 + 0.3 * groove);
  
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
