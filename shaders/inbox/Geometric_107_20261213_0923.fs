/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Infinite Sacred Polygon Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "polygonSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.7, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float regularPolygonSDF(vec2 p, float n, float radius) {
  float a = atan(p.y, p.x) + 3.14159265;
  float r = 6.2831853 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p) - radius;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.2 + audioBass * 0.4);
  
  vec3 col = vec3(0.0);
  float sides = floor(polygonSides);
  
  // Layered depth rings looping inward seamlessly
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    float z = fract(fi / 16.0 - loopProgress);
    if (z <= 0.005) continue;
    
    float scale = exp((1.0 - z) * 2.8) * 0.08;
    float rot = z * twist * 3.14159265 + sin(loopAngle) * 0.4;
    
    mat2 R = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 rotUV = R * uv;
    
    float dPoly = abs(regularPolygonSDF(rotUV, sides, scale));
    float dCirc = abs(length(uv) - scale * 0.95);
    float d = min(dPoly, dCirc);
    
    float beam = (0.0025 * (1.0 + beat)) / (d + 0.0035);
    beam *= smoothstep(0.0, 0.25, z) * smoothstep(1.0, 0.7, z);
    
    vec3 cTier = mix(laserColor.rgb, accentColor.rgb, sin(fi * 0.8 + loopAngle) * 0.5 + 0.5);
    col += cTier * beam * glowIntensity;
  }
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
