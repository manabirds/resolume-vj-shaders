/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.2;
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bounce = abs(sin(loopT * 2.0)) * 0.12 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + 0.2 * audioBass);

  vec2 hp = uv / (heartScale * (0.85 + bounce));
  hp.y -= 0.1 + bounce * 0.5;
  float dH = sdHeart(hp * 2.2);

  vec3 col = vec3(0.02, 0.02, 0.05);
  vec3 candyRGB = mix(candyColor.rgb, hsv2rgb(vec3(hueShift, 0.8, 1.0)), 0.4);

  if (dH < 0.0) {
    vec3 norm = normalize(vec3(-hp.x, hp.y, sqrt(max(0.0, 0.35 - dH * dH))));
    vec3 light = normalize(vec3(cos(loopT), 1.0, 0.9));
    float diff = max(dot(norm, light), 0.0);
    float spec = pow(max(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0), 28.0) * glossIntensity;
    float rim = pow(1.0 - max(dot(norm, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
    col = candyRGB * (0.45 + 0.55 * diff) + vec3(spec) + vec3(1.0, 0.8, 0.9) * rim * 0.8;
  }

  float edge = smoothstep(0.02, 0.0, abs(dH));
  col += candyRGB * edge * 0.6;

  for (int i = 0; i < 8; i++) {
    if (float(i) >= sparkleCount) break;
    float ang = float(i) * 6.2831853 / sparkleCount + loopT * 0.5;
    vec2 sp = uv - vec2(cos(ang), sin(ang)) * (0.45 + 0.08 * sin(loopT * 3.0 + float(i)));
    float sDist = sdSparkle(sp * 8.0);
    float starGlow = 0.008 / (max(abs(sp.x * sp.y), 0.0001) * 35.0 + length(sp) * 4.0);
    col += hsv2rgb(vec3(fract(hueShift + float(i) * 0.15), 0.7, 1.0)) * starGlow * glossIntensity;
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
