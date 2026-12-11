/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "rgbShift", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.33, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  // Horizontal slice glitch displacement
  float sliceId = floor(st.y * sliceDensity);
  float sliceNoise = hash12(vec2(sliceId, floor(t * 4.0)));
  float shiftX = (sliceNoise - 0.5) * (0.2 + audioBass * 0.3) * step(0.6, sliceNoise);
  
  vec2 gUV = st;
  gUV.x += shiftX;
  
  // Scrolling Data Streams
  float stream = step(0.85, fract(gUV.x * 10.0 + sin(sliceId + t * streamSpeed)));
  
  // RGB Split Channels
  float rChannel = smoothstep(0.02, 0.0, abs(gUV.x - rgbShift) - 0.01);
  float gChannel = smoothstep(0.02, 0.0, abs(gUV.x) - 0.01);
  float bChannel = smoothstep(0.02, 0.0, abs(gUV.x + rgbShift) - 0.01);
  
  vec3 baseCol = vec3(rChannel, gChannel, bChannel);
  vec3 glitchCol = hsv2rgb(vec3(hueShift + sliceNoise * 0.2, 0.9, 1.0)) * stream;
  
  vec3 finalCol = baseCol + glitchCol * 1.5;
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(finalCol, alpha);
}
