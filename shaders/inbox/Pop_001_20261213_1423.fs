/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "candyColorA", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] },
    { "NAME": "candyColorB", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.2, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-sin(0.62831853), cos(0.62831853)) - vec2(0.0, -r);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  vec2 hUv = uv / (heartScale * (0.95 + beat * 0.25));
  hUv.y -= 0.12;
  float dH = sdHeart(hUv * 2.2);

  vec3 col = vec3(0.0);
  if (dH < 0.0) {
    float eps = 0.015;
    float nx = (sdHeart((hUv + vec2(eps, 0.0)) * 2.2) - dH) / eps;
    float ny = (sdHeart((hUv + vec2(0.0, eps)) * 2.2) - dH) / eps;
    vec3 n = normalize(vec3(nx, ny, 0.8));
    vec3 l = normalize(vec3(cos(t), sin(t) * 0.5 + 0.5, 1.2));
    float spec = pow(max(dot(n, l), 0.0), 24.0 * glossiness);
    float rim = pow(1.0 - max(n.z, 0.0), 2.0);
    vec3 cBase = mix(candyColorA.rgb, candyColorB.rgb, clamp(hUv.y + 0.5, 0.0, 1.0));
    col = cBase * 0.9 + spec * vec3(1.2) + rim * candyColorB.rgb * 0.8;
  }

  float heartEdge = 0.018 / (max(abs(dH), 0.002) + 0.04);
  col += candyColorA.rgb * heartEdge * glowIntensity;

  for (float i = 0.0; i < 6.0; i++) {
    float a = i * (6.2831853 / 6.0) + t * 0.6;
    float rad = 0.68 + 0.12 * sin(t + i * 2.0);
    vec2 sPos = uv - vec2(cos(a), sin(a)) * rad;
    mat2 sRot = mat2(cos(t * 2.0 + i), -sin(t * 2.0 + i), sin(t * 2.0 + i), cos(t * 2.0 + i));
    float dStar = sdStar5(sRot * sPos, 0.09 * sparkleDensity, 0.45);
    float starGlow = 0.008 / (max(abs(dStar), 0.001) + 0.025);
    col += candyColorB.rgb * starGlow * (0.8 + 0.4 * audioHigh);
  }

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
