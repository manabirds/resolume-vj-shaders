/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Hearts, Jewel Stars, and Sparkle Bokeh",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.8, "MAX": 3.5 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bouncePunch", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Bouncing candy heart positioning
  vec2 hUV = uv * heartScale;
  hUV.y -= sin(tLoop * 2.0) * 0.12 - 0.1;
  hUV *= (1.0 - beat * bouncePunch);

  float dH = sdHeart(hUV);
  float heartMask = smoothstep(0.01, -0.01, dH);

  // Glossy 3D Candy Shading (Normal approximation)
  vec2 grad = normalize(hUV + vec2(0.0, 0.25));
  vec2 lightDir = normalize(vec2(-0.4, 0.7));
  float diffuse = max(dot(grad, lightDir), 0.0) * 0.4 + 0.6;
  float spec = pow(max(dot(grad, lightDir), 0.0), 16.0) * glossIntensity;
  float rim = pow(1.0 - clamp(abs(dH) * 3.0, 0.0, 1.0), 3.0) * 0.8;

  vec3 hCol = heartColor.rgb * diffuse + vec3(1.0, 0.9, 0.95) * (spec + rim);

  // Floating diamond sparkles & bokeh bubbles
  vec3 sparkCol = vec3(0.0);
  for (float i = 0.0; i < 8.0; i++) {
    float fi = i / 8.0;
    float angle = fi * 6.2831853 + tLoop;
    float dist = 0.55 + 0.15 * sin(tLoop * 2.0 + fi * 10.0);
    vec2 sPos = vec2(cos(angle), sin(angle)) * dist;
    float dS = sdStar4(uv - sPos, 0.06 + 0.02 * sin(tLoop * 4.0 + i));
    float starGlow = 0.005 / (abs(dS) + 0.008);
    vec3 sTint = mix(vec3(1.0, 0.9, 0.3), vec3(0.3, 0.9, 1.0), fract(fi + hueShift));
    sparkCol += sTint * starGlow;
  }

  // Background pastel bokeh circles
  float bokeh = smoothstep(0.2, 0.0, length(fract(uv * 3.0 + vec2(0.0, tLoop * 0.2)) - 0.5));
  vec3 bgCol = vec3(0.03, 0.01, 0.04) + vec3(0.15, 0.05, 0.2) * bokeh;

  vec3 finalCol = mix(bgCol, hCol, heartMask) + sparkCol * 0.9;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
