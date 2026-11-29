/*{
  "DESCRIPTION": "Cyberpunk HUD telemetry scanner and neon hologram rings for Layer 3 overlay",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HUD", "Laser", "Cyberpunk"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "scanWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "gridMix", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot2d(float a) {
  float s = sin(a);
  float c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float zoom = 1.0 - pulse * 0.14;
  vec2 p = uv * zoom;

  float r = length(p);
  float a = atan(p.y, p.x + 1e-5);

  float ringMask = smoothstep(0.16, 0.22, r) * smoothstep(0.62, 0.46, r);
  float rScaled = r * ringDensity * 3.0;
  float rId = floor(rScaled);
  float rFrac = fract(rScaled) - 0.5;

  float dir = mod(rId, 2.0) * 2.0 - 1.0;
  float rotA = a + t * dir * (0.4 + 0.15 * rId);
  float segCount = 6.0 + rId * 4.0;
  float seg = fract(rotA / 6.2831853 * segCount);
  float segGate = smoothstep(0.08, 0.14, seg) * smoothstep(0.88, 0.78, seg);

  float ringLine = exp(-abs(rFrac) * 18.0) * segGate * ringMask;

  float tickAngle = fract(a / 6.2831853 * 48.0) - 0.5;
  float tickBand = smoothstep(0.42, 0.43, r) * smoothstep(0.46, 0.45, r);
  float ticks = exp(-abs(tickAngle) * 14.0) * tickBand;

  float outerRing = exp(-abs(r - 0.47 - pulse * 0.02) * 120.0);
  float innerRing = exp(-abs(r - 0.18 + pulse * 0.01) * 110.0);

  vec2 pr = rot2d(t * 0.25) * p;
  float crossHair = (exp(-abs(pr.x) * 160.0) + exp(-abs(pr.y) * 160.0))
                  * smoothstep(0.14, 0.17, r) * smoothstep(0.55, 0.48, r);

  float sweepAngle = mod(a - t * 1.1, 6.2831853);
  float beam = smoothstep(scanWidth * 1.8, 0.0, sweepAngle) * smoothstep(0.16, 0.22, r) * smoothstep(0.50, 0.44, r);
  float beamEdge = exp(-sweepAngle * 14.0) * smoothstep(0.16, 0.20, r) * smoothstep(0.49, 0.46, r);

  vec2 gp = uv * 12.0;
  gp.y += t * 0.35;
  vec2 gf = abs(fract(gp) - 0.5);
  float gridLine = exp(-min(gf.x, gf.y) * 28.0);
  float cornerFade = smoothstep(0.32, 0.72, length(uv));
  float laserGrid = gridLine * cornerFade * gridMix * 0.45;

  float scanY = sin(uv.y * 180.0 - t * 2.0) * 0.08 + 0.92;

  vec3 cPrimary = hsv2rgb(vec3(fract(0.52 + hueShift), 0.9, 1.0));
  vec3 cAccent  = hsv2rgb(vec3(fract(0.88 + hueShift), 0.85, 1.0));
  vec3 cLaser   = hsv2rgb(vec3(fract(0.58 + hueShift), 0.75, 1.0));

  vec3 col = vec3(0.0);
  col += cPrimary * (ringLine * 1.15 + innerRing * 0.9 + crossHair * 0.45);
  col += cAccent * (outerRing * 1.1 + ticks * 0.85 + beamEdge * 1.2);
  col += mix(cPrimary, cAccent, 0.4) * beam * 0.45;
  col += cLaser * laserGrid;

  col *= scanY * glow * (1.0 + pulse * 0.35);
  col = clamp(col, 0.0, 1.0);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}
