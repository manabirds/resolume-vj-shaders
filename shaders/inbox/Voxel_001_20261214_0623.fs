/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric Voxel Wave Background",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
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
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * scale;
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  vec2 hId = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? hC.xy : hC.zw + 0.5;
  vec2 local = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? h.xy : h.zw;

  float distCenter = length(hId) * 0.18;
  float wave = sin(distCenter * 4.0 - t) * cos(hId.x * 0.4 + t * 0.5);
  wave += (audioVolume + beat) * 0.4 * sin(hId.y * 0.5 - t * 2.0);
  float height = (wave * 0.5 + 0.5) * waveHeight;

  float a = atan(local.y, local.x);
  float sector = mod(floor((a + 3.14159265 / 6.0) / (3.14159265 / 3.0)), 6.0);

  float faceShade = 0.25;
  if (sector == 1.0 || sector == 2.0) faceShade = 0.85;
  else if (sector == 0.0 || sector == 5.0) faceShade = 0.5;

  vec3 baseCol = mix(primaryColor.rgb, accentColor.rgb, clamp(height / 1.5, 0.0, 1.0));
  vec3 col = baseCol * faceShade * (0.3 + 0.7 * height);

  float edgeDist = abs(max(abs(local.x) * 1.7320508 + abs(local.y), abs(local.y) * 2.0) - 1.0);
  float edge = smoothstep(0.12, 0.0, edgeDist);
  vec3 neon = mix(primaryColor.rgb, accentColor.rgb, sin(t + distCenter) * 0.5 + 0.5);
  col += neon * edge * edgeGlow * (1.0 + glowPulse * beat * 1.5);

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
