/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash12(i + vec2(0.0, 0.0)), hash12(i + vec2(1.0, 0.0)), u.x),
             mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    float n = noise(p);
    v += a * pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 6.2831853);
  float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  vec2 st = vec2(spiralCoord, r * 2.0 - t * 0.5);
  
  float plasma = ridgedFBM(st + vec2(cos(t), sin(t)) * 0.5);
  
  vec3 c1 = vec3(0.0, 0.9, 1.0);  
  vec3 c2 = vec3(0.4, 0.0, 0.8);  
  vec3 c3 = vec3(1.0, 0.7, 0.1);  
  
  vec3 col = mix(c2, c1, plasma);
  col = mix(col, c3, pow(plasma, 3.0));
  col *= (uGlow + audioPulse * 1.5) * (1.0 / (r + 0.2));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
