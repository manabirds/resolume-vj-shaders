/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "waveFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Vortex Domain Warping
  a += sin(r * vortexTwist - t) * 1.5;
  vec2 warpUV = vec2(cos(a), sin(a)) * r;
  
  // Layered Liquid Aurora Waves
  float w1 = sin(warpUV.x * 5.0 + t * waveFlow);
  float w2 = cos(warpUV.y * 6.0 - t * 0.8);
  float w3 = sin((warpUV.x + warpUV.y) * 4.0 + t * 1.5 + audioBass);
  
  float plasma = (w1 + w2 + w3) / 3.0;
  
  vec3 col = hsv2rgb(vec3(hueShift + plasma * 0.4 + r * 0.3, colorSaturation, 0.8 + 0.2 * plasma));
  col += hsv2rgb(vec3(hueShift + 0.5, 0.8, 1.0)) * pow(abs(plasma), 4.0) * 0.5;
  
  // Outer Edge Vignette
  col *= smoothstep(1.4, 0.2, r);
  
  gl_FragColor = vec4(col, 1.0);
}
