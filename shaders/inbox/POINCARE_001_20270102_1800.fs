/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A hyperbolic Poincare disc tiling generates infinite recursive geometric tessellations with a golden rim.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHueStep",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  float disc = smoothstep(0.995, 0.98, r);
  
  vec2 p = uv;
  float iter = 0.0;
  for (int i = 0; i < 6; i++) {
    p = abs(p) / dot(p, p) - vec2(0.5);
    iter += 1.0;
  }
  
  vec3 col = 0.5 + 0.5 * cos(iter * uHueStep + t + vec3(0.0, 2.0, 4.0));
  col *= disc * uGlow;
  
  float rim = smoothstep(0.95, 0.99, r) * smoothstep(1.0, 0.99, r);
  col += vec3(1.0, 0.8, 0.2) * rim * 2.0;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
