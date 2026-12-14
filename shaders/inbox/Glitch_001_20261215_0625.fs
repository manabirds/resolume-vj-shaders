/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
float random(vec2 st) {
  return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  
  float sliceId = floor((uv.y + 1.0) * sliceDensity);
  float noise = random(vec2(sliceId, floor(t * 5.0)));
  
  float shift = (noise - 0.5) * rgbSplit * glitchIntensity * (1.0 + audioHigh * 2.0);
  vec2 offset = vec2(shift, 0.0);
  
  float r = sin((uv.x + offset.x) * 10.0 + t);
  float g = sin(uv.x * 10.0 + t);
  float b = sin((uv.x - offset.x) * 10.0 + t);
  
  vec3 col = vec3(r, g, b) * 0.5 + 0.5;
  vec3 neon = 0.5 + 0.5 * cos(hueShift * 6.28318 + vec3(0.0, 2.0, 4.0));
  col *= neon;
  
  float line = step(0.9, fract((uv.y + t * 0.1) * 20.0));
  col += vec3(line) * 0.3;
  
  gl_FragColor = vec4(col, 1.0);
}
