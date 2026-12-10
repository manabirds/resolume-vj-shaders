/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scaleSize",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.05) return sqrt(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0))) - 0.5;
  return sqrt(min(dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x + p.y < 0.0) ? -1.0 : 1.0) - 0.5;
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-0.309016994375, -0.951056516295);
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
  uv *= scaleSize;
  
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
  float audioBoost = 1.0 + audioBass * 0.4;
  
  vec3 col = vec3(0.0);
  
  vec2 p1 = uv;
  float th = t * 0.5;
  p1 *= mat2(cos(th), -sin(th), sin(th), cos(th));
  float dHeart = sdHeart(p1 * 1.5);
  
  if (dHeart < 0.1) {
    float spec = smoothstep(0.1, -0.1, dHeart);
    vec3 baseCol = primaryColor.rgb;
    baseCol = hsv2rgb(vec3(hueShift + length(uv) * 0.2 + t * 0.1, 0.8, 1.0));
    col += baseCol * spec * glowIntensity * audioBoost;
    float rim = smoothstep(0.0, 0.02, abs(dHeart) - 0.01);
    col += vec3(1.0) * (1.0 - rim) * 0.6;
  }
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = fi * 1.57079 + t * 0.3;
    vec2 pos = vec2(cos(angle), sin(angle)) * (0.4 + 0.1 * sin(t + fi));
    vec2 sp = uv - pos;
    float dStar = sdStar5(sp * 3.0, 0.25, 0.5);
    if (dStar < 0.05) {
      vec3 starCol = hsv2rgb(vec3(hueShift + fi * 0.25 + t * 0.2, 0.7, 1.0));
      col += starCol * smoothstep(0.05, -0.05, dStar) * glowIntensity;
    }
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
