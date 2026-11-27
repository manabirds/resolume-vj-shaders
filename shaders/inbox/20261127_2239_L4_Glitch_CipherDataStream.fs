/*{
  "DESCRIPTION": "Controlled digital glitch blocks, CRT scanlines, and chromatic data streams.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Glitch"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "blockScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0},
    {"NAME": "aberration", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "scanlineDepth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/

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

float smoothHash(float t) {
  float i = floor(t);
  float f = smoothstep(0.0, 1.0, fract(t));
  return mix(hash11(i), hash11(i + 1.0), f);
}

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.12, 0.16, 0.24);
  vec3 b = vec3(0.45, 0.48, 0.55);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.15, 0.35) + shift;
  return a + b * cos(6.28318 * (c * t + d));
}

float dataLayer(vec2 uv, float t, float scale, float glAmt) {
  vec2 grid = vec2(6.0 + scale * 18.0, 12.0 + scale * 28.0);
  vec2 cell = floor(uv * grid);
  vec2 local = fract(uv * grid);

  float rowSpeed = (hash11(cell.y * 1.37) - 0.5) * 3.0;
  float stream = fract(uv.x * (2.0 + hash11(cell.y) * 4.0) + t * rowSpeed);
  float barMask = smoothstep(0.08, 0.14, local.y) * smoothstep(0.92, 0.86, local.y);

  float blockSeed = hash21(vec2(floor(uv.x * grid.x * 0.5 + t * 0.6 * sign(rowSpeed + 0.001)), cell.y));
  float activeBlock = smoothstep(0.55 - glAmt * 0.35, 0.85, blockSeed);

  float subTicks = smoothstep(0.15, 0.25, fract(local.x * 4.0)) * smoothstep(0.85, 0.75, fract(local.x * 4.0));
  float dataBars = smoothstep(0.2, 0.8, stream) * barMask * activeBlock * mix(0.65, 1.0, subTicks);

  float edgeLine = smoothstep(0.04, 0.0, abs(local.y - 0.5)) * 0.15 * activeBlock;
  return dataBars + edgeLine;
}

vec3 renderScene(vec2 uv, float t) {
  float bandFreq = mix(8.0, 28.0, blockScale);
  float bandId = floor(uv.y * bandFreq);
  float bandNoise = smoothHash(bandId * 3.17 + t * 1.4);
  float glitchGate = smoothstep(0.62, 0.95, bandNoise) * glitchAmount;
  float xShift = (smoothHash(bandId * 7.3 + t * 2.1) - 0.5) * 0.22 * glitchGate;

  vec2 guv = uv + vec2(xShift, 0.0);

  float depthZ = 1.0 / (abs(guv.y) + 0.28);
  vec2 perspUV = vec2(guv.x * depthZ * 0.45, depthZ * 0.35 - t * 0.65);
  vec2 pGrid = abs(fract(perspUV * 2.5) - 0.5);
  float horizonLine = smoothstep(0.04, 0.0, min(pGrid.x, pGrid.y)) * smoothstep(0.05, 0.45, abs(guv.y));
  horizonLine *= smoothstep(4.5, 0.5, depthZ);

  float l1 = dataLayer(guv * 0.85 + vec2(t * 0.08, 0.0), t * 0.7, blockScale, glitchAmount);
  float l2 = dataLayer(guv * 1.45 - vec2(t * 0.12, 0.3), t * 1.1, blockScale * 0.8, glitchAmount);

  float coreBand = exp(-abs(guv.y) * 5.5) * (0.4 + 0.6 * smoothHash(guv.x * 6.0 + t * 1.5));

  float energy = horizonLine * 0.45 + l1 * 0.75 + l2 * 0.55 + coreBand * (0.35 + pulse * 0.45);
  vec3 col = palette(energy * 0.45 + guv.x * 0.15 + t * 0.05, hueShift);
  col *= (0.25 + energy * (1.1 + pulse * 0.65));

  float blockHi = smoothstep(0.7, 1.1, l1 + l2 * 0.5) * (0.5 + pulse * 0.5);
  col += vec3(0.7, 0.9, 1.0) * blockHi * 0.35;
  return col;
}

void main() {
  vec2 res = max(RENDERSIZE, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * speed;

  float r2 = dot(uv, uv);
  vec2 crtUV = uv * (1.0 + 0.08 * r2);

  float bandWave = smoothHash(floor(crtUV.y * 18.0) + t * 1.8);
  float chromaOffset = (0.004 + 0.018 * bandWave) * aberration * (0.5 + glitchAmount);

  float r = renderScene(crtUV + vec2(chromaOffset, 0.0), t).r;
  float g = renderScene(crtUV, t).g;
  float b = renderScene(crtUV - vec2(chromaOffset, 0.0), t).b;
  vec3 col = vec3(r, g, b);

  float scan = sin(gl_FragCoord.y * 1.65) * 0.5 + 0.5;
  col *= mix(1.0, 0.55 + 0.45 * scan, scanlineDepth);

  float vig = smoothstep(1.35, 0.35, length(uv));
  col *= mix(0.45, 1.0, vig);

  col = col / (1.0 + col * 0.25);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}