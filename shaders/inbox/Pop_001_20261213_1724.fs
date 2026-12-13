/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Pop Sweet Candy Heart & Star Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 64.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "pinkColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.6, 1.0] },
    { "NAME": "starYellow", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  }
  return sqrt(max(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  vec2 hUV = (uv - vec2(0.0, -0.05 * sin(loopTime))) / (heartScale * (1.0 + beat * 0.1));
  hUV.y = -hUV.y + 0.25;
  float dH = sdHeart(hUV);

  vec3 pink = pinkColor.rgb;
  vec3 yel = starYellow.rgb;
  if(hueShift > 0.001) {
    pink = hsv2rgb(vec3(fract(rgb2hsv(pink).x + hueShift), rgb2hsv(pink).y, rgb2hsv(pink).z));
    yel = hsv2rgb(vec3(fract(rgb2hsv(yel).x + hueShift), rgb2hsv(yel).y, rgb2hsv(yel).z));
  }

  vec3 col = vec3(0.02, 0.01, 0.04);
  if(dH < 0.0) {
    float eps = 0.02;
    float dX = sdHeart(hUV + vec2(eps, 0.0)) - sdHeart(hUV - vec2(eps, 0.0));
    float dY = sdHeart(hUV + vec2(0.0, eps)) - sdHeart(hUV - vec2(0.0, eps));
    vec3 n = normalize(vec3(dX, dY, 0.2));
    vec3 l = normalize(vec3(cos(loopTime) * 0.5, 0.8, 0.8));
    vec3 v = vec3(0.0, 0.0, 1.0);
    vec3 h = normalize(l + v);
    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(n, h), 0.0), candyGloss);
    float rim = pow(1.0 - max(dot(n, v), 0.0), 2.5);
    col = pink * (diff * 0.8 + 0.3) + vec3(spec * 1.3) + rim * 0.5;
  } else {
    col += pink * (0.01 / (dH + 0.02)) * 0.5;
  }

  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float aOrb = loopTime + fi * 1.5707963;
    vec2 sPos = vec2(cos(aOrb) * 0.65, sin(aOrb) * 0.45);
    float dS = sdStar5(uv - sPos, 0.08 * (1.0 + beat * 0.2), 0.45);
    float starGlow = 0.004 / (abs(dS) + 0.006);
    col += yel * starGlow;
  }

  col *= glowIntensity;
  gl_FragColor = vec4(col, 1.0);
}
