/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounceStrength", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.1, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Exact Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-Point Twinkle Diamond Sparkle
float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.15;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  
  // Cute rhythmic bouncing motion
  vec2 heartPos = uv + vec2(0.0, sin(loopT * 2.0) * bounceStrength - 0.05);
  float scale = shapeSize * (1.0 + beat * 0.25);
  vec2 pHeart = heartPos / scale + vec2(0.0, 0.4);
  float dHeart = sdHeart(pHeart) * scale;
  
  // 2.5D Glossy Candy Shading
  vec2 lightDir = normalize(vec2(-0.5, 0.8));
  float gloss = pow(max(1.0 - length(pHeart - vec2(-0.15, 0.6)), 0.0), 6.0) * 0.9;
  float rim = smoothstep(0.04, 0.0, abs(dHeart)) * 0.8;
  
  vec3 col = vec3(0.02, 0.01, 0.05);
  
  // Foreground Heart Candy
  if (dHeart < 0.0) {
    col = heartColor.rgb + vec3(gloss) + vec3(rim * 0.4);
  } else {
    col += heartColor.rgb * (0.015 / (dHeart + 0.02)) * sparkleGlow;
  }
  
  // Orbiting Star / Sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float a = loopT + fi * 1.5707963;
    vec2 sparkP = uv - vec2(cos(a) * 0.65, sin(a) * 0.45);
    float dSpark = sdSparkle(sparkP * 3.0);
    col += starColor.rgb * (0.006 / (abs(dSpark) + 0.01)) * sparkleGlow;
  }
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.25), 1.0);
}
