/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Pop Candy Hearts & Stars Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r) {
  vec2 k1 = vec2(0.809016994, -0.587785252);
  vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = vec2(-0.587785252, -0.809016994) * r;
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  vec2 hp = uv / (heartScale * (1.0 + 0.15 * beat + 0.2 * audioBass));
  hp.y += 0.25 + 0.05 * sin(t);
  float dH = sdHeart(hp);

  vec3 col = vec3(0.0);
  if (dH < 0.0) {
    vec2 lightOff = hp - vec2(-0.15, 0.25);
    float spec = exp(-dot(lightOff, lightOff) * 18.0) * glossiness;
    float rim = pow(clamp(-dH * 3.0, 0.0, 1.0), 0.5);
    vec3 base = hsv2rgb(vec3(fract(0.92 + hueShift), 0.75, 1.0)) * candyColor.rgb;
    col = base * (0.6 + 0.4 * rim) + vec3(1.0) * spec;
  }

  for (float i = 0.0; i < 6.0; i += 1.0) {
    if (i >= sparkleDensity * 0.5) break;
    float ang = i * 1.047 + t * 0.5;
    float dist = 0.55 + 0.1 * sin(t + i);
    vec2 sp = uv - vec2(cos(ang), sin(ang)) * dist;
    float starD = sdStar5(sp * 5.0, 0.25);
    float sparkleGlow = exp(-max(starD, 0.0) * 20.0);
    vec3 starCol = hsv2rgb(vec3(fract(0.15 * i + hueShift), 0.8, 1.0));
    col += starCol * sparkleGlow * 0.75;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
