/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Infinite wireframe hexagonal tunnel with continuous seamless flight",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - 1.0, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv) + 1e-4;
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float aud = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  float sector = TWO_PI / uSegments;
  float polyA = abs(mod(a + sin(tLoop * TWO_PI) * 0.3, sector) - 0.5 * sector);
  float polyDist = r * cos(polyA);

  float z = 1.0 / polyDist + tLoop * 4.0;
  float zGrid = abs(fract(z) - 0.5) / max(fwidth(z), 0.001);
  float rings = smoothstep(1.2, 0.0, zGrid);

  float rayGrid = abs(fract(a / sector) - 0.5) / max(fwidth(a / sector), 0.001);
  float struts = smoothstep(1.5, 0.0, rayGrid);

  float depthFade = smoothstep(0.0, 0.6, polyDist) * smoothstep(1.4, 0.5, polyDist);
  vec3 col = (rings * 1.2 + struts * 0.8) * accentColor.rgb * depthFade * uGlow;
  col += hsv2rgb(vec3(hueShift + z * 0.05, 0.8, 1.0)) * rings * (0.5 + aud);

  col = col / (1.0 + col * 0.7);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
