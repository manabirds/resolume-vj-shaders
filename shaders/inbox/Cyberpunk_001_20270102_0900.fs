/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Rotating holographic monolith cubes hover above a rushing perspective neon highway while synchronized skyward laser fans slice across a pitch-black festival horizon.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "monolithHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "laserTightness", "TYPE": "float", "DEFAULT": 45.0, "MIN": 15.0, "MAX": 100.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float beatDrop = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float bass = max(audioBass, beatDrop);
  vec3 col = vec3(0.0);

  // Perspective ground plane
  float horizon = -0.08;
  if (uv.y < horizon) {
    float pY = horizon - uv.y;
    float z = 1.0 / max(pY, 0.001);
    float x = uv.x * z;
    float fwd = z * 0.8 + mod(TIME * speed * 2.0, 1.0);
    vec2 gridUV = fract(vec2(x * (gridDensity * 0.1), fwd)) - 0.5;
    float lines = smoothstep(0.06, 0.01, abs(gridUV.x)) + smoothstep(0.06, 0.01, abs(gridUV.y));
    float depthFade = clamp(1.0 / (1.0 + z * 0.25), 0.0, 1.0);
    vec3 gridCol = mix(vec3(0.02, 0.75, 1.0), vec3(1.0, 0.05, 0.6), fract(z * 0.1 + hueShift));
    col += gridCol * lines * depthFade * (1.2 + bass * 0.6);
  }

  // Monoliths hovering near center
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float side = (fi < 1.5) ? -1.0 : 1.0;
    float offDist = (mod(fi, 2.0) == 0.0) ? 0.35 : 0.75;
    vec2 monoPos = vec2(side * offDist, horizon + 0.18 + sin(t + fi * 1.57) * 0.05);
    vec2 mUV = uv - monoPos;
    float ang = t * 0.5 + fi * 0.785;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 rotUV = rot * mUV;
    vec2 bSize = vec2(0.05 + 0.02 * sin(t), monolithHeight * 0.3);
    vec2 d = abs(rotUV) - bSize;
    float monoEdge = length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
    float edgeGlow = exp(-abs(monoEdge) * 65.0);
    float faceMask = smoothstep(0.005, -0.005, monoEdge);
    vec3 mCol = mix(vec3(0.05, 0.9, 1.0), vec3(1.0, 0.1, 0.4), fract(fi * 0.25 + hueShift));
    col += mCol * (edgeGlow * 1.8 + faceMask * 0.4) * (1.0 + bass * 0.5);
  }

  // Synchronized skyward laser fans
  if (uv.y > horizon - 0.05) {
    float laserY = uv.y - horizon;
    for (int k = -3; k <= 3; k++) {
      float fk = float(k);
      float sweep = sin(t * 1.5 + fk * 0.4) * 0.45;
      float beamSlope = fk * 0.35 + sweep;
      float distToBeam = abs(uv.x - beamSlope * laserY);
      float beam = exp(-distToBeam * laserTightness) * clamp(laserY * 1.5, 0.0, 1.0);
      vec3 beamCol = hsv2rgb(vec3(fract(0.55 + fk * 0.08 + hueShift), 0.9, 1.0));
      col += beamCol * beam * (0.8 + bass * 0.9) * glowIntensity;
    }
  }

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
