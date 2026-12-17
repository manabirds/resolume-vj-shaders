/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 5.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReact", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gv = iso * uv * gridScale;
  vec2 id = floor(gv);
  vec2 f = fract(gv) - 0.5;
  
  float distOrigin = length(id * 0.1);
  float h = sin(distOrigin * 3.0 - t) * cos(id.x * 0.3 + t * 0.5) * waveHeight;
  h += pow(audioBass, 2.0) * audioReact * 0.5;
  
  float face = 0.0;
  vec3 faceShade = vec3(0.05);
  if (f.y > -f.x * 0.577 && f.y > f.x * 0.577) {
    faceShade = vec3(0.25); // Top
  } else if (f.x < 0.0) {
    faceShade = vec3(0.12); // Left
  } else {
    faceShade = vec3(0.18); // Right
  }
  
  float edge = smoothstep(0.08, 0.02, min(abs(f.x), min(abs(f.y - f.x*0.577), abs(f.y + f.x*0.577))));
  vec3 neon = hsv(hueShift + h * 0.4 + length(id)*0.02, 0.9, 1.0);
  vec3 col = faceShade * (0.8 + 0.4 * h) + neon * edge * edgeGlow * (1.0 + audioHigh * 1.2);
  
  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
