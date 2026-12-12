/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "ambientFloor", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.02, "MAX": 0.3 }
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
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Isometric Hex Grid Transformation
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, uv.y * 2.0) * gridScale;
  vec2 gId = floor(iso);
  vec2 gCoord = fract(iso) - 0.5;

  // Wave height displacement
  float dist = length(gId / gridScale);
  float wave = sin(dist * 4.0 - loopTime * 2.0) * waveHeight + beat * 0.25;

  // Cube facet shading
  float faceTop = step(0.0, -gCoord.y - abs(gCoord.x) * 0.57735);
  float faceLeft = step(0.0, gCoord.x) * (1.0 - faceTop);
  float faceRight = (1.0 - faceTop) * (1.0 - faceLeft);

  vec3 shade = vec3(0.4) * faceTop + vec3(0.25) * faceLeft + vec3(0.12) * faceRight;
  shade += ambientFloor;

  // Glowing cube edges
  float edge = smoothstep(0.42, 0.49, max(abs(gCoord.x * 1.7320508), abs(gCoord.y)));

  vec3 eCol = edgeColor.rgb;
  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(eCol);
    hsv.x = fract(hsv.x + hueShift);
    eCol = hsv2rgb(hsv);
  }

  vec3 col = shade + eCol * (edge * 1.2 + wave * 0.3) * glowIntensity;
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
