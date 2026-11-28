/*{
  "DESCRIPTION": "Controlled chromatic aberration bars, CRT scanline interference, and fragmented data glitch blocks for Layer 3 overlays.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Glitch", "Overlay"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineMix", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "frameFocus", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#ifdef GL_ES
precision highp float;
#endif

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 hue2rgb(float h) {
  return clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
}

float dataLayer(vec2 uv, float t, float dens, float pAmt) {
  float rowId = floor(uv.y * mix(10.0, 32.0, dens));
  float rowRand = hash11(rowId + floor(t * 0.4) * 0.37);
  float smoothT = t * (0.35 + 0.65 * rowRand);
  vec2 grid = vec2(mix(8.0, 28.0, dens), mix(14.0, 40.0, dens));
  vec2 shifted = vec2(uv.x + smoothT * (rowRand - 0.5) * 0.8, uv.y);
  vec2 cellId = floor(shifted * grid);
  vec2 cellUv = fract(shifted * grid);

  float cellSeed = hash21(cellId + floor(t * 0.25) * 0.13);
  float activeThresh = mix(0.86, 0.56, dens * 0.7 + pAmt * 0.3);
  float isBlock = smoothstep(activeThresh - 0.05, activeThresh + 0.05, cellSeed);

  float barX = smoothstep(0.06, 0.12, cellUv.x) * (1.0 - smoothstep(0.88, 0.94, cellUv.x));
  float barY = smoothstep(0.18, 0.28, cellUv.y) * (1.0 - smoothstep(0.72, 0.82, cellUv.y));

  float subStream = smoothstep(0.35, 0.65, sin(cellUv.x * 18.8495 + t * 3.0 + cellSeed * 6.283) * 0.5 + 0.5);
  float micro = mix(1.0, subStream, step(0.5, fract(cellSeed * 17.3)));

  return isBlock * barX * barY * micro;
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = uv * 2.0 - 1.0;
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec2 p = vec2(centered.x * aspect, centered.y);

  float t = TIME * speed;

  float waveBand = sin(uv.y * 12.0 - t * 1.4) * 0.5 + 0.5;
  float tearOffset = (waveBand - 0.5) * 0.03 * chromaSplit * (0.4 + 0.6 * pulse);

  float split = (0.008 + 0.024 * chromaSplit) * (0.6 + 0.4 * pulse);
  float rSig = dataLayer(uv + vec2(split + tearOffset, 0.0), t, blockDensity, pulse);
  float gSig = dataLayer(uv + vec2(tearOffset, 0.0), t, blockDensity, pulse);
  float bSig = dataLayer(uv + vec2(-split + tearOffset, 0.0), t, blockDensity, pulse);

  float dist = length(p * vec2(0.85, 1.1));
  float centerMask = mix(1.0, smoothstep(1.35, 0.25, dist), frameFocus);

  float bx = abs(p.x);
  float by = abs(p.y);
  float frameBox = smoothstep(0.008, 0.002, abs(max(bx - 0.85, by - 0.55)));
  float cornerCut = step(0.55, bx) + step(0.32, by);
  float brackets = frameBox * clamp(cornerCut, 0.0, 1.0) * (0.35 + 0.65 * pulse) * frameFocus;

  float scan = sin(gl_FragCoord.y * 1.5 - t * 4.0) * 0.5 + 0.5;
  float scanMask = mix(1.0, 0.45 + 0.55 * scan, scanlineMix);

  float barPos = fract(t * 0.18);
  float sweepBar = smoothstep(0.035, 0.0, abs(uv.y - barPos)) * (0.25 + 0.55 * pulse);

  vec3 tint = mix(vec3(0.15, 0.85, 1.0), hue2rgb(fract(hueShift + 0.55)), 0.85);
  vec3 accentTint = hue2rgb(fract(hueShift + 0.12));

  vec3 col = vec3(rSig * 1.15, gSig * 1.0, bSig * 1.2) * mix(vec3(1.0), tint, 0.45);
  col += accentTint * (brackets * 0.85 + sweepBar * 0.45);
  col *= scanMask * centerMask;

  col = clamp(col, 0.0, 1.0);
  float luma = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);

  gl_FragColor = vec4(col, luma);
}