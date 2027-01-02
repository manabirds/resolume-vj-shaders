/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hyperbolic circle inversions fold sacred geometric arches into an infinite luminous mandala cathedral that breathes and rotates continuously into deep three-dimensional space.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tessellation", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "depthZoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 invertCircle(vec2 p, vec2 center, float radius) {
  vec2 d = p - center;
  float r2 = max(dot(d, d), 1e-5);
  return center + d * (radius * radius / r2);
}

vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float rot = tLoop * 0.25;
  mat2 rMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  vec2 p = rMat * uv * scale;

  float bass = audioBass > 0.01 ? audioBass : (0.25 + 0.15 * sin(TIME * 2.0));
  float zoom = depthZoom + 0.2 * sin(tLoop) + 0.3 * bass;
  p *= zoom;

  float N = floor(tessellation);
  float totalDist = 0.0;
  float trap = 1e4;

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float ang = atan(p.y, p.x);
    float seg = 6.2831853 / N;
    ang = mod(ang + seg * 0.5, seg) - seg * 0.5;
    p = length(p) * vec2(cos(ang), sin(ang));
    
    vec2 invCenter = vec2(0.65 + 0.1 * sin(tLoop + fi), 0.0);
    p = invertCircle(p, invCenter, 0.45);
    trap = min(trap, abs(length(p) - 0.5));
    totalDist += length(p) * 0.15;
  }

  float edge = 1.0 / (1.0 + trap * 40.0);
  vec3 col = palette(totalDist * 0.8 + tLoop * 0.1) * edge * 1.3;
  col += vec3(1.0, 0.85, 0.6) * exp(-trap * 70.0) * glowIntensity;

  float vignette = smoothstep(1.3, 0.3, length(uv));
  col *= vignette;
  col = col / (1.0 + col);

  gl_FragColor = vec4(col, 1.0);
}
