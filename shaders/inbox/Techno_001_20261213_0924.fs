/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Brutalist Heavy Industrial Metal Gate Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "monolithColumns", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalTint", "TYPE": "color", "DEFAULT": [0.55, 0.6, 0.68, 1.0] },
    { "NAME": "laserRed", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.15, 1.0] }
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.4);
  
  // Interlocking Brutalist pillars
  float colX = uv.x * monolithColumns;
  float colID = floor(colX);
  float localX = fract(colX) - 0.5;
  
  // Alternating vertical sliding motion
  float dir = (mod(colID, 2.0) < 1.0) ? 1.0 : -1.0;
  float slideY = uv.y + tCirc.x * 0.25 * dir;
  
  // Industrial Plate SDF & bevels
  float blockD = max(abs(localX) - 0.38, abs(fract(slideY * 3.0) - 0.5) - 0.42);
  
  // 2.5D Directional Brushed Gunmetal Lighting
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.6, 0.65));
  vec3 N = vec3(sign(localX) * smoothstep(0.3, 0.38, abs(localX)), 0.0, 0.6);
  N = normalize(N);
  
  float diff = clamp(dot(N, lightDir) * 0.5 + 0.5, 0.0, 1.0);
  float spec = pow(clamp(dot(reflect(-lightDir, N), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 16.0 / metalRoughness);
  
  vec3 col = vec3(0.01);
  if (blockD < 0.0) {
    col = metalTint.rgb * (diff * 0.7 + 0.15) + vec3(1.0) * spec * 0.55;
    // Metal brushed texture detail
    col *= 0.85 + 0.15 * sin(localX * 120.0);
  }
  
  // Structural hazard lines & laser gaps
  float laserLine = smoothstep(0.015, 0.0, abs(localX) - 0.375);
  col += laserRed.rgb * laserLine * laserGlow * (1.2 + beat);
  
  // Horizontal security laser beam
  float hLaser = 0.003 / (abs(uv.y - tCirc.y * 0.2) + 0.008);
  col += laserRed.rgb * hLaser * laserGlow * (0.8 + beat);
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
