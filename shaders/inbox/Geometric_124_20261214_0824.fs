/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "expandPulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.2 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass) * expandPulse;

  // N-fold kaleidoscopic rotational symmetry
  float sym = floor(symmetry);
  float seg = 6.2831853 / sym;
  float ma = mod(a + t * 0.2, seg) - seg * 0.5;
  ma = abs(ma);
  vec2 p = vec2(cos(ma), sin(ma)) * r;

  vec3 col = vec3(0.0);
  
  // Sacred Geometric Concentric Rings and Star-Polygons
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float targetR = fi * 0.11 * (1.0 + beat * 0.12);
    
    // Concentric wire rings
    float ringDist = abs(r - targetR);
    float ringGlow = 0.004 / (ringDist + 0.008) * wireGlow;
    
    // Overlapping petals / poly shapes
    float petal = abs(p.y - sin(p.x * 12.0 + t + fi) * 0.035);
    float petalGlow = 0.0035 / (petal + 0.012) * wireGlow;
    
    vec3 cCol = hsv(0.55 + fi * 0.08 + hueShift, 0.9, 1.0);
    col += cCol * (ringGlow + petalGlow);
  }

  // Central sacred seed flare
  col += hsv(0.12 + hueShift, 0.9, 1.0) * (0.018 / (r + 0.03)) * (1.0 + beat * 0.8);
  col = col / (1.0 + col * 0.6);

  gl_FragColor = vec4(col, 1.0);
}
