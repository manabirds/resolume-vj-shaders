/*{
  "ISFVSN": "2.0",
  "CREDIT": "Antigravity VJ",
  "DESCRIPTION": "Cute 3D Candy & Jewel Pop Parade with glossy 3D specular hearts, stars, sparkles, and rainbow bokeh",
  "CATEGORIES": ["Pop", "Cute", "3D Lighting"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "lightOrbit", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float sdHeart(vec2 p, float s) {
  p /= s;
  p.y -= -0.5;
  p.x = abs(p.x);
  float d;
  if (p.y + p.x > 1.0) {
    d = length(p - vec2(0.25, 0.75)) - sqrt(2.0) / 4.0;
  } else {
    d = sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0))))
        * sign(p.x - p.y);
  }
  return d * s;
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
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

float sdSparkle4(vec2 p, float r) {
  vec2 q = abs(p);
  return (pow(q.x, 0.5) + pow(q.y, 0.5)) * 0.7 - sqrt(r);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * speed;

  // Orbiting 3D candy light source
  float la = lightOrbit * TAU + t * 0.7;
  vec3 lightDir = normalize(vec3(cos(la) * 0.7, sin(la) * 0.7 + 0.3, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  vec3 col = vec3(0.0);

  // Background soft rainbow bokeh
  float gridScale = max(density, 2.0);
  vec2 gv = uv * gridScale + vec2(0.0, -t * 0.45);
  vec2 id = floor(gv);
  vec2 lc = fract(gv) - 0.5;

  float rnd = hash21(id);
  vec2 offset = vec2(sin(t * 1.3 + rnd * TAU), cos(t * 1.1 + rnd * TAU)) * 0.16;
  vec2 p = lc - offset;
  float bPulse = 1.0 + bounce * 0.22 * sin(t * 4.0 + rnd * TAU);
  float sz = (0.22 + 0.12 * rnd) * shapeSize * bPulse;

  vec2 rp = rot(sin(t + rnd * 6.0) * 0.45) * p;
  float d = 1.0;
  if (rnd < 0.35) {
    d = sdHeart(rp, sz * 0.95);
  } else if (rnd < 0.72) {
    d = sdStar5(rp, sz * 1.05, 0.48);
  } else {
    d = length(rp) - sz * 0.75;
  }

  // 2.5D plump candy height & 3D specular shading
  float mask = smoothstep(0.025, -0.025, d);
  float rimGlow = exp(-max(d, 0.0) * 18.0) * sparkleGlow * 0.65;

  float eps = 0.006;
  float dX = length(rp + vec2(eps, 0.0)) - length(rp);
  float dY = length(rp + vec2(0.0, eps)) - length(rp);
  vec3 normal = normalize(vec3(-rp.x * 3.5, -rp.y * 3.5, 0.55));
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfDir), 0.0), 22.0) * glossiness;
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 2.2);

  float hue = fract(hueShift + rnd * 0.75 + t * 0.06);
  vec3 candyCol = hsv2rgb(vec3(hue, 0.78, 1.0));
  vec3 pastelRim = hsv2rgb(vec3(fract(hue + 0.15), 0.45, 1.0));

  col += mask * (candyCol * (0.45 + 0.7 * diff) + vec3(1.0) * spec * 0.95 + pastelRim * fresnel * 0.7);
  col += candyCol * rimGlow;

  // Floating twinkling 4-point sparkles
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 spPos = vec2(sin(fi * 2.1 + t * 0.7) * 0.55, cos(fi * 1.7 - t * 0.55) * 0.38);
    float tw = 0.5 + 0.5 * sin(t * 3.5 + fi * 1.9);
    float sdS = sdSparkle4(rot(t * 0.8 + fi) * (uv - spPos), 0.045 * shapeSize * (0.6 + 0.5 * tw));
    float sGlow = (0.015 / (abs(sdS) + 0.015)) * sparkleGlow * tw;
    vec3 sCol = hsv2rgb(vec3(fract(hueShift + fi * 0.16), 0.6, 1.0));
    col += sCol * sGlow * 0.55;
  }

  col = col / (1.0 + col * 0.3);
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);

  gl_FragColor = vec4(col, alpha);
}
