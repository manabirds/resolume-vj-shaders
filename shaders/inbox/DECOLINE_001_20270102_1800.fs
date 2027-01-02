/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sleek metallic Art Deco stepped arches frame a massive pitch-black center logo safe zone with clean golden-brass neon outlines.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float beat = shapedFft(audioBass, TIME, 1.5);

  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);

  // Logo safe zone cutoff
  if (length(uv) > uCenterGap) {
    // Stepped Arch contours
    float arch = abs(p.x - 0.15 * sin(p.y * 3.0 + t));
    for (float i = 0.0; i < 12.0; i++) {
      if (i >= uStepCount) break;
      float stepCoord = abs(p.x - (uCenterGap + i * 0.04));
      float d = abs(stepCoord - 0.003);
      float lineMask = 1.0 / (1.0 + d * 400.0);
      col += vec3(0.1, 0.7, 0.9) * lineMask * uGlow * (1.0 + 0.5 * beat);
    }

    // Sunburst rays
    float angle = atan(uv.y, abs(uv.x));
    float rays = abs(sin(angle * uRayCount + t));
    float rayMask = smoothstep(0.95, 0.99, rays) * smoothstep(uCenterGap, uCenterGap + 0.2, length(uv));
    col += vec3(0.95, 0.8, 0.4) * rayMask * 0.7;
  }

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
