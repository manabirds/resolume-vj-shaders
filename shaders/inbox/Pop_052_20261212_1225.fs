/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy hearts, sparkling 5-point stars, and floating pastel bokeh for clean Add/Screen overlays.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "itemScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "glossBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.58, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.15, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatHop = pow(sin(phase * 3.14159265), 2.0) * (0.08 + audioBass * 0.2);

  vec3 finalCol = vec3(0.0);

  // Center Plump 3D Candy Heart
  vec2 hUv = (uv - vec2(0.0, 0.05 + sin(t) * 0.05 - beatHop)) * (2.8 / itemScale);
  hUv.y = -hUv.y + 0.3;
  float hD = sdHeart(hUv);
  if (hD < 0.08) {
    float depth = sqrt(max(0.001, 0.08 * 0.08 - max(hD, 0.0) * max(hD, 0.0)));
    vec2 grad = vec2(sdHeart(hUv + vec2(0.002, 0.0)) - sdHeart(hUv - vec2(0.002, 0.0)),
                     sdHeart(hUv + vec2(0.0, 0.002)) - sdHeart(hUv - vec2(0.0, 0.002)));
    vec3 n = normalize(vec3(-grad, 0.35));
    vec3 lightDir = normalize(vec3(cos(t * 0.5) * 0.6, 0.8, 0.9));
    float diff = max(dot(n, lightDir), 0.0);
    vec3 hRef = reflect(-vec3(0.0, 0.0, 1.0), n);
    float spec = pow(max(dot(hRef, lightDir), 0.0), 32.0) * glossBoost;
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);

    vec3 hBase = heartColor.rgb + vec3(0.12 * sin(t + hueShift * 6.28));
    vec3 hR = (hBase * (0.45 + 0.65 * diff) + spec + rim * vec3(0.4, 0.8, 1.0)) * smoothstep(0.05, -0.01, hD);
    finalCol += hR;
  }

  // Orbiting crisp 5-point stars & 4-point sparkles
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float angle = t + fi * 1.2566;
    vec2 sPos = vec2(cos(angle) * 0.58, sin(angle) * 0.38);
    vec2 sUv = uv - sPos;
    float sRot = -t * 1.5 + fi;
    mat2 rotM = mat2(cos(sRot), sin(sRot), -sin(sRot), cos(sRot));
    float stD = sdStar5(rotM * sUv * (6.0 / itemScale), 0.45, 0.42);
    float stCore = smoothstep(0.03, -0.01, stD);
    float stGlow = 0.012 / (abs(stD) + 0.035);
    finalCol += (starColor.rgb * stCore * 1.2 + vec3(1.0, 0.9, 0.5) * stGlow * 0.6) * sparkleDensity;
  }

  // Layer 3 Additive Alpha Formula
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), alpha);
}
