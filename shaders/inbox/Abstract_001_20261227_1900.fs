/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Hyper-saturated neon fluids warp through complex multi-stage mathematical domains, forming swirling aurora ribbons of electric magenta and acid green. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float noise(vec2 p) {
  return sin(p.x) * cos(p.y);
}

float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for(int i = 0; i < 3; i++) {
    f += w * noise(p);
    p = p * 2.0 + vec2(1.7, 9.2);
    w *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.1, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  uv *= uScale;
  
  vec2 q = vec2(fbm(uv + vec2(t, 0.0)), fbm(uv + vec2(0.0, t)));
  vec2 r = vec2(fbm(uv + q * uWarp + vec2(t * 0.5)), fbm(uv + q * uWarp - vec2(t * 0.5)));
  
  float f = fbm(uv + r);
  
  vec3 col = 0.5 + 0.5 * cos(2.0 * PI * (vec3(1.0, 0.5, 0.8) * (f * 2.0 + hueShift) + vec3(0.0, 0.33, 0.67)));
  col *= smoothstep(-1.0, 1.0, f);
  
  gl_FragColor = vec4(col, 1.0);
}
