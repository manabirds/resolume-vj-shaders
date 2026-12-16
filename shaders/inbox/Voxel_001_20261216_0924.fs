/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (1.0 + audioBass);

  // Isometric Projection Matrix
  vec2 p = uv * gridScale;
  vec2 iso = vec2(p.x * 1.73205 - p.y, p.x * 1.73205 + p.y) * 0.5;
  vec2 id = floor(iso);
  vec2 f = fract(iso);

  // Seamless Wave Modulation
  float distOrigin = length(id * 0.15);
  float wave = sin(distOrigin * 3.0 - loopAng + beat * 0.4) * cos(id.x * 0.3 + id.y * 0.3 + loopAng * 0.5);
  wave *= waveHeight;

  // Facet Shading within Isometric Diamond
  float faceTop = step(f.x + f.y, 1.0);
  float faceRight = step(f.x, f.y);
  float faceLeft = 1.0 - faceRight;

  vec3 faceColor = vec3(0.0);
  float shade = 0.15;
  if (faceTop > 0.5) {
    shade = 0.85 + wave * 0.15;
  } else if (faceRight > 0.5) {
    shade = 0.45;
  } else {
    shade = 0.25;
  }

  // Sharp Edge Neon Wire
  float edge = smoothstep(0.06, 0.0, abs(f.x - 0.5)) + smoothstep(0.06, 0.0, abs(f.y - 0.5));
  edge += smoothstep(0.08, 0.0, abs(f.x + f.y - 1.0));

  float hue = fract(hueShift + colorCycle * 0.5 + wave * 0.2 + id.x * 0.02 + id.y * 0.02);
  vec3 neon = hsv2rgb(vec3(hue, 0.9, 1.0)) * primaryColor.rgb;

  vec3 col = neon * shade * 0.4 + neon * edge * edgeGlow * (1.2 + audioHigh * 0.5);
  // Vignette
  col *= smoothstep(1.3, 0.3, length(uv));

  gl_FragColor = vec4(col, 1.0);
}
