/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy 2.5D plump hearts, crisp stars, and twinkling diamonds float in a vibrant, high-energy festival VJ visual.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(x, y), p - vec2(x, y)))) - 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  float t = mod(TIME * speed, 8.0) * 0.785398;
  
  vec3 col = vec3(0.0);
  float audioBoost = 1.0 + shapeAudio(audioBass) * 0.8;
  
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    vec2 offset = vec2(sin(fi * 2.4 + t * 0.5) * 0.6, cos(fi * 1.8 + t * 0.4) * 0.4);
    vec2 p = uv + offset;
    float d = sdHeart(p * (1.2 + 0.3 * sin(fi)));
    float glowMask = smoothstep(0.1, -0.02, d);
    vec3 baseCol = primaryColor.rgb * (0.5 + 0.5 * sin(fi + hueShift * 6.2831853));
    col += baseCol * glowMask * glow * audioBoost;
  }
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
