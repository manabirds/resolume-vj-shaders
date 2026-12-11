/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Heart & Sparkling Star Loops",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.55, 1.0] },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.2, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float n, float m) {
  float an = 3.1415926535 / n;
  float en = 3.1415926535 / m;
  vec2 acs = vec2(cos(an), sin(an));
  vec2 ecs = vec2(cos(en), sin(en));
  float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
  p = length(p) * vec2(cos(bn), abs(sin(bn)));
  p -= r * acs;
  p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
  return length(p) * sign(p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  float bounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.12 + audioBass * 0.08;

  vec2 hUV = (uv - vec2(0.0, 0.05)) / (shapeSize * (1.0 + bounce));
  hUV.y = -hUV.y + 0.35;
  float dH = sdHeart(hUV);

  vec3 lightDir = normalize(vec3(-0.4, 0.6, 0.8));
  vec3 col = vec3(0.03, 0.01, 0.04);

  if (dH < 0.0) {
    float z = sqrt(max(0.0, 0.2 - dH * dH * 2.0));
    vec3 normal = normalize(vec3(hUV.x * 2.0, (hUV.y - 0.3) * 2.0, z));
    float diff = max(dot(normal, lightDir), 0.0) * 0.7 + 0.3;
    float spec = pow(max(dot(normal, lightDir), 0.0), 30.0) * glossiness;
    col = heartColor.rgb * diff + vec3(spec * 1.3);
  }

  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float a = t + fi * 1.5707963;
    vec2 starPos = vec2(cos(a), sin(a)) * 0.42;
    vec2 sUV = uv - starPos;
    float dS = sdStar(sUV, 0.06 * shapeSize, 4.0, 2.0);
    float starGlow = 0.0035 / (max(dS, 0.001) + 0.015) * sparkleRate;
    col += candyColor.rgb * starGlow * (1.0 + audioHigh * 0.8);
  }

  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
